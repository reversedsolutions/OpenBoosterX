using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class ReadOnlyListHandler : IReadOnlyListProvider
{
	public Task<IReadOnlyList<string>> CreateReadOnlyListAsync(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run((Func<IReadOnlyList<string>>)delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: false);
			if (registryKey2 == null)
			{
				return Array.Empty<string>();
			}
			return registryKey2.GetSubKeyNames();
		}, cancellationToken);
	}

	Task<IReadOnlyList<string>> IReadOnlyListProvider.CreateReadOnlyListAsync(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.CreateReadOnlyListAsync(hive, text, registryView, cancellationToken);
	}

	public Task<object> LoadAsync(RegistryHive hive, string text, string text2, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: false);
			return registryKey2?.GetValue(text2);
		}, cancellationToken);
	}

	Task<object> IReadOnlyListProvider.LoadAsync(RegistryHive hive, string text, string text2, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.LoadAsync(hive, text, text2, registryView, cancellationToken);
	}

	public Task ApplyRegistryHiveAsync(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			using RegistryKey registryKey2 = registryKey.CreateSubKey(text, writable: true);
			registryKey2.SetValue(text2, obj3, registryValueKind);
		}, cancellationToken);
	}

	Task IReadOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.ApplyRegistryHiveAsync(hive, text, text2, obj3, registryValueKind, registryView, cancellationToken);
	}

	public Task ApplyRegistryHiveAsync2(RegistryHive hive, string text, string text2, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: true);
			registryKey2?.DeleteValue(text2, throwOnMissingValue: false);
		}, cancellationToken);
	}

	Task IReadOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive hive, string text, string text2, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.ApplyRegistryHiveAsync2(hive, text, text2, registryView, cancellationToken);
	}

	public Task ApplyRegistryHiveAsync3(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			using (registryKey.CreateSubKey(text, writable: true))
			{
			}
		}, cancellationToken);
	}

	Task IReadOnlyListProvider.ApplyRegistryHiveAsync3(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.ApplyRegistryHiveAsync3(hive, text, registryView, cancellationToken);
	}

	public Task ApplyRegistryHiveAsync4(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			try
			{
				registryKey.DeleteSubKeyTree(text, throwOnMissingSubKey: false);
			}
			catch (UnauthorizedAccessException)
			{
				throw;
			}
		}, cancellationToken);
	}

	Task IReadOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.ApplyRegistryHiveAsync4(hive, text, registryView, cancellationToken);
	}

	public Task<bool> CreateBooleanAsync(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: false);
			return registryKey2 != null;
		}, cancellationToken);
	}

	Task<bool> IReadOnlyListProvider.CreateBooleanAsync(RegistryHive hive, string text, RegistryView registryView, CancellationToken cancellationToken)
	{

		return this.CreateBooleanAsync(hive, text, registryView, cancellationToken);
	}
}
