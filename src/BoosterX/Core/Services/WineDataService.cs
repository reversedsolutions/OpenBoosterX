using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class WineDataService : IEquatable<WineDataService>
{
	private AbsolutePath _absolutePath;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary;

	private BinModel _binModel;

	public WineDataService(AbsolutePath absolutePath, IReadOnlyDictionary<string, string> map, BinModel binModel)
	{
		_absolutePath = absolutePath;
		_readOnlyDictionary = map;
		_binModel = binModel;
	}

	[CompilerGenerated]
	protected WineDataService(WineDataService wineDataService)
	{
		_absolutePath = wineDataService._absolutePath;
		_readOnlyDictionary = wineDataService._readOnlyDictionary;
		_binModel = wineDataService._binModel;
	}

	protected new virtual Type GetType()
	{
		return typeof(WineDataService);
	}

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public IReadOnlyDictionary<string, string> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, string> map)
	{
		_readOnlyDictionary = map;
	}

	public BinModel GetBinModel()
	{
		return _binModel;
	}

	public void SetBinModel(BinModel binModel)
	{
		_binModel = binModel;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("WineData");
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
		builder.Append("WinePrefixPath = ");
		builder.Append(GetAbsolutePath().ToString());
		builder.Append(", EnvironmentVariables = ");
		builder.Append(GetReadOnlyDictionary());
		builder.Append(", WineVersion = ");
		builder.Append(GetBinModel());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WineDataService wineDataService, WineDataService wineDataService2)
	{
		return !(wineDataService == wineDataService2);
	}

	[CompilerGenerated]
	public static bool operator ==(WineDataService wineDataService, WineDataService wineDataService2)
	{
		if ((object)wineDataService != wineDataService2)
		{
			return wineDataService?.Equals(wineDataService2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_absolutePath)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(_readOnlyDictionary)) * -1521134295 + EqualityComparer<BinModel>.Default.GetHashCode(_binModel);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as WineDataService);
	}

	[CompilerGenerated]
	public virtual bool Equals(WineDataService wineDataService)
	{
		if ((object)this != wineDataService)
		{
			if ((object)wineDataService != null && GetType() == wineDataService.GetType() && EqualityComparer<AbsolutePath>.Default.Equals(_absolutePath, wineDataService._absolutePath) && EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(_readOnlyDictionary, wineDataService._readOnlyDictionary))
			{
				return EqualityComparer<BinModel>.Default.Equals(_binModel, wineDataService._binModel);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<WineDataService>.Equals(WineDataService wineDataService)
	{

		return this.Equals(wineDataService);
	}

	public virtual WineDataService CreateWineDataService()
	{
		return new WineDataService(this);
	}

	public void TryResolve(out AbsolutePath absolutePath, out IReadOnlyDictionary<string, string> map, out BinModel binModel)
	{
		absolutePath = GetAbsolutePath();
		map = GetReadOnlyDictionary();
		binModel = GetBinModel();
	}
}
