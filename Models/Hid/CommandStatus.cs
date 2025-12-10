using System;

namespace KestrelServiceDemo.Models.Hid
{
	public class CommandStatus
	{
		public int Id { get; set; }
		public short ScpId { get; set; }
		public int CommandTag { get; set; }
		public string StatusText { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public string RawMessage { get; set; } = string.Empty;
	}
}
