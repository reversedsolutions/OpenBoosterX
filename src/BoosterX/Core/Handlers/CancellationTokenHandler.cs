using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CancellationTokenHandler
{
	private sealed class SuccessItem
	{
		public bool Success { get; set; }

		public string Message { get; set; }
	}

	internal sealed class ProKeyItem
	{
		[JsonProperty("ProKey")]
		public string ProKey { get; set; } = string.Empty;


		[JsonProperty("HardwareId")]
		public string HardwareId { get; set; } = string.Empty;


		[JsonProperty("Model")]
		public int Model { get; set; }

		[JsonProperty("ModelId")]
		public string ModelId { get; set; } = string.Empty;


		[JsonProperty("CatalogVersion")]
		public int CatalogVersion { get; set; }

		[JsonProperty("ReasoningEffort")]
		public string ReasoningEffort { get; set; } = string.Empty;


		[JsonProperty("AppVersion")]
		public string AppVersion { get; set; } = string.Empty;


		[JsonProperty("Mode")]
		public string Mode { get; set; } = "assistant";


		[JsonProperty("Messages")]
		public List<RoleItem> Messages { get; set; }

		public ProKeyItem()
		{
			Messages = new List<RoleItem>();
		}
	}

	internal sealed class RoleItem
	{
		[JsonProperty("Role")]
		public string Role { get; set; } = string.Empty;


		[JsonProperty("Content")]
		public string Content { get; set; } = string.Empty;


		[JsonProperty("Images")]
		public List<MimeTypeItem> Images { get; set; }

		public RoleItem()
		{
			Images = new List<MimeTypeItem>();
		}
	}

	internal sealed class MessageItem
	{
		private bool _flag;

		public string Message { get; private set; }

		private MessageItem(bool enabled, string text)
		{
			SetFlag(enabled);
			Message = text;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		private void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public static MessageItem Create(string value)
		{
			return new MessageItem(enabled: true, value);
		}

		public static MessageItem CreateString(string value)
		{
			return new MessageItem(enabled: false, value);
		}
	}

	internal sealed class MimeTypeItem
	{
		[JsonProperty("MimeType")]
		public string MimeType { get; set; } = "image/png";


		[JsonProperty("Data")]
		public string Data { get; set; } = string.Empty;


		[JsonProperty("Url")]
		public string Url { get; set; } = string.Empty;

	}

	private sealed class SuccessItem2
	{
		public bool Success { get; set; }

		public string Code { get; set; }

		public string Message { get; set; }
	}

	internal sealed class TypeItem
	{
		public string Type { get; set; } = "content";


		public string Content { get; set; } = string.Empty;


		public bool IsContent => string.Equals(Type, "content", StringComparison.OrdinalIgnoreCase);

		public bool IsReasoning => string.Equals(Type, "reasoning", StringComparison.OrdinalIgnoreCase);

		public bool IsError => string.Equals(Type, "error", StringComparison.OrdinalIgnoreCase);

		public static TypeItem Create(string value)
		{
			return new TypeItem
			{
				Type = "content",
				Content = (value ?? string.Empty)
			};
		}
	}

	public async Task<MessageItem> BuildTextAsync(ProKeyItem proKeyItem, Action<TypeItem> callback, CancellationToken cancellationToken)
	{
		using HttpResponseMessage httpResponseMessage = await BoosterXApiClient.SendHttpRequestAsyncString("TweaXStream", proKeyItem, HttpCompletionOption.ResponseHeadersRead, cancellationToken, "2").ConfigureAwait(continueOnCapturedContext: false);
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			return MessageItem.CreateString(await FormatTextAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false));
		}
		try
		{
			using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.Equals(httpResponseMessage.Content.Headers.ContentType?.MediaType, "application/x-ndjson", StringComparison.OrdinalIgnoreCase))
			{
				char[] array = new char[512];
				while (true)
				{
					cancellationToken.ThrowIfCancellationRequested();
					int num = await streamReader.ReadAsync(array, 0, array.Length).ConfigureAwait(continueOnCapturedContext: false);
					if (num == 0)
					{
						break;
					}
					string value = new string(array, 0, num);
					if (!string.IsNullOrEmpty(value))
					{
						TypeItem obj = TypeItem.Create(value);
						callback?.Invoke(obj);
						stringBuilder.Append(value);
					}
				}
			}
			else
			{
				while (true)
				{
					cancellationToken.ThrowIfCancellationRequested();
					string text = await streamReader.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false);
					if (text == null)
					{
						break;
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						continue;
					}
					TypeItem typeItem;
					try
					{
						typeItem = JsonConvert.DeserializeObject<TypeItem>(text);
					}
					catch (BoosterXException3)
					{
						await BoosterXApiClient.ApplyHttpResponseMessageAsync(httpResponseMessage, "invalid stream response").ConfigureAwait(continueOnCapturedContext: false);
						return MessageItem.CreateString("AI stream protocol parsing failed");
					}
					if (typeItem != null && !string.IsNullOrEmpty(typeItem.Content))
					{
						if (typeItem.IsError)
						{
							return MessageItem.CreateString(typeItem.Content);
						}
						callback?.Invoke(typeItem);
						if (typeItem.IsContent)
						{
							stringBuilder.Append(typeItem.Content);
						}
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				return MessageItem.Create(stringBuilder.ToString());
			}
			await BoosterXApiClient.ApplyHttpResponseMessageAsync(httpResponseMessage, "empty stream response").ConfigureAwait(continueOnCapturedContext: false);
			return MessageItem.CreateString("AI service returned an empty response");
		}
		catch (IOException) when (!cancellationToken.IsCancellationRequested)
		{
			await BoosterXApiClient.ApplyHttpResponseMessageAsync(httpResponseMessage, "stream body interrupted").ConfigureAwait(continueOnCapturedContext: false);
			throw;
		}
	}

	public async Task<MessageItem> ResolveMessageItemAsync(ProKeyItem proKeyItem, CancellationToken cancellationToken)
	{
		using HttpResponseMessage httpResponseMessage = await BoosterXApiClient.SendHttpRequestAsyncString("TweaXComplete", proKeyItem, HttpCompletionOption.ResponseContentRead, cancellationToken, null).ConfigureAwait(continueOnCapturedContext: false);
		string value = await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			return MessageItem.CreateString(FormatText(value));
		}
		try
		{
			SuccessItem successItem = JsonConvert.DeserializeObject<SuccessItem>(value);
			if (successItem != null)
			{
				if (!successItem.Success)
				{
					return MessageItem.CreateString(successItem.Message);
				}
				return MessageItem.Create(successItem.Message ?? string.Empty);
			}
			await BoosterXApiClient.ApplyHttpResponseMessageAsync(httpResponseMessage, "empty completion response").ConfigureAwait(continueOnCapturedContext: false);
			return MessageItem.CreateString("AI service unavailable");
		}
		catch
		{
			await BoosterXApiClient.ApplyHttpResponseMessageAsync(httpResponseMessage, "invalid completion response").ConfigureAwait(continueOnCapturedContext: false);
			return MessageItem.CreateString("AI response parsing failed");
		}
	}

	private static async Task<string> FormatTextAsync(HttpResponseMessage httpResponseMessage)
	{
		try
		{
			return FormatText(await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
		}
		catch
		{
			return "Service error (" + (int)httpResponseMessage.StatusCode + ")";
		}
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "AI service unavailable";
		}
		try
		{
			SuccessItem2 successItem = JsonConvert.DeserializeObject<SuccessItem2>(value);
			if (successItem != null && !string.IsNullOrWhiteSpace(successItem.Message))
			{
				return successItem.Message;
			}
		}
		catch
		{
		}
		return "AI service unavailable";
	}
}
