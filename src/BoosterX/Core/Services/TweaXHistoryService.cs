using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class TweaXHistoryService
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly UTF8Encoding _uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text13, "history.v1.json");
	}

	internal static bool Matches(VersionModel14 versionModel14, Func<string, string> selector)
	{
		if (versionModel14.Version >= 2)
		{
			return false;
		}
		foreach (TitleModel2 item in versionModel14.Conversations ?? new List<TitleModel2>())
		{
			List<RoleModel> source = item.Transcript ?? new List<RoleModel>();
			bool flag = string.Equals(source.FirstOrDefault()?.Role, "system", StringComparison.OrdinalIgnoreCase);
			List<RoleModel> list = source.Where((RoleModel roleModel9) => roleModel9 != null && !string.Equals(roleModel9.Role, "system", StringComparison.OrdinalIgnoreCase)).ToList();
			if (flag && !item.IsCreationMode && MatchesRoleModel(list, item.DisplayMessages, selector))
			{
				list.RemoveRange(0, 8);
			}
			item.Transcript = list;
		}
		versionModel14.Version = 2;
		return true;
	}

	private static bool MatchesRoleModel(List<RoleModel> items, List<IsUserModel> items2, Func<string, string> selector)
	{
		if (items.Count < 8)
		{
			return false;
		}
		bool flag = true;
		int num = 0;
		while (true)
		{
			if (num < 8)
			{
				string b = ((num % 2 == 0) ? "user" : "assistant");
				if (!string.Equals(items[num].Role, b, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				List<MimeTypeModel> images = items[num].Images;
				if (images != null && images.Count > 0)
				{
					break;
				}
				string arg = ((num % 2 == 0) ? "AppendUserInput" : "ExampleChatbotOutput") + (num / 2 + 1);
				flag &= string.Equals(items[num].Content, selector(arg), StringComparison.Ordinal);
				num++;
				continue;
			}
			if (flag)
			{
				return true;
			}
			if (items2 == null)
			{
				return false;
			}
			List<string> list = items2.Where((IsUserModel isUserModel10) => isUserModel10 != null && isUserModel10.IsUser && !isUserModel10.IsSystemMessage).Select((IsUserModel isUserModel11) => isUserModel11.Message ?? string.Empty).ToList();
			List<string> list2 = items.Skip(8).Where((RoleModel roleModel12) => string.Equals(roleModel12.Role, "user", StringComparison.OrdinalIgnoreCase)).Select((RoleModel roleModel13) => roleModel13.Content ?? string.Empty)
				.ToList();
			if (list.Count == list2.Count)
			{
				return list.Zip(list2, (string value14, string text14P1) => string.Equals(text14P1, value14, StringComparison.Ordinal) || string.Equals(text14P1, "USER MESSAGE:\n" + value14, StringComparison.Ordinal)).All((bool enabled15) => enabled15);
			}
			return false;
		}
		return false;
	}

	public async Task<VersionModel14> RunSynchronizedAsync(CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!File.Exists(GetText()))
			{
				return new VersionModel14();
			}
			return await Task.Run(() => JsonConvert.DeserializeObject<VersionModel14>(File.ReadAllText(GetText(), _uTF8Encoding)) ?? new VersionModel14(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (ex is IOException || ex is BoosterXException3 || ex is UnauthorizedAccessException)
		{
			AppLogger.WarnString("[TweaXHistory] Failed to load chat history.", ex);
			return new VersionModel14();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public async Task RunSynchronizedAsyncVersionModel14(VersionModel14 versionModel14, CancellationToken cancellationToken)
	{
		if (versionModel14 == null)
		{
			throw new ArgumentNullException("document");
		}
		string text = JsonConvert.FormatText13(versionModel14, (JsonSerializerResult3)1);
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await Task.Run(delegate
			{
				Directory.CreateDirectory(DisabledDevicesService.Text13);
				string text2 = GetText() + "." + Guid.NewGuid().ToString("N") + ".tmp";
				File.WriteAllText(text2, text, _uTF8Encoding);
				if (File.Exists(GetText()))
				{
					File.Replace(text2, GetText(), null);
				}
				else
				{
					File.Move(text2, GetText());
				}
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_semaphore.Release();
		}
	}
}
