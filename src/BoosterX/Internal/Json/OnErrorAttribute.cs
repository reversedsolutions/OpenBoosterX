using System;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class OnErrorAttribute : Attribute
{
}
