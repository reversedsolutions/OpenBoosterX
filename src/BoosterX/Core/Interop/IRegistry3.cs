using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal interface IRegistry3 : IDisposable
{
	IRegistry3 ResolveIRegistry3(string value);

	IEnumerable<string> GetString();

	IEnumerable<string> GetString2();

	RegistryResult ReadRegistryValue(string value);

	string GetText();

	object Compute(string value);

	bool TryGetValue(string value, out object target);

	string FormatText(string value);

	bool TryGetValue2(string value, out string text);
}
