using System;
using System.Threading;
using System.Threading.Tasks;
using HID.Aero.ScpdNet.Wrapper;

namespace KestrelServiceDemo.Services
{
	public class TransactionExpectationService
	{
		private readonly object _sync = new();
		private PendingExpectation? _pending;

		public Task<WaitResult> WaitForAsync(short scpId, short tranType, short tranCode, short sourceType, short sourceNumber, TimeSpan timeout, CancellationToken cancellationToken)
		{
			lock (_sync)
			{
				_pending?.Cts.Cancel();

				var tcs = new TaskCompletionSource<WaitResult>(TaskCreationOptions.RunContinuationsAsynchronously);
				var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
				cts.CancelAfter(timeout);

				cts.Token.Register(() =>
				{
					if (!tcs.Task.IsCompleted)
					{
						tcs.TrySetResult(new WaitResult
						{
							Matched = false,
							Message = "Timeout waiting for transaction."
						});
					}
				});

				_pending = new PendingExpectation
				{
					ScpId = scpId,
					TranType = tranType,
					TranCode = tranCode,
					SourceType = sourceType,
					SourceNumber = sourceNumber,
					Tcs = tcs,
					Cts = cts
				};

				return tcs.Task;
			}
		}

		public void TryMatch(SCPReplyMessage reply)
		{
			PendingExpectation? pending;
			lock (_sync)
			{
				pending = _pending;
			}

			if (pending == null)
				return;

			if (reply == null)
				return;

			if (reply.SCPId != pending.ScpId)
				return;

			if (reply.ReplyType != (short)enSCPReplyType.enSCPReplyTransaction)
				return;

			if (reply.tran.tran_type != pending.TranType ||
			    reply.tran.tran_code != pending.TranCode ||
			    reply.tran.source_type != pending.SourceType ||
			    reply.tran.source_number != pending.SourceNumber)
				return;

			lock (_sync)
			{
				if (_pending != pending)
					return;

				if (!pending.Tcs.Task.IsCompleted)
				{
					pending.Tcs.TrySetResult(new WaitResult
					{
						Matched = true,
						ReceivedAtUtc = DateTime.UtcNow
					});
				}

				pending.Cts.Cancel();
				_pending = null;
			}
		}

		private class PendingExpectation
		{
			public short ScpId { get; set; }
			public short TranType { get; set; }
			public short TranCode { get; set; }
			public short SourceType { get; set; }
			public short SourceNumber { get; set; }
			public TaskCompletionSource<WaitResult> Tcs { get; set; } = default!;
			public CancellationTokenSource Cts { get; set; } = default!;
		}
	}

	public class WaitResult
	{
		public bool Matched { get; set; }
		public DateTime? ReceivedAtUtc { get; set; }
		public string? Message { get; set; }
	}
}
