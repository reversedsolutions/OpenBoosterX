using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace BoosterX.Core;

public interface IReadOnlyListProvider
{
	Task<IReadOnlyList<string>> CreateReadOnlyListAsync(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken);

	Task<object> LoadAsync(RegistryHive hive, string text, string text2, RegistryView registryView, CancellationToken cancellationToken);

	Task ApplyRegistryHiveAsync(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView, CancellationToken cancellationToken);

	Task ApplyRegistryHiveAsync2(RegistryHive hive, string text, string text2, RegistryView registryView, CancellationToken cancellationToken);

	Task ApplyRegistryHiveAsync3(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken);

	Task ApplyRegistryHiveAsync4(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken);

	Task<bool> CreateBooleanAsync(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken);
}
