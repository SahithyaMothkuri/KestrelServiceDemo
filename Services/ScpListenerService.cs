using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AeroChat;
using HID.Aero.ScpdNet.Wrapper;
using KestrelServiceDemo.Data;
using KestrelServiceDemo.Models.Hid;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KestrelServiceDemo.Services
{
	public class ScpListenerService : BackgroundService
	{
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ILogger<ScpListenerService> _logger;
		private readonly ScpListenerState _state;
		private readonly ChannelPortRegistry _channelPortRegistry;
		private readonly TransactionExpectationService _transactionExpectationService;

		public ScpListenerService(
			IServiceScopeFactory scopeFactory,
			ILogger<ScpListenerService> logger,
			ScpListenerState state,
			ChannelPortRegistry channelPortRegistry,
			TransactionExpectationService transactionExpectationService)
		{
			_scopeFactory = scopeFactory;
			_logger = logger;
			_state = state;
			_channelPortRegistry = channelPortRegistry;
			_transactionExpectationService = transactionExpectationService;
		}

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ScpListenerService started.");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var reply = new SCPReplyMessage();
                        if (reply.GetMessage())
                        {
                            _state.RecordMessage();
                            _statefulLog(reply);
                            await HandleMessageAsync(reply, stoppingToken);
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        // Normal when shutting down, don't log as error
                        _logger.LogInformation("ScpListenerService cancellation requested.");
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error while processing SCP reply message.");
                    }

                    try
                    {
                        await Task.Delay(10, stoppingToken);
                    }
                    catch (TaskCanceledException)
                    {
                        // Also normal on shutdown
                        _logger.LogInformation("ScpListenerService delay canceled, stopping.");
                        break;
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // Extra safety: don't treat as error
                _logger.LogInformation("ScpListenerService stopped due to cancellation.");
            }

            _logger.LogInformation("ScpListenerService exited.");
        }

		

		private async Task HandleMessageAsync(SCPReplyMessage reply, CancellationToken cancellationToken)
		{
			using var scope = _scopeFactory.CreateScope();
			var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
			var now = DateTime.UtcNow;

			Diagnostic? diagnostic = null;

			switch ((enSCPReplyType)reply.ReplyType)
			{
				case enSCPReplyType.enSCPReplyCmndStatus:
					var statusText = Description.GetCommandStatusDescription(reply);
					var commandStatus = new CommandStatus
					{
						ScpId = (short)reply.SCPId,
						CommandTag = reply.cmnd_sts.sequence_number,
						StatusText = statusText,
						CreatedAt = now,
						RawMessage = BuildCommandStatusRaw(reply, statusText)
					};

					dbContext.CommandStatuses.Add(commandStatus);
					_state.RecordCommandStatus();
					_trace("Add CommandStatus", $"scp={reply.SCPId} tag={reply.cmnd_sts.sequence_number} status={statusText}");
					break;

				case enSCPReplyType.enSCPReplyIDReport:
					var idReport = MapIdReport(reply, now);
					dbContext.IdReports.Add(idReport);
					_state.RecordIdReport();
					_trace("Add IdReport", $"scp={reply.SCPId} device={reply.id.device_id} fw={idReport.FirmwareVersion}");
					break;

				case enSCPReplyType.enSCPReplyTranStatus:
					diagnostic = MapTransactionStatus(reply, now);
					_state.RecordDiagnostic();
					_trace("Add TranStatus", $"scp={reply.SCPId}");
					break;

				case enSCPReplyType.enSCPReplyTransaction when reply.tran.tran_type == (short)tranType.tranTypeSys:
					diagnostic = MapTypeSysDiagnostic(reply, now);
					_state.RecordDiagnostic();
					_trace("Add TypeSys Diagnostic", $"scp={reply.SCPId} code={reply.tran.tran_code} err={reply.tran.sys.error_code}");
					break;

				case enSCPReplyType.enSCPReplyCommStatus:
					var commStatus = MapCommStatus(reply, now);
					dbContext.CommStatuses.Add(commStatus);
					_state.RecordDiagnostic();
					_trace("Add CommStatus", $"scp={reply.SCPId} ch={reply.comm.nChannelId} status={reply.comm.status} error={reply.comm.error_code}");
					break;
			}

			// Always try to match transaction expectations
			if ((enSCPReplyType)reply.ReplyType == enSCPReplyType.enSCPReplyTransaction)
			{
				_transactionExpectationService.TryMatch(reply);
			}

			if (diagnostic != null)
			{
				dbContext.Diagnostics.Add(diagnostic);
			}

			if (dbContext.ChangeTracker.HasChanges())
			{
				_trace("SaveChanges start", $"scp={reply.SCPId} type={(enSCPReplyType)reply.ReplyType}");
				await dbContext.SaveChangesAsync(cancellationToken);
				_trace("SaveChanges done", $"scp={reply.SCPId}");
			}
		}

		private static string BuildCommandStatusRaw(SCPReplyMessage reply, string statusText)
		{
			return $"SCP-{reply.SCPId} | status: {statusText} | command_tag: {reply.cmnd_sts.sequence_number}";
		}

		private static IdReport MapIdReport(SCPReplyMessage reply, DateTime timestamp)
		{
			var firmware = $"{reply.id.sft_rev_major}.{reply.id.sft_rev_minor / 10}.{reply.id.sft_rev_minor % 10} ({reply.id.cumulative_bld_cnt})";
			var mac = Utilities.ConvertHexStringToByteArrayReversed(reply.id.mac_addr).Replace('-', ':');

			var raw = new StringBuilder();
			raw.Append($"SCP-{reply.SCPId} | DeviceId: {reply.id.device_id} | DeviceVer: {reply.id.device_ver}");
			raw.Append($" | Firmware: {firmware} | Serial: {reply.id.serial_number}");
			raw.Append($" | RAM size/free: {reply.id.ram_size}/{reply.id.ram_free}");
			raw.Append($" | MAC: {mac}");
			raw.Append($" | DB max/active: {reply.id.db_max}/{reply.id.db_active}");
			raw.Append($" | TLS: {reply.id.tls_status} | ConfigFlags: {reply.id.config_flags} | OperMode: {reply.id.oper_mode}");

			return new IdReport
			{
				ScpId = (short)reply.SCPId,
				DeviceId = reply.id.device_id,
				DeviceVersion = reply.id.device_ver,
				FirmwareVersion = firmware,
				SerialNumber = reply.id.serial_number.ToString(),
				RamSize = reply.id.ram_size,
				RamFree = reply.id.ram_free,
				MacAddress = mac,
				DbMax = reply.id.db_max,
				DbActive = reply.id.db_active,
				TlsStatus = reply.id.tls_status,
				ConfigFlags = reply.id.config_flags,
				OperatingMode = reply.id.oper_mode,
				HardwareId = reply.id.scp_id,
				HardwareRevision = reply.id.dip_switch_current,
				HardwareComponentId = reply.id.oper_mode,
				CreatedAt = timestamp,
				RawMessage = raw.ToString()
			};
		}

		private static Diagnostic MapTransactionStatus(SCPReplyMessage reply, DateTime timestamp)
		{
			var raw = $"SCP-{reply.SCPId} | capacity: {reply.tran_sts.capacity} | oldest: {reply.tran_sts.oldest} | last_reported: {reply.tran_sts.last_rprtd} | last_logged: {reply.tran_sts.last_loggd} | disabled: {reply.tran_sts.disabled}";

			return new Diagnostic
			{
				ScpId = (short)reply.SCPId,
				ErrorCode = 0,
				CurrentPrimaryComm = 0,
				PreviousPrimaryComm = 0,
				MessageText = "Transaction status",
				CreatedAt = timestamp,
				RawMessage = raw
			};
		}

		private static Diagnostic MapTypeSysDiagnostic(SCPReplyMessage reply, DateTime timestamp)
		{
			var messageText = Description.GetTypeSysTranCodeDescription(reply);

			var raw = new StringBuilder();
			raw.Append($"TypeSys | error_code: {reply.tran.sys.error_code:X2}");
			raw.Append($" | current_primary_comm: {reply.tran.sys_comm.current_primary_comm}");
			raw.Append($" | previous_primary_comm: {reply.tran.sys_comm.previous_primary_comm}");
			raw.Append($" | detail: {messageText}");

			return new Diagnostic
			{
				ScpId = (short)reply.SCPId,
				ErrorCode = reply.tran.sys.error_code,
				CurrentPrimaryComm = reply.tran.sys_comm.current_primary_comm,
				PreviousPrimaryComm = reply.tran.sys_comm.previous_primary_comm,
				MessageText = messageText,
				CreatedAt = timestamp,
				RawMessage = raw.ToString()
			};
		}

		private CommStatus MapCommStatus(SCPReplyMessage reply, DateTime timestamp)
		{
			var statusDesc = Description.GetCommStatusDescription((short)reply.comm.status);
			var errorDesc = Description.GetErrorCodeDescription((short)reply.comm.error_code);
			var port = _channelPortRegistry.GetPort(reply.comm.nChannelId) ?? 0;

			var raw = $"SCP-{reply.SCPId} | channel: {reply.comm.nChannelId} | status: {reply.comm.status} - {statusDesc} | error_code: {reply.comm.error_code} {errorDesc} | current_primary_comm: {reply.comm.current_primary_comm} | previous_primary_comm: {reply.comm.previous_primary_comm}";

			return new CommStatus
			{
				ScpId = (short)reply.SCPId,
				ChannelId = reply.comm.nChannelId,
				Port = port,
				StatusCode = reply.comm.status,
				StatusDescription = statusDesc,
				ErrorCode = (int)reply.comm.error_code,
				ErrorDescription = errorDesc,
				CurrentPrimaryComm = reply.comm.current_primary_comm,
				PreviousPrimaryComm = reply.comm.previous_primary_comm,
				CreatedAt = timestamp,
				RawMessage = raw
			};
		}

		private void _statefulLog(SCPReplyMessage reply)
		{
			try
			{
				_logger.LogInformation("HID reply: type={Type} scp={ScpId}", (enSCPReplyType)reply.ReplyType, reply.SCPId);
			}
			catch
			{
				// swallow logging errors to keep listener alive
			}
		}

		private void _trace(string title, string details)
		{
			try
			{
				_logger.LogInformation("TRACE | {Title} | {Details}", title, details);
			}
			catch
			{
				// ignore logging failures
			}
		}
	}
}
