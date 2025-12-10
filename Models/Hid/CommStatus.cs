using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace KestrelServiceDemo.Models.Hid
{
	public class CommStatus
	{
		public int Id { get; set; }
		public short ScpId { get; set; }
		public int ChannelId { get; set; }
		public int StatusCode { get; set; }
		public string StatusDescription { get; set; } = string.Empty;
		public int ErrorCode { get; set; }
		public string ErrorDescription { get; set; } = string.Empty;
		public int CurrentPrimaryComm { get; set; }
		public int PreviousPrimaryComm { get; set; }
		public int Port { get; set; }
		public DateTime CreatedAt { get; set; }
		public string RawMessage { get; set; } = string.Empty;

		[NotMapped]
		public string CurrentPrimaryCommDisplay => $"{CurrentPrimaryComm} - {AeroChat.Description.GetChannelCommStatus((short)CurrentPrimaryComm)}";

		[NotMapped]
		public string PreviousPrimaryCommDisplay => $"{PreviousPrimaryComm} - {AeroChat.Description.GetChannelCommStatus((short)PreviousPrimaryComm)}";
	}
}
