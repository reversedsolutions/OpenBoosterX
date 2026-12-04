using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BoosterX.Core;

internal class CatalogItemIdModel : IEquatable<CatalogItemIdModel>
{
	private string _catalogItemId;

	private string _displayName;

	private string _installLocation;

	private string _manifestHash;

	private string _mainGameCatalogItemId;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(CatalogItemIdModel);

	public string CatalogItemId
	{
		[CompilerGenerated]
		get
		{
			return _catalogItemId;
		}
		[CompilerGenerated]
		set
		{
			_catalogItemId = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return _displayName;
		}
		[CompilerGenerated]
		set
		{
			_displayName = value;
		}
	}

	public string InstallLocation
	{
		[CompilerGenerated]
		get
		{
			return _installLocation;
		}
		[CompilerGenerated]
		set
		{
			_installLocation = value;
		}
	}

	public string ManifestHash
	{
		[CompilerGenerated]
		get
		{
			return _manifestHash;
		}
		[CompilerGenerated]
		set
		{
			_manifestHash = value;
		}
	}

	public string MainGameCatalogItemId
	{
		[CompilerGenerated]
		get
		{
			return _mainGameCatalogItemId;
		}
		[CompilerGenerated]
		set
		{
			_mainGameCatalogItemId = value;
		}
	}

	public CatalogItemIdModel(string CatalogItemId, string DisplayName, string InstallLocation, string ManifestHash, string MainGameCatalogItemId)
	{
		_catalogItemId = CatalogItemId;
		_displayName = DisplayName;
		_installLocation = InstallLocation;
		_manifestHash = ManifestHash;
		_mainGameCatalogItemId = MainGameCatalogItemId;
	}

	[CompilerGenerated]
	protected CatalogItemIdModel(CatalogItemIdModel catalogItemIdModel)
	{
		_catalogItemId = catalogItemIdModel._catalogItemId;
		_displayName = catalogItemIdModel._displayName;
		_installLocation = catalogItemIdModel._installLocation;
		_manifestHash = catalogItemIdModel._manifestHash;
		_mainGameCatalogItemId = catalogItemIdModel._mainGameCatalogItemId;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("ManifestFile");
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
		builder.Append("CatalogItemId = ");
		builder.Append((object)CatalogItemId);
		builder.Append(", DisplayName = ");
		builder.Append((object)DisplayName);
		builder.Append(", InstallLocation = ");
		builder.Append((object)InstallLocation);
		builder.Append(", ManifestHash = ");
		builder.Append((object)ManifestHash);
		builder.Append(", MainGameCatalogItemId = ");
		builder.Append((object)MainGameCatalogItemId);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CatalogItemIdModel catalogItemIdModel, CatalogItemIdModel catalogItemIdModel2)
	{
		return !(catalogItemIdModel == catalogItemIdModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(CatalogItemIdModel catalogItemIdModel, CatalogItemIdModel catalogItemIdModel2)
	{
		if ((object)catalogItemIdModel != catalogItemIdModel2)
		{
			return catalogItemIdModel?.Equals(catalogItemIdModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_catalogItemId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_displayName)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_installLocation)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_manifestHash)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_mainGameCatalogItemId);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as CatalogItemIdModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(CatalogItemIdModel catalogItemIdModel)
	{
		if ((object)this != catalogItemIdModel)
		{
			if ((object)catalogItemIdModel != null && TargetType == catalogItemIdModel.TargetType && EqualityComparer<string>.Default.Equals(_catalogItemId, catalogItemIdModel._catalogItemId) && EqualityComparer<string>.Default.Equals(_displayName, catalogItemIdModel._displayName) && EqualityComparer<string>.Default.Equals(_installLocation, catalogItemIdModel._installLocation) && EqualityComparer<string>.Default.Equals(_manifestHash, catalogItemIdModel._manifestHash))
			{
				return EqualityComparer<string>.Default.Equals(_mainGameCatalogItemId, catalogItemIdModel._mainGameCatalogItemId);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<CatalogItemIdModel>.Equals(CatalogItemIdModel catalogItemIdModel)
	{

		return this.Equals(catalogItemIdModel);
	}

	public virtual CatalogItemIdModel CreateCatalogItemIdModel()
	{
		return new CatalogItemIdModel(this);
	}

	public void TryResolve(out string value, out string text, out string text2, out string text3, out string text4)
	{
		value = CatalogItemId;
		text = DisplayName;
		text2 = InstallLocation;
		text3 = ManifestHash;
		text4 = MainGameCatalogItemId;
	}
}
