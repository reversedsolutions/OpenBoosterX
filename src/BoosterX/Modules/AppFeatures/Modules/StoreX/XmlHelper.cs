using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public static class XmlHelper
{
	private static readonly HttpService _httpService = new HttpService();

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static string _text;

	private static DateTime _timestamp;

	private static readonly string _name = string.Empty;

	public static async Task<string> FormatTextAsync(string value, string text, CancellationToken cancellationToken)
	{
		string arg = await RunSynchronizedAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string text2 = string.Format(FormatText("WUIDRequest.xml"), arg, value, text ?? _name);
		return HttpUtility.HtmlDecode(await FormatTextAsyncUri(CoreUtility19.Uri, text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public static async Task<IList<UriEntry>> ResolveListAsync(string value, string text, CancellationToken cancellationToken)
	{
		return await ResolveListAsyncString(await FormatTextAsync(value, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static Task<IList<UriEntry>> ResolveListAsyncString(string value, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		IList<UriEntry> list = new List<UriEntry>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(value);
		foreach (XmlNode item in xmlDocument.GetElementsByTagName("AppxMetadata"))
		{
			cancellationToken.ThrowIfCancellationRequested();
			XmlAttributeCollection attributes = item.Attributes;
			if ((attributes == null || attributes.Count >= 3) && item.FirstChild != null)
			{
				XmlNode xmlNode30 = ResolveXmlNode(item, "UpdateInfo");
				XmlNode xmlNode31 = ResolveXmlNode2(xmlNode30, "UpdateIdentity");
				string text2 = xmlNode31?.Attributes?["UpdateID"]?.Value;
				string text3 = xmlNode31?.Attributes?["RevisionNumber"]?.Value;
				string text = item.Attributes["PackageMoniker"]?.Value;
				XmlNode xmlNode32 = xmlDocument.GetElementsByTagName("File").Cast<XmlNode>().FirstOrDefault((XmlNode xmlNode27) => string.Equals(xmlNode27.Attributes?["InstallerSpecificIdentifier"]?.Value, text, StringComparison.OrdinalIgnoreCase) && Validate(xmlNode27.Attributes?["FileName"]?.Value)) ?? ResolveXmlNode2(xmlNode30, "Files")?.ChildNodes.Cast<XmlNode>().FirstOrDefault((XmlNode xmlNode28) => xmlNode28.LocalName == "File" && Validate(xmlNode28.Attributes?["FileName"]?.Value) && (xmlNode28.Attributes?["InstallerSpecificIdentifier"] == null || xmlNode28.Attributes["InstallerSpecificIdentifier"].Value == text));
				list.Add(new UriEntry(item.Attributes["PackageMoniker"]?.Value, null, UriHelper2.ResolveBoosterXOptionKind8(item.Attributes["PackageType"]?.Value), JsonConvert.DeserializeObject<Blob_versionDto>(item.FirstChild.InnerText), text2, text3)
				{
					Text4 = xmlNode32?.Attributes?["Digest"]?.Value,
					Text5 = xmlNode32?.Attributes?["DigestAlgorithm"]?.Value,
					Length = (long.TryParse(xmlNode32?.Attributes?["Size"]?.Value, out var result) ? result : 0L)
				});
			}
		}
		return Task.FromResult(list);
	}

	public static async Task<string> RunSynchronizedAsync(CancellationToken cancellationToken)
	{
		if (!string.IsNullOrWhiteSpace(_text) && DateTime.UtcNow < _timestamp)
		{
			return _text;
		}
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!string.IsNullOrWhiteSpace(_text) && DateTime.UtcNow < _timestamp)
			{
				return _text;
			}
			string xml = await FormatTextAsyncUri(CoreUtility19.Uri, FormatText("GetCookie.xml"), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("EncryptedData");
			if (elementsByTagName.Count == 0 || string.IsNullOrWhiteSpace(elementsByTagName[0].InnerText))
			{
				throw new InvalidDataException("FE3 cookie response does not contain EncryptedData.");
			}
			_text = elementsByTagName[0].InnerText;
			_timestamp = DateTime.UtcNow.AddHours(6.0);
			return _text;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static void TryResolve(string value, out IList<string> items, out IList<string> items2, out IList<string> items3)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(value);
		items3 = new List<string>();
		items2 = new List<string>();
		items = new List<string>();
		foreach (XmlNode item in xmlDocument.GetElementsByTagName("SecuredFragment"))
		{
			string value2 = item.ParentNode.ParentNode.FirstChild.Attributes[0].Value;
			string value3 = item.ParentNode.ParentNode.FirstChild.Attributes[1].Value;
			items3.Add(value2);
			items.Add(value3);
		}
	}

	public static async Task<IList<Uri>> ResolveListAsync2(IList<string> items, IList<string> items2, string text2, CancellationToken cancellationToken)
	{
		IList<Uri> list = new List<Uri>();
		for (int i = 0; i < items.Count; i++)
		{
			list.Add(await ResolveUriAsync(items[i], items2[i], text2, cancellationToken, null).ConfigureAwait(continueOnCapturedContext: false));
		}
		return list;
	}

	public static async Task<Uri> ResolveUriAsync(string value, string text, string text2, CancellationToken cancellationToken, string text4)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			string text5 = string.Format(FormatText("FE3FileUrl.xml"), value, text, text2 ?? _name);
			return ResolveUri(await FormatTextAsyncUri(CoreUtility19.Uri2, text5, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), text4);
		}
		throw new ArgumentException("FE3 update and revision IDs are required.");
	}

	internal static bool Validate(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return new string[4] { ".appx", ".appxbundle", ".msix", ".msixbundle" }.Any((string value30) => value.EndsWith(value30, StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	internal static Uri ResolveUri(string value, string text)
	{
		List<XElement> source = XDocument.Parse(value).Descendants().Where((XElement xElement14) => xElement14.Name.LocalName == "FileLocation")
			.ToList()
			.Where((XElement xElement2) => string.IsNullOrWhiteSpace(text) || xElement2.Elements().Any((XElement xElement3) => xElement3.Name.LocalName == "FileDigest" && xElement3.Value == text))
			.ToList();
		if (string.IsNullOrWhiteSpace(text) && source.SelectMany((XElement xElement15) => xElement15.Elements().Where((XElement xElement16) => xElement16.Name.LocalName == "FileDigest")).Select((XElement xElement17) => xElement17.Value).Distinct()
			.Count() > 1)
		{
			throw new InvalidDataException("FE3 returned several files without matching package metadata.");
		}
		Uri result;
		return source.SelectMany((XElement xElement18) => xElement18.Elements().Where((XElement xElement19) => xElement19.Name.LocalName == "Url")).Select((XElement xElement20) => (!Uri.TryCreate(xElement20.Value, UriKind.Absolute, out result)) ? null : result).Where((Uri uri21) => uri21 != null && (uri21.Scheme == Uri.UriSchemeHttps || uri21.Scheme == Uri.UriSchemeHttp))
			.OrderByDescending((Uri uri22) => uri22.Scheme == Uri.UriSchemeHttps)
			.FirstOrDefault() ?? throw new InvalidDataException("FE3 did not return a URL matching the package file digest.");
	}

	private static async Task<string> FormatTextAsyncUri(Uri uri, string text, CancellationToken cancellationToken)
	{
		int num = 0;
		while (true)
		{
			using (StringContent content = new StringContent(text, Encoding.UTF8, "application/soap+xml"))
			{
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, uri)
				{
					Content = content
				};
				using HttpResponseMessage httpResponseMessage = await _httpService.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (num != 0 || (httpResponseMessage.StatusCode != (HttpStatusCode)429 && httpResponseMessage.StatusCode < HttpStatusCode.InternalServerError))
				{
					httpResponseMessage.EnsureSuccessStatusCode();
					string obj = await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
					XElement xElement26 = XDocument.Parse(obj).Descendants().FirstOrDefault((XElement xElement23) => xElement23.Name.LocalName == "Fault");
					if (xElement26 != null)
					{
						throw new InvalidDataException("FE3 SOAP fault: " + string.Join(" ", xElement26.Descendants().Where(delegate(XElement xElement24)
						{
							switch (xElement24.Name.LocalName)
							{
							default:
								return false;
							case "faultcode":
							case "faultstring":
							case "Text":
								return true;
							}
						}).Select((XElement xElement25) => xElement25.Value)));
					}
					return obj;
				}
				await Task.Delay(750, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			num++;
		}
	}

	private static XmlNode ResolveXmlNode(XmlNode xmlNode, string text)
	{
		XmlNode xmlNode2 = xmlNode?.ParentNode;
		while (true)
		{
			if (xmlNode2 != null)
			{
				if (string.Equals(xmlNode2.LocalName, text, StringComparison.Ordinal))
				{
					break;
				}
				xmlNode2 = xmlNode2.ParentNode;
				continue;
			}
			return null;
		}
		return xmlNode2;
	}

	private static XmlNode ResolveXmlNode2(XmlNode xmlNode, string text)
	{
		if (xmlNode == null)
		{
			return null;
		}
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			if (!string.Equals(childNode.LocalName, text, StringComparison.Ordinal))
			{
				XmlNode xmlNode3 = ResolveXmlNode2(childNode, text);
				if (xmlNode3 != null)
				{
					return xmlNode3;
				}
				continue;
			}
			return childNode;
		}
		return null;
	}

	private static string FormatText(string value)
	{
		string empty = string.Empty;
		string name = "BoosterX.Modules.AppFeatures.Modules.StoreX.Infrastructure.StoreLib.Xml." + value;
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
		StreamReader streamReader = new StreamReader(stream);
		try
		{
			return streamReader.ReadToEnd();
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}
}
