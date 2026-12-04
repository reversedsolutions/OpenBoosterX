using System;

namespace WinABFeature.Exceptions;

public class FeaturePropertyOverflowException : Exception
{
	public FeaturePropertyOverflowException(string propertyName, int maximumValue)
		: base($"{propertyName} must not be higher than {maximumValue}.")
	{
	}
}
