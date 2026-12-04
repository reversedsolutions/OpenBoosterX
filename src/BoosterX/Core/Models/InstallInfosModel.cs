using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BoosterX.Core;

internal class InstallInfosModel : IEquatable<InstallInfosModel>
{
	private List<BaseInstallPathModel> _installInfos;

	private VersionModel4 _schema;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(InstallInfosModel);

	public List<BaseInstallPathModel> InstallInfos
	{
		[CompilerGenerated]
		get
		{
			return _installInfos;
		}
		[CompilerGenerated]
		set
		{
			_installInfos = value;
		}
	}

	public VersionModel4 Schema
	{
		[CompilerGenerated]
		get
		{
			return _schema;
		}
		[CompilerGenerated]
		set
		{
			_schema = value;
		}
	}

	public InstallInfosModel(List<BaseInstallPathModel> InstallInfos, VersionModel4 Schema)
	{
		_installInfos = InstallInfos;
		_schema = Schema;
	}

	[CompilerGenerated]
	protected InstallInfosModel(InstallInfosModel installInfosModel)
	{
		_installInfos = installInfosModel._installInfos;
		_schema = installInfosModel._schema;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("InstallInfoFile");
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
		builder.Append("InstallInfos = ");
		builder.Append(InstallInfos);
		builder.Append(", Schema = ");
		builder.Append(Schema);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(InstallInfosModel installInfosModel, InstallInfosModel installInfosModel2)
	{
		return !(installInfosModel == installInfosModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(InstallInfosModel installInfosModel, InstallInfosModel installInfosModel2)
	{
		if ((object)installInfosModel != installInfosModel2)
		{
			return installInfosModel?.Equals(installInfosModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<List<BaseInstallPathModel>>.Default.GetHashCode(_installInfos)) * -1521134295 + EqualityComparer<VersionModel4>.Default.GetHashCode(_schema);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as InstallInfosModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(InstallInfosModel installInfosModel)
	{
		if ((object)this != installInfosModel)
		{
			if ((object)installInfosModel != null && TargetType == installInfosModel.TargetType && EqualityComparer<List<BaseInstallPathModel>>.Default.Equals(_installInfos, installInfosModel._installInfos))
			{
				return EqualityComparer<VersionModel4>.Default.Equals(_schema, installInfosModel._schema);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<InstallInfosModel>.Equals(InstallInfosModel installInfosModel)
	{

		return this.Equals(installInfosModel);
	}

	public virtual InstallInfosModel CreateInstallInfosModel()
	{
		return new InstallInfosModel(this);
	}

	public void TryResolve(out List<BaseInstallPathModel> items, out VersionModel4 versionModel4)
	{
		items = InstallInfos;
		versionModel4 = Schema;
	}
}
