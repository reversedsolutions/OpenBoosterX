using System;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal readonly struct ErrorMessage
{
	public readonly string Name;

	public ErrorMessage(string value)
	{
		Name = value;
	}

	public ErrorMessage(Exception exception)
	{
		Name = exception.ToString();
	}

	public ErrorMessage(Exception exception, string text)
	{
		Name = $"{text}:\n{exception}";
	}

	public override string ToString()
	{
		return Name;
	}

	public static explicit operator string(ErrorMessage errorMessage)
	{
		return errorMessage.Name;
	}

	public static implicit operator ErrorMessage(string value)
	{
		return new ErrorMessage(value);
	}

	public override bool Equals(object value)
	{
		if (value != null)
		{
			if (!(value is string b))
			{
				if (value is ErrorMessage errorMessage)
				{
					return string.Equals(Name, errorMessage.Name, StringComparison.InvariantCulture);
				}
				return false;
			}
			return string.Equals(Name, b, StringComparison.InvariantCulture);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (Name != null)
		{
			return StringComparer.InvariantCulture.GetHashCode(Name);
		}
		return 0;
	}
}
