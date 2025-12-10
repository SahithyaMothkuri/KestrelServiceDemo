using System.Collections.Concurrent;

namespace KestrelServiceDemo.Services
{
	public class ChannelPortRegistry
	{
		private readonly ConcurrentDictionary<short, int> _channelPorts = new();

		public void SetPort(short channelId, int port)
		{
			_channelPorts[channelId] = port;
		}

		public int? GetPort(short channelId)
		{
			return _channelPorts.TryGetValue(channelId, out var port) ? port : null;
		}
	}
}
