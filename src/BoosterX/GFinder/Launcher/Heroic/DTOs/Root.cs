using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using BoosterX.Core;

namespace GFinder.Launcher.Heroic.DTOs;

internal class Root : IEquatable<Root>
{
	private IReadOnlyList<PlatformModel> _installed;

	[JsonPropertyName("installed")]
	public IReadOnlyList<PlatformModel> Installed
	{
		[CompilerGenerated]
		get
		{
			return _installed;
		}
		[CompilerGenerated]
		set
		{
			_installed = value;
		}
	}

	public Root(IReadOnlyList<PlatformModel> Installed)
	{
		_installed = Installed;
	}

	[CompilerGenerated]
	protected Root(Root root)
	{
		_installed = root._installed;
	}

	protected new virtual Type GetType()
	{
		return typeof(Root);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("Root");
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
		builder.Append("Installed = ");
		builder.Append(Installed);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Root root, Root root2)
	{
		return !(root == root2);
	}

	[CompilerGenerated]
	public static bool operator ==(Root root, Root root2)
	{
		if ((object)root != root2)
		{
			return root?.Equals(root2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<IReadOnlyList<PlatformModel>>.Default.GetHashCode(_installed);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as Root);
	}

	[CompilerGenerated]
	public virtual bool Equals(Root root)
	{
		if ((object)this != root)
		{
			if ((object)root != null && GetType() == root.GetType())
			{
				return EqualityComparer<IReadOnlyList<PlatformModel>>.Default.Equals(_installed, root._installed);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<Root>.Equals(Root root)
	{

		return this.Equals(root);
	}

	public virtual Root CreateRoot()
	{
		return new Root(this);
	}

	public void TryResolve(out IReadOnlyList<PlatformModel> items)
	{
		items = Installed;
	}
}
