using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class ChatSessionServiceHelper
{
	public static Task<ChatSessionService> CreateChatSessionServiceAsync()
	{
		return Task.FromResult(new ChatSessionService());
	}

	public static Task<ChatSessionService> CreateChatSessionServiceAsync2()
	{
		return Task.FromResult(new ChatSessionService());
	}
}
