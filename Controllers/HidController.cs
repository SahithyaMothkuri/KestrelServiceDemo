using AeroChat;
using HID.Aero.ScpdNet.Wrapper;
using KestrelServiceDemo.Data;
using KestrelServiceDemo.Models.Hid;
using KestrelServiceDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text;

namespace KestrelServiceDemo.Controllers
{
    [ApiController]
    [Route("api/hid")]
    public class HidController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly ScpdWrite _writer;   // unified writer
        private readonly AeroChat.Controller _controller;
        private readonly ChannelPortRegistry _channelPortRegistry;
        private readonly TransactionExpectationService _transactionExpectationService;
        private readonly ILogger<HidController> _logger;

        // ✅ SINGLE VALID CONSTRUCTOR
        public HidController(
            AppDbContext dbContext,
            ScpdWrite writer,
            AeroChat.Controller controller,
            ChannelPortRegistry channelPortRegistry,
            TransactionExpectationService transactionExpectationService,
            ILogger<HidController> logger)
        {
            _dbContext = dbContext;
            _writer = writer;
            _controller = controller;
            _channelPortRegistry = channelPortRegistry;
            _transactionExpectationService = transactionExpectationService;
            _logger = logger;
        }

        // ---------------------------------------------
        // START IP SERVER
        // ---------------------------------------------
        [HttpPost("start-ipserver")]
        public IActionResult StartIpServer([FromBody] StartIpServerRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Request body is required." });

            if (request.ScpId <= 0)
                return BadRequest(new { error = "scpId must be greater than zero." });

            if (request.ChannelId <= 0)
                return BadRequest(new { error = "channelId must be greater than zero." });

            if (string.IsNullOrWhiteSpace(request.IpAddress) || !IPAddress.TryParse(request.IpAddress, out _))
                return BadRequest(new { error = "Invalid ipAddress" });

            if (request.Port <= 0 || request.Port > 65535)
                return BadRequest(new { error = "Invalid port" });

            // HID Initialization
            _writer.WriteCommand("11 512 512 0 0 1 0 0 0 0 0");

            // Create Channel
            _writer.WriteCommand($"012 {request.ChannelId} 4 0 0 {request.Port} 15000 \"\" 0");

            // Create SCP
            _writer.WriteCommand($"1013 {request.ScpId} 0 4 3 5000 \"{request.IpAddress}\" \"\" 15000 0 0 0 0 \"\"");

            // Attach SCP to channel
            _writer.WriteCommand($"207 {request.ScpId} {request.ChannelId} 0");

            _channelPortRegistry.SetPort(request.ChannelId, request.Port);

            return Ok(new { message = "IP server start commands sent." });
        }

        // ---------------------------------------------
        // RESET CONTROLLER
        // ---------------------------------------------
        [HttpPost("reset")]
        public IActionResult ResetController([FromBody] ResetRequest request)
        {
            if (request == null || request.ScpId <= 0)
                return BadRequest(new { error = "scpId must be greater than zero." });

            _controller.Send_CC_RESET(request.ScpId);

            return Ok(new { message = $"Reset command sent for SCP {request.ScpId}." });
        }

        // ---------------------------------------------
        // ID REPORT
        // ---------------------------------------------
        [HttpPost("id-report")]
        public IActionResult RequestIdReport([FromBody] IdReportRequest request)
        {
            if (request == null || request.ScpId <= 0)
                return BadRequest(new { error = "scpId must be greater than zero." });

            _writer.WriteCommand($"401 {request.ScpId}");

            return Ok(new { message = $"ID report command sent for SCP {request.ScpId}." });
        }

        // ---------------------------------------------
        // RAW COMMAND (NO MODEL REQUIRED)
        // ---------------------------------------------
        [HttpPost("send-raw")]

        public IActionResult SendRawCommand([FromBody] Dictionary<string, string> body)
        {
            if (!body.TryGetValue("command", out string cmdText))
                return BadRequest("Missing 'command' field");

            try
            {
                // HID Aero expects the command exactly as a single spaced string
                _writer.WriteCommand(cmdText);

                return Ok(new
                {
                    message = "Raw command sent to HID controller",
                    command = cmdText
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending raw HID command");
                return StatusCode(500, ex.Message);
            }
        }

        

        // ---------------------------------------------
        // GET STATUS APIs
        // ---------------------------------------------
        [HttpGet("command-status/{scpId}")]
        public async Task<ActionResult> GetLatestCommandStatus(short scpId)
        {
            var status = await _dbContext.CommandStatuses
                .Where(x => x.ScpId == scpId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            return Ok(status);
        }

        [HttpGet("id-report/{scpId}")]
        public async Task<ActionResult> GetLatestIdReport(short scpId)
        {
            var report = await _dbContext.IdReports
                .Where(x => x.ScpId == scpId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            return Ok(report);
        }

        [HttpGet("diagnostic/{scpId}")]
        public async Task<ActionResult> GetLatestDiagnostic(short scpId)
        {
            var diag = await _dbContext.Diagnostics
                .Where(x => x.ScpId == scpId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            return Ok(diag);
        }

        [HttpGet("comm-status/{scpId}")]
        public async Task<ActionResult> GetLatestCommStatus(short scpId)
        {
            var comm = await _dbContext.CommStatuses
                .Where(x => x.ScpId == scpId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            return Ok(comm);
        }

        // ---------------------------------------------
        // Request Models
        // ---------------------------------------------
        public class StartIpServerRequest
        {
            public short ScpId { get; set; }
            public short ChannelId { get; set; }
            public string IpAddress { get; set; } = string.Empty;
            public int Port { get; set; } = 3000;
        }

        public class ResetRequest
        {
            public short ScpId { get; set; }
        }

        public class IdReportRequest
        {
            public short ScpId { get; set; }
        }
    }
}
