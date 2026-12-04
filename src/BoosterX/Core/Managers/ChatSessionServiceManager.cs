using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ChatSessionServiceManager
{
	private readonly ChatSessionService _chatSessionService;

	private ChatSessionServiceManager(ChatSessionService chatSessionService)
	{
		_chatSessionService = chatSessionService ?? throw new ArgumentNullException("session");
		_chatSessionService.SetNumberInt32(2);
		_chatSessionService.SetNumber(Convert.ToInt32(AppSettings.Stored.GetTweaXModel().GetValueOrDefault()));
		_chatSessionService.SetText(AppSettings.Stored.GetTweaXModelId() ?? string.Empty);
	}

	internal static async Task<ChatSessionServiceManager> GetChatSessionServiceManagerAsync()
	{
		return new ChatSessionServiceManager(await ChatSessionServiceHelper.CreateChatSessionServiceAsync());
	}

	internal int CalculateValue()
	{
		return _chatSessionService.GetNumber();
	}

	internal void RunAction(int value)
	{
		_chatSessionService.SetNumber(value);
	}

	internal string GetText()
	{
		return _chatSessionService.GetText();
	}

	internal void RunActionString(string value)
	{
		_chatSessionService.SetText(value ?? string.Empty);
	}

	internal string GetText2()
	{
		return _chatSessionService.GetText3();
	}

	internal void RunAction2(string value)
	{
		_chatSessionService.SetText2(value ?? "assistant");
	}

	internal string GetText3()
	{
		return _chatSessionService.GetText2();
	}

	internal void RunAction3(string value)
	{
		_chatSessionService.SetTextString(value ?? string.Empty);
	}

	internal void RunAction4(string value)
	{
		_chatSessionService.AddEntry(value);
	}

	internal void RunAction5(string value)
	{
		_chatSessionService.AddEntryString(value);
	}

	internal void RunAction6(string value, ByteEntry byteEntry)
	{
		if (byteEntry != null)
		{
			_chatSessionService.RunActionString(value, new ByteEntry[1] { byteEntry });
		}
		else
		{
			_chatSessionService.RunActionString(value, Array.Empty<ByteEntry>());
		}
	}

	internal async Task<bool> ValidateAsync(Action<string> callback, CancellationToken cancellationToken)
	{
		return await _chatSessionService.ValidateAsync(callback, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal async Task<bool> IsValidTypeItemAsync(Action<CancellationTokenHandler.TypeItem> callback, CancellationToken cancellationToken)
	{
		return await _chatSessionService.IsValidTypeItemAsync(callback, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal Task<string> FormatTextAsync(CancellationToken cancellationToken)
	{
		return _chatSessionService.FormatTextAsync(cancellationToken);
	}

	internal string GetText4()
	{
		return _chatSessionService.GetText4();
	}

	internal List<RoleModel> GetRoleModel()
	{
		return _chatSessionService.GetRoleModel();
	}

	internal void ApplyRoleModel(IEnumerable<RoleModel> items)
	{
		_chatSessionService.ResetState(items);
	}

	internal void ApplyRoleModel2(IEnumerable<RoleModel> items)
	{
		_chatSessionService.ResetStateRoleModel(items);
	}
}
