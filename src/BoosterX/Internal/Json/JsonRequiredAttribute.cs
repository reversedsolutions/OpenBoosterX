using System;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
internal sealed class JsonRequiredAttribute : Attribute
{
}
