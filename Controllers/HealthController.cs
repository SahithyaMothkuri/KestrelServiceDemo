using System.Threading.Tasks;
using KestrelServiceDemo.Data;
using KestrelServiceDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KestrelServiceDemo.Controllers
{
	[ApiController]
	[Route("api/health")]
	public class HealthController : ControllerBase
	{
		private readonly AppDbContext _dbContext;
		private readonly ScpListenerState _listenerState;

		public HealthController(AppDbContext dbContext, ScpListenerState listenerState)
		{
			_dbContext = dbContext;
			_listenerState = listenerState;
		}

		[HttpGet]
		public async Task<IActionResult> Get()
		{
			bool dbConnected;
			try
			{
				dbConnected = await _dbContext.Database.CanConnectAsync();
			}
			catch
			{
				dbConnected = false;
			}

			return Ok(new
			{
				status = "ok",
				dbConnected,
				listenerMessages = _listenerState.TotalMessages,
				listenerCommandStatus = _listenerState.CommandStatusMessages,
				listenerIdReport = _listenerState.IdReportMessages,
				listenerDiagnostic = _listenerState.DiagnosticMessages,
				lastListenerMessageUtc = _listenerState.LastMessageAtUtc
			});
		}
	}
}
