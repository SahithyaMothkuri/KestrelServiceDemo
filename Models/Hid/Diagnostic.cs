using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace KestrelServiceDemo.Models.Hid
{
	public class Diagnostic
	{
		public int Id { get; set; }
		public short ScpId { get; set; }
		public int ErrorCode { get; set; }
		public int CurrentPrimaryComm { get; set; }
		public int PreviousPrimaryComm { get; set; }
		public string MessageText { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public string RawMessage { get; set; } = string.Empty;

		[NotMapped]
		public string CurrentPrimaryCommDisplay => $"{CurrentPrimaryComm} - {AeroChat.Description.GetChannelCommStatus((short)CurrentPrimaryComm)}";

		[NotMapped]
		public string PreviousPrimaryCommDisplay => $"{PreviousPrimaryComm} - {AeroChat.Description.GetChannelCommStatus((short)PreviousPrimaryComm)}";
	}
}
