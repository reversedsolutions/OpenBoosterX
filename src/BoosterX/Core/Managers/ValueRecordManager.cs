using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class ValueRecordManager : IEquatable<ValueRecordManager>, IDisplayNameModel
{
	private ValueRecord2 _valueRecord2;

	private string _text;

	private AbsolutePath _absolutePath;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(ValueRecordManager);

	public ValueRecordManager(ValueRecord2 valueRecord2, string text, AbsolutePath absolutePath)
	{
		_valueRecord2 = valueRecord2;
		_text = text;
		_absolutePath = absolutePath;
	}

	[CompilerGenerated]
	protected ValueRecordManager(ValueRecordManager valueRecordManager)
	{
		_valueRecord2 = valueRecordManager._valueRecord2;
		_text = valueRecordManager._text;
		_absolutePath = valueRecordManager._absolutePath;
	}

	public ValueRecord2 GetValueRecord2()
	{
		return _valueRecord2;
	}

	public void SetValueRecord2(ValueRecord2 valueRecord2)
	{
		_valueRecord2 = valueRecord2;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public AbsolutePath GetAbsolutePath2()
	{
		return GetAbsolutePath().CreateAbsolutePathString("__Installer").CreateAbsolutePathString("installerdata.xml");
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("EADesktopGame");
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
		builder.Append("EADesktopGameId = ");
		builder.Append(GetValueRecord2().ToString());
		builder.Append(", BaseSlug = ");
		builder.Append((object)GetText());
		builder.Append(", BaseInstallPath = ");
		builder.Append(GetAbsolutePath().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ValueRecordManager valueRecordManager, ValueRecordManager valueRecordManager2)
	{
		return !(valueRecordManager == valueRecordManager2);
	}

	[CompilerGenerated]
	public static bool operator ==(ValueRecordManager valueRecordManager, ValueRecordManager valueRecordManager2)
	{
		if ((object)valueRecordManager != valueRecordManager2)
		{
			return valueRecordManager?.Equals(valueRecordManager2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<ValueRecord2>.Default.GetHashCode(_valueRecord2)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_text)) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_absolutePath);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as ValueRecordManager);
	}

	[CompilerGenerated]
	public virtual bool Equals(ValueRecordManager valueRecordManager)
	{
		if ((object)this != valueRecordManager)
		{
			if ((object)valueRecordManager != null && TargetType == valueRecordManager.TargetType && EqualityComparer<ValueRecord2>.Default.Equals(_valueRecord2, valueRecordManager._valueRecord2) && EqualityComparer<string>.Default.Equals(_text, valueRecordManager._text))
			{
				return EqualityComparer<AbsolutePath>.Default.Equals(_absolutePath, valueRecordManager._absolutePath);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<ValueRecordManager>.Equals(ValueRecordManager valueRecordManager)
	{

		return this.Equals(valueRecordManager);
	}

	public virtual ValueRecordManager CreateValueRecordManager()
	{
		return new ValueRecordManager(this);
	}

	public void TryResolve(out ValueRecord2 valueRecord2, out string text, out AbsolutePath absolutePath)
	{
		valueRecord2 = GetValueRecord2();
		text = GetText();
		absolutePath = GetAbsolutePath();
	}
}
