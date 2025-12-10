using System;
using System.Threading;

namespace KestrelServiceDemo.Services
{
	public class ScpListenerState
	{
		private int _messageCount;
		private int _commandStatusCount;
		private int _idReportCount;
		private int _diagnosticCount;

		public DateTime? LastMessageAtUtc { get; private set; }

		public int TotalMessages => _messageCount;
		public int CommandStatusMessages => _commandStatusCount;
		public int IdReportMessages => _idReportCount;
		public int DiagnosticMessages => _diagnosticCount;

		public void RecordMessage()
		{
			LastMessageAtUtc = DateTime.UtcNow;
			Interlocked.Increment(ref _messageCount);
		}

		public void RecordCommandStatus() => Interlocked.Increment(ref _commandStatusCount);
		public void RecordIdReport() => Interlocked.Increment(ref _idReportCount);
		public void RecordDiagnostic() => Interlocked.Increment(ref _diagnosticCount);
	}
}
