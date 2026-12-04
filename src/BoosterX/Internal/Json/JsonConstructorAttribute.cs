using System;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false)]
internal sealed class JsonConstructorAttribute : Attribute
{
}
