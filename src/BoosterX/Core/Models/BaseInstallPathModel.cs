using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace BoosterX.Core;

internal class BaseInstallPathModel : IEquatable<BaseInstallPathModel>
{
	private string _baseInstallPath;

	private string _baseSlug;

	private string _installCheck;

	private string _softwareId;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(BaseInstallPathModel);

	public string BaseInstallPath
	{
		[CompilerGenerated]
		get
		{
			return _baseInstallPath;
		}
		[CompilerGenerated]
		set
		{
			_baseInstallPath = value;
		}
	}

	public string BaseSlug
	{
		[CompilerGenerated]
		get
		{
			return _baseSlug;
		}
		[CompilerGenerated]
		set
		{
			_baseSlug = value;
		}
	}

	public string InstallCheck
	{
		[CompilerGenerated]
		get
		{
			return _installCheck;
		}
		[CompilerGenerated]
		set
		{
			_installCheck = value;
		}
	}

	[JsonPropertyName("softwareId")]
	public string SoftwareId
	{
		[CompilerGenerated]
		get
		{
			return _softwareId;
		}
		[CompilerGenerated]
		set
		{
			_softwareId = value;
		}
	}

	public BaseInstallPathModel(string BaseInstallPath, string BaseSlug, string InstallCheck, string SoftwareId)
	{
		_baseInstallPath = BaseInstallPath;
		_baseSlug = BaseSlug;
		_installCheck = InstallCheck;
		_softwareId = SoftwareId;
	}

	[CompilerGenerated]
	protected BaseInstallPathModel(BaseInstallPathModel baseInstallPathModel)
	{
		_baseInstallPath = baseInstallPathModel._baseInstallPath;
		_baseSlug = baseInstallPathModel._baseSlug;
		_installCheck = baseInstallPathModel._installCheck;
		_softwareId = baseInstallPathModel._softwareId;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("InstallInfo");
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
		builder.Append("BaseInstallPath = ");
		builder.Append((object)BaseInstallPath);
		builder.Append(", BaseSlug = ");
		builder.Append((object)BaseSlug);
		builder.Append(", InstallCheck = ");
		builder.Append((object)InstallCheck);
		builder.Append(", SoftwareId = ");
		builder.Append((object)SoftwareId);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BaseInstallPathModel baseInstallPathModel, BaseInstallPathModel baseInstallPathModel2)
	{
		return !(baseInstallPathModel == baseInstallPathModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(BaseInstallPathModel baseInstallPathModel, BaseInstallPathModel baseInstallPathModel2)
	{
		if ((object)baseInstallPathModel != baseInstallPathModel2)
		{
			return baseInstallPathModel?.Equals(baseInstallPathModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_baseInstallPath)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_baseSlug)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_installCheck)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_softwareId);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as BaseInstallPathModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(BaseInstallPathModel baseInstallPathModel)
	{
		if ((object)this != baseInstallPathModel)
		{
			if ((object)baseInstallPathModel != null && TargetType == baseInstallPathModel.TargetType && EqualityComparer<string>.Default.Equals(_baseInstallPath, baseInstallPathModel._baseInstallPath) && EqualityComparer<string>.Default.Equals(_baseSlug, baseInstallPathModel._baseSlug) && EqualityComparer<string>.Default.Equals(_installCheck, baseInstallPathModel._installCheck))
			{
				return EqualityComparer<string>.Default.Equals(_softwareId, baseInstallPathModel._softwareId);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<BaseInstallPathModel>.Equals(BaseInstallPathModel baseInstallPathModel)
	{

		return this.Equals(baseInstallPathModel);
	}

	public virtual BaseInstallPathModel CreateBaseInstallPathModel()
	{
		return new BaseInstallPathModel(this);
	}

	public void TryResolve(out string value, out string text, out string text2, out string text3)
	{
		value = BaseInstallPath;
		text = BaseSlug;
		text2 = InstallCheck;
		text3 = SoftwareId;
	}
}
