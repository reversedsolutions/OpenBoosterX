using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ChatSessionService
{
	internal sealed class ContentItem
	{
		private readonly string _text;

		private readonly List<ByteEntry> _list;

		public string Content { get; }

		private ContentItem(string value, string text, List<ByteEntry> items)
		{
			_text = value;
			Content = text ?? string.Empty;
			_list = items ?? new List<ByteEntry>();
		}

		public string GetText()
		{
			return _text;
		}

		public List<ByteEntry> GetList()
		{
			return _list;
		}

		public CancellationTokenHandler.RoleItem GetRoleItem()
		{
			CancellationTokenHandler.RoleItem roleItem = new CancellationTokenHandler.RoleItem
			{
				Role = GetText(),
				Content = Content,
				Images = new List<CancellationTokenHandler.MimeTypeItem>()
			};
			foreach (ByteEntry item in GetList())
			{
				CancellationTokenHandler.MimeTypeItem mimeTypeItem = item.GetMimeTypeItem();
				if (mimeTypeItem != null)
				{
					roleItem.Images.Add(mimeTypeItem);
				}
			}
			return roleItem;
		}

		public static ContentItem Create(string value)
		{
			return new ContentItem("system", value, new List<ByteEntry>());
		}

		public static ContentItem CreateString(string value)
		{
			return new ContentItem("assistant", value, new List<ByteEntry>());
		}

		public static ContentItem Create2(string value, List<ByteEntry> items)
		{
			return new ContentItem("user", value, items);
		}
	}

	private readonly CancellationTokenHandler _cancellationTokenHandler = new CancellationTokenHandler();

	private readonly List<ContentItem> _list = new List<ContentItem>();

	private readonly List<ContentItem> _list2 = new List<ContentItem>();

	private int _number;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private int _number2;

	private string _text3 = "assistant";

	private Func<string> _func = () => LicenseManager.LicenseKey ?? string.Empty;

	private Func<string> _func2 = () => WmiQueryService2.QueryWmi();

	internal string _text4 = string.Empty;

	internal int GetNumber()
	{
		return _number;
	}

	internal void SetNumber(int value)
	{
		_number = value;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal void SetTextString(string value)
	{
		_text2 = value;
	}

	internal int GetNumber2()
	{
		return _number2;
	}

	internal void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal void SetText2(string value)
	{
		_text3 = value;
	}

	internal Func<string> GetFunc()
	{
		return _func;
	}

	internal void SetFunc(Func<string> selector)
	{
		_func = selector;
	}

	internal Func<string> GetFunc2()
	{
		return _func2;
	}

	internal void SetFuncString(Func<string> selector)
	{
		_func2 = selector;
	}

	internal string GetText4()
	{
		return _text4;
	}

	internal void RunAction(string value)
	{
		if (!value.IsNullOrEmptyOrLiteralNull())
		{
			_text4 = value;
			AppLogger.Error("[ChatSession] AI chat error: " + value);
		}
	}

	internal void AddEntry(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			_list.Add(ContentItem.Create(value));
		}
	}

	internal void RunActionString(string value, ByteEntry[] byteEntryArray)
	{
		AddEntry2(null, value, byteEntryArray);
	}

	internal void RunAction2(string value, string text, ByteEntry[] byteEntryArray)
	{
		AddEntry2(value, text, byteEntryArray);
	}

	internal void RunAction3(string value)
	{
		AddEntryString(value);
	}

	internal void AddEntryString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			_list.Add(ContentItem.CreateString(value));
		}
	}

	internal async Task<string> FormatTextAsync(CancellationToken cancellationToken)
	{
		CancellationTokenHandler.ProKeyItem proKeyItem = GetProKeyItem();
		CancellationTokenHandler.MessageItem messageItem = await _cancellationTokenHandler.ResolveMessageItemAsync(proKeyItem, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (messageItem.GetFlag() && !string.IsNullOrWhiteSpace(messageItem.Message))
		{
			RunAction(string.Empty);
			_list.Add(ContentItem.CreateString(messageItem.Message));
			return messageItem.Message;
		}
		RunAction(messageItem.Message ?? string.Empty);
		return string.Empty;
	}

	internal async Task<bool> ValidateAsync(Action<string> callback, CancellationToken cancellationToken)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("tokenHandler");
		}
		return await IsValidTypeItemAsync(delegate(CancellationTokenHandler.TypeItem typeItem8)
		{
			if (typeItem8.IsContent)
			{
				callback(typeItem8.Content);
			}
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal async Task<bool> IsValidTypeItemAsync(Action<CancellationTokenHandler.TypeItem> callback, CancellationToken cancellationToken)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("chunkHandler");
		}
		StringBuilder builder = new StringBuilder();
		CancellationTokenHandler.ProKeyItem proKeyItem = GetProKeyItem();
		CancellationTokenHandler.MessageItem messageItem = await _cancellationTokenHandler.BuildTextAsync(proKeyItem, delegate(CancellationTokenHandler.TypeItem typeItem6)
		{
			if (!cancellationToken.IsCancellationRequested && !string.IsNullOrEmpty(typeItem6.Content))
			{
				callback(typeItem6);
				if (typeItem6.IsContent)
				{
					builder.Append(typeItem6.Content);
				}
			}
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!messageItem.GetFlag())
		{
			RunAction(messageItem.Message ?? string.Empty);
			return false;
		}
		RunAction(string.Empty);
		string value = ((!string.IsNullOrEmpty(messageItem.Message)) ? messageItem.Message : builder.ToString());
		if (!string.IsNullOrEmpty(value))
		{
			_list.Add(ContentItem.CreateString(value));
		}
		return true;
	}

	internal Task<bool> ValidateAsyncInt32(Action<int, string> callback, CancellationToken cancellationToken)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		return ValidateAsync(delegate(string value10)
		{
			callback(0, value10);
		}, cancellationToken);
	}

	internal List<RoleModel> GetRoleModel()
	{
		List<RoleModel> list = new List<RoleModel>();
		foreach (ContentItem item in _list)
		{
			if (item.GetText() == "system")
			{
				continue;
			}
			RoleModel roleModel = new RoleModel
			{
				Role = item.GetText(),
				Content = item.Content
			};
			foreach (ByteEntry item2 in item.GetList())
			{
				CancellationTokenHandler.MimeTypeItem mimeTypeItem = item2.GetMimeTypeItem();
				if (mimeTypeItem != null)
				{
					roleModel.Images.Add(new MimeTypeModel
					{
						MimeType = mimeTypeItem.MimeType,
						Data = mimeTypeItem.Data,
						Url = mimeTypeItem.Url
					});
				}
			}
			list.Add(roleModel);
		}
		return list;
	}

	internal void ResetState(IEnumerable<RoleModel> items)
	{
		_list.Clear();
		_list.AddRange(CreateContentItem(items));
	}

	internal void ResetStateRoleModel(IEnumerable<RoleModel> items)
	{
		_list2.Clear();
		_list2.AddRange(CreateContentItem(items));
	}

	private static IEnumerable<ContentItem> CreateContentItem(IEnumerable<RoleModel> items)
	{
		if (items == null)
		{
			yield break;
		}
		foreach (RoleModel item in items)
		{
			if (item == null || string.IsNullOrWhiteSpace(item.Role))
			{
				continue;
			}
			string text = item.Role.ToLowerInvariant();
			string value = item.Content ?? string.Empty;
			if (text == "system")
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					yield return ContentItem.Create(value);
				}
				continue;
			}
			if (text == "assistant")
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					yield return ContentItem.CreateString(value);
				}
				continue;
			}
			List<ByteEntry> list = new List<ByteEntry>();
			foreach (MimeTypeModel item2 in item.Images ?? new List<MimeTypeModel>())
			{
				list.Add(ResolveByteEntry(item2));
			}
			if (!string.IsNullOrWhiteSpace(value) || list.Count > 0)
			{
				yield return ContentItem.Create2(value, list);
			}
		}
	}

	private static ByteEntry ResolveByteEntry(MimeTypeModel mimeTypeModel)
	{
		if (mimeTypeModel == null)
		{
			throw new InvalidDataException("Chat history contains an empty image record.");
		}
		if (!string.IsNullOrWhiteSpace(mimeTypeModel.Url))
		{
			return ByteEntry.CreateString(mimeTypeModel.Url);
		}
		if (string.IsNullOrWhiteSpace(mimeTypeModel.Data))
		{
			throw new InvalidDataException("Chat history image payload is empty.");
		}
		return ByteEntry.Create(Convert.FromBase64String(mimeTypeModel.Data), mimeTypeModel.MimeType);
	}

	private void AddEntry2(string value, string text, ByteEntry[] byteEntryArray)
	{
		List<ByteEntry> list = new List<ByteEntry>();
		if (byteEntryArray != null)
		{
			list.AddRange(byteEntryArray.Where((ByteEntry byteEntry22) => byteEntry22 != null));
		}
		string text2 = text ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text2) && list.Count == 0)
		{
			throw new ArgumentException("User input must include text or images.", "text");
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			text2 = "[" + value + "]\n" + text2;
		}
		_list.Add(ContentItem.Create2(text2, list));
	}

	internal CancellationTokenHandler.ProKeyItem GetProKeyItem()
	{
		Func<string> func = GetFunc();
		string text;
		if (func != null)
		{
			text = func();
			if (text != null)
			{
				goto IL_001b;
			}
		}
		text = string.Empty;
		goto IL_001b;
		IL_0037:
		string text2;
		string hardwareId = (string)text2;
		string proKey;
		CancellationTokenHandler.ProKeyItem obj = new CancellationTokenHandler.ProKeyItem
		{
			ProKey = proKey,
			HardwareId = hardwareId,
			Model = GetNumber(),
			ModelId = GetText(),
			CatalogVersion = GetNumber2(),
			ReasoningEffort = GetText2()
		};
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		object obj2;
		if ((object)version != null)
		{
			obj2 = version.ToString();
			if (obj2 != null)
			{
				goto IL_00a1;
			}
		}
		obj2 = "0.0.0.0";
		goto IL_00a1;
		IL_00a1:
		obj.AppVersion = (string)obj2;
		obj.Mode = GetText3();
		CancellationTokenHandler.ProKeyItem proKeyItem = obj;
		foreach (ContentItem item in _list2.Concat(_list))
		{
			proKeyItem.Messages.Add(item.GetRoleItem());
		}
		return proKeyItem;
		IL_001b:
		proKey = text;
		Func<string> func2 = GetFunc2();
		if (func2 != null)
		{
			text2 = func2();
			if (text2 != null)
			{
				goto IL_0037;
			}
		}
		text2 = string.Empty;
		goto IL_0037;
	}
}
