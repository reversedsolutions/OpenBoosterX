using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal class PathModel : IEquatable<PathModel>, IDisplayNameModel
{
	private ValueRecord6 _id;

	private string _name;

	private AbsolutePath _absolutePath;

	private ulong _uInt64;

	private WineDataService _wineDataService;

	private OSPlatform _oSPlatform;

	private IReadOnlyList<ValueRecord6> _items;

	public ValueRecord6 Id
	{
		[CompilerGenerated]
		get
		{
			return _id;
		}
		[CompilerGenerated]
		set
		{
			_id = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _name;
		}
		[CompilerGenerated]
		set
		{
			_name = value;
		}
	}

	public AbsolutePath Path
	{
		[CompilerGenerated]
		get
		{
			return _absolutePath;
		}
		[CompilerGenerated]
		set
		{
			_absolutePath = value;
		}
	}

	public WineDataService WineDataService
	{
		get
		{
			return _wineDataService;
		}
		set
		{
			_wineDataService = value;
		}
	}

	public PathModel(ValueRecord6 valueRecord6, string text, AbsolutePath absolutePath, ulong count3, WineDataService wineDataService, OSPlatform oSPlatform, IReadOnlyList<ValueRecord6> items)
	{
		_id = valueRecord6;
		_name = text;
		_absolutePath = absolutePath;
		_uInt64 = count3;
		_wineDataService = wineDataService;
		_oSPlatform = oSPlatform;
		_items = items;
	}

	[CompilerGenerated]
	protected PathModel(PathModel pathModel)
	{
		_id = pathModel._id;
		_name = pathModel._name;
		_absolutePath = pathModel._absolutePath;
		_uInt64 = pathModel._uInt64;
		_wineDataService = pathModel._wineDataService;
		_oSPlatform = pathModel._oSPlatform;
		_items = pathModel._items;
	}

	protected new virtual Type GetType()
	{
		return typeof(PathModel);
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetNumber(ulong value)
	{
		_uInt64 = value;
	}

	public OSPlatform GetOSPlatform()
	{
		return _oSPlatform;
	}

	public void SetOSPlatform(OSPlatform oSPlatform)
	{
		_oSPlatform = oSPlatform;
	}

	public IReadOnlyList<ValueRecord6> GetReadOnlyList()
	{
		return _items;
	}

	public void SetValueRecord6(IReadOnlyList<ValueRecord6> items)
	{
		_items = items;
	}

	public CustomAbsolutePathManager22 GetCustomAbsolutePathManager22()
	{
		if ((object)WineDataService == null)
		{
			return null;
		}
		CustomAbsolutePathManager22 customAbsolutePathManager = new CustomAbsolutePathManager22();
		customAbsolutePathManager.SetAbsolutePath(WineDataService.GetAbsolutePath().CreateAbsolutePathString("pfx"));
		customAbsolutePathManager.SetText("steamuser");
		return customAbsolutePathManager;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("HeroicGOGGame");
		stringBuilder.Append(" { ");
		if (BuildText(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	protected virtual bool BuildText(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Id = ");
		builder.Append(Id.ToString());
		builder.Append(", Name = ");
		builder.Append((object)Name);
		builder.Append(", Path = ");
		builder.Append(Path.ToString());
		builder.Append(", BuildId = ");
		builder.Append(GetUInt64().ToString());
		builder.Append(", WineData = ");
		builder.Append(WineDataService);
		builder.Append(", Platform = ");
		builder.Append(GetOSPlatform().ToString());
		builder.Append(", InstalledDLCs = ");
		builder.Append(GetReadOnlyList());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PathModel pathModel, PathModel pathModel2)
	{
		return !(pathModel == pathModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(PathModel pathModel, PathModel pathModel2)
	{
		if ((object)pathModel != pathModel2)
		{
			return pathModel?.Equals(pathModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<ValueRecord6>.Default.GetHashCode(_id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_name)) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_absolutePath)) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(_uInt64)) * -1521134295 + EqualityComparer<WineDataService>.Default.GetHashCode(_wineDataService)) * -1521134295 + EqualityComparer<OSPlatform>.Default.GetHashCode(_oSPlatform)) * -1521134295 + EqualityComparer<IReadOnlyList<ValueRecord6>>.Default.GetHashCode(_items);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as PathModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(PathModel pathModel)
	{
		if ((object)this != pathModel)
		{
			if ((object)pathModel != null && GetType() == pathModel.GetType() && EqualityComparer<ValueRecord6>.Default.Equals(_id, pathModel._id) && EqualityComparer<string>.Default.Equals(_name, pathModel._name) && EqualityComparer<AbsolutePath>.Default.Equals(_absolutePath, pathModel._absolutePath) && EqualityComparer<ulong>.Default.Equals(_uInt64, pathModel._uInt64) && EqualityComparer<WineDataService>.Default.Equals(_wineDataService, pathModel._wineDataService) && EqualityComparer<OSPlatform>.Default.Equals(_oSPlatform, pathModel._oSPlatform))
			{
				return EqualityComparer<IReadOnlyList<ValueRecord6>>.Default.Equals(_items, pathModel._items);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<PathModel>.Equals(PathModel pathModel)
	{

		return this.Equals(pathModel);
	}

	public virtual PathModel CreatePathModel()
	{
		return new PathModel(this);
	}

	public void TryResolve(out ValueRecord6 valueRecord6, out string text, out AbsolutePath absolutePath, out ulong count3, out WineDataService wineDataService, out OSPlatform oSPlatform, out IReadOnlyList<ValueRecord6> items)
	{
		valueRecord6 = Id;
		text = Name;
		absolutePath = Path;
		count3 = GetUInt64();
		wineDataService = WineDataService;
		oSPlatform = GetOSPlatform();
		items = GetReadOnlyList();
	}
}
