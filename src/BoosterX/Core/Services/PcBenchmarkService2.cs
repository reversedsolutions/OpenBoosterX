using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Community;

namespace BoosterX.Core;

internal sealed class PcBenchmarkService2
{
	private readonly string _name;

	private readonly Dictionary<string, ImageSource> _cache = new Dictionary<string, ImageSource>();

	internal PcBenchmarkService2(string value = null)
	{
		_name = value ?? Path.Combine(BoosterX.Modules.PcBenchmark.HistoryHelper.GetString(), "BadgeIcons");
	}

	internal ImageSource ResolveImageSource(CommunityBadge communityBadge)
	{
		if (!_cache.TryGetValue(communityBadge.IconHash + communityBadge.Color, out var value))
		{
			return null;
		}
		return value;
	}

	internal async Task WriteFileAsync(CommunityBadge communityBadge, CryptoServiceManager cryptoServiceManager, CancellationToken cancellationToken)
	{
		if (!Regex.IsMatch(communityBadge.IconHash ?? string.Empty, "\\A[a-f0-9]{64}\\z") || !Regex.IsMatch(communityBadge.Color ?? string.Empty, "\\A#[A-Fa-f0-9]{6}\\z"))
		{
			return;
		}
		string key = communityBadge.IconHash + communityBadge.Color;
		if (_cache.ContainsKey(key))
		{
			return;
		}
		string text = Path.Combine(_name, communityBadge.IconHash + ".svg");
		string text2 = null;
		try
		{
			if (File.Exists(text) && new FileInfo(text).Length <= 8192L)
			{
				text2 = File.ReadAllText(text);
			}
		}
		catch (IOException)
		{
			AppLogger.Warn("[PCBenchmark] Badge icon cache read failed.");
		}
		catch (UnauthorizedAccessException)
		{
			AppLogger.Warn("[PCBenchmark] Badge icon cache inaccessible.");
		}
		if (text2 == null || ComputeHash(text2) != communityBadge.IconHash)
		{
			text2 = (string)(await cryptoServiceManager.LoadAsync<JObject>("/icons/" + communityBadge.IconHash, cancellationToken))["svg"];
		}
		ImageSource value = MatchPattern(text2, communityBadge.IconHash, communityBadge.Color);
		if (_cache.Count >= 128)
		{
			_cache.Clear();
		}
		_cache[key] = value;
		try
		{
			Directory.CreateDirectory(_name);
			File.WriteAllText(text, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			foreach (FileInfo item in new DirectoryInfo(_name).GetFiles("*.svg").OrderByDescending((FileInfo fileInfo5) => fileInfo5.LastWriteTimeUtc).Skip(128))
			{
				if (Regex.IsMatch(item.Name, "\\A[a-f0-9]{64}\\.svg\\z"))
				{
					item.Delete();
				}
			}
		}
		catch (IOException)
		{
			AppLogger.Warn("[PCBenchmark] Badge icon cache write failed.");
		}
		catch (UnauthorizedAccessException)
		{
			AppLogger.Warn("[PCBenchmark] Badge icon cache is read-only.");
		}
	}

	internal static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return string.Concat(sHA.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty)).Select((byte data6) => data6.ToString("x2")));
	}

	internal static ImageSource MatchPattern(string value, string text, string text2)
	{
		if (value != null && value.Length <= 8192 && !(ComputeHash(value) != text))
		{
			using (XmlReader reader = XmlReader.Create(new StringReader(value), new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit,
				XmlResolver = null,
				MaxCharactersInDocument = 8192L
			}))
			{
				XElement root = XDocument.Load(reader).Root;
				XNamespace xNamespace = "http://www.w3.org/2000/svg";
				bool flag;
				if (!(flag = root?.Name != xNamespace + "svg" || (string)root.Attribute("viewBox") != "0 0 24 24"))
				{
					int num = root.Elements().Count();
					bool flag2 = ((num < 1 || num > 8) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					throw new InvalidDataException("Invalid SVG.");
				}
				SolidColorBrush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(text2));
				DrawingGroup drawingGroup = new DrawingGroup();
				drawingGroup.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0.0, 0.0, 24.0, 24.0))));
				foreach (XElement item in root.Elements())
				{
					if (item.Name != xNamespace + "path" || item.HasElements || item.Attributes().Any((XAttribute xAttribute7) => xAttribute7.Name != "d" && xAttribute7.Name != "fill" && xAttribute7.Name != "fill-rule"))
					{
						throw new InvalidDataException("Unsupported SVG element.");
					}
					string text3 = (string)item.Attribute("d");
					if (string.IsNullOrEmpty(text3) || text3.Length > 4096 || !Regex.IsMatch(text3, "\\A[MmZzLlHhVvCcSsQqTtAa0-9eE+.,\\s-]+\\z"))
					{
						throw new InvalidDataException("Invalid SVG path.");
					}
					Geometry geometry = Geometry.Parse("F1 " + text3);
					drawingGroup.Children.Add(new GeometryDrawing(brush, null, geometry));
				}
				drawingGroup.ClipGeometry = new RectangleGeometry(new Rect(0.0, 0.0, 24.0, 24.0));
				DrawingImage drawingImage = new DrawingImage(drawingGroup);
				drawingImage.Freeze();
				return drawingImage;
			}
		}
		throw new InvalidDataException("Invalid icon hash.");
	}
}
