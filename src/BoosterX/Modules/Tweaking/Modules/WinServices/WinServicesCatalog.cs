using System.Collections.Generic;
using BoosterX.Core;
using Material.Icons;

namespace BoosterX.Modules.Tweaking.Modules.WinServices;

public sealed class WinServicesCatalog
{
	public enum Kind
	{

	}

	public sealed class IsRedItem
	{
		private string _text;

		public bool IsRed { get; set; }

		public List<string> Services { get; set; }

		public MaterialIconKind Icon { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}
	}

	public sealed class SubEntry
	{
		private List<IsRedItem> _list;

		public List<IsRedItem> GetList()
		{
			return _list;
		}

		public void SetList(List<IsRedItem> items)
		{
			_list = items;
		}
	}

	public static bool IsValidServiceNameModel3(ServiceNameModel3 serviceNameModel3)
	{
		return TweaksResourceLoader2.GetInstance()[WindowsServiceHelper.FormatTextString(serviceNameModel3.ServiceName)] != null;
	}
}
