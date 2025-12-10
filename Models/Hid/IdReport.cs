using System;

namespace KestrelServiceDemo.Models.Hid
{
	public class IdReport
	{
		public int Id { get; set; }
		public short ScpId { get; set; }
		public int DeviceId { get; set; }
		public int DeviceVersion { get; set; }
		public string FirmwareVersion { get; set; } = string.Empty;
		public string SerialNumber { get; set; } = string.Empty;
		public int RamSize { get; set; }
		public int RamFree { get; set; }
		public string MacAddress { get; set; } = string.Empty;
		public int DbMax { get; set; }
		public int DbActive { get; set; }
		public int TlsStatus { get; set; }
		public int ConfigFlags { get; set; }
		public int OperatingMode { get; set; }
		public int HardwareId { get; set; }
		public int HardwareRevision { get; set; }
		public int HardwareComponentId { get; set; }
		public DateTime CreatedAt { get; set; }
		public string RawMessage { get; set; } = string.Empty;
	}
}
