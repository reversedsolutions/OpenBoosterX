using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public interface IJsonContractProvider
{
	JsonContract ResolveJsonContract(Type type);
}
