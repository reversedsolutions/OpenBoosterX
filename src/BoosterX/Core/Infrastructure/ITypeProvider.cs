using System;

namespace BoosterX.Core;

public interface ITypeProvider
{
	Type BindToType(string value, string text);

	void BindToName(Type type, out string text, out string text2);
}
