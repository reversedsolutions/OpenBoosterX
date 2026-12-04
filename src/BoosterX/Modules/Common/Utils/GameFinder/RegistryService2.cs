using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.Common.Utils.GameFinder;

public sealed class RegistryService2
{
	private static RegistryService2 _registryService2;

	private Dictionary<string, string> _cache = new Dictionary<string, string>();

	private string _text = string.Empty;

	private string _text2;

	private string _text3;

	private string _text4;

	private List<string> _items;

	public static RegistryService2 GetInstance()
	{
		if (_registryService2 == null)
		{
			_registryService2 = new RegistryService2();
		}
		return _registryService2;
	}

	public Dictionary<string, string> GetDictionary()
	{
		if (_cache.Count == 0)
		{
			foreach (string item in GetList())
			{
				try
				{
					VPropertyManager vPropertyManager = new VPropertyManager(GetText3() + "\\userdata\\" + item + "\\config\\localconfig.vdf").ReadFile();
					_cache.Add(vPropertyManager.FormatText(new List<string> { "friends" }, "PersonaName"), item.ToString());
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to get account name for Steam user: " + item, exception);
				}
			}
		}
		return _cache;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public List<string> GetList()
	{
		return _items;
	}

	public void SetList(List<string> items)
	{
		_items = items;
	}

	public string ReadRegistryValue()
	{
		string text = (string)Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", string.Empty);
		string path = Path.Combine(text, "steamapps", "libraryfolders.vdf");
		if (!File.Exists(path))
		{
			return null;
		}
		List<string> list = new List<string>();
		list.Add(Path.Combine(text));
		List<string> list2 = list;
		string[] array = File.ReadAllLines(path);
		Regex regex = new Regex("\\\"(([^\\\"]*):\\\\([^\\\"]*))\\\"");
		string[] array2 = array;
		foreach (string input in array2)
		{
			if (regex.IsMatch(input))
			{
				string value = regex.Matches(input)[0].Groups[1].Value;
				list2.Add(value.Replace("\\\\", "\\"));
			}
		}
		foreach (string item in list2)
		{
			string text2 = Path.Combine(item, "steamapps\\common\\Counter-Strike Global Offensive");
			if (Directory.Exists(text2))
			{
				return text2.ToString();
			}
		}
		return null;
	}

	public string ReadRegistryValue2()
	{
		return (string)Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", string.Empty);
	}

	public List<string> GetString()
	{
		List<string> list = new List<string>();
		string[] directories = Directory.GetDirectories(ReadRegistryValue2() + "\\userdata");
		foreach (string text in directories)
		{
			list.Add(text.Split('\\').Last());
		}
		return list;
	}
}
