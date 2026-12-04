using System;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
internal sealed class SuppressMessageAttribute : Attribute
{
	public string Name { get; }

	public string Name2 { get; }

	public string Scope { get; set; }

	public string Name3 { get; set; }

	public string Name4 { get; set; }

	public string Name5 { get; set; }

	public SuppressMessageAttribute(string value, string text)
	{
		Name = value;
		Name2 = text;
	}
}
