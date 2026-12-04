using System;
using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal static class RegistryHiveExtensions
{
	public static string FormatText(this RegistryHive registryHive)
	{
		return registryHive switch
		{
			RegistryHive.ClassesRoot => "HKEY_CLASSES_ROOT", 
			RegistryHive.CurrentUser => "HKEY_CURRENT_USER", 
			RegistryHive.LocalMachine => "HKEY_LOCAL_MACHINE", 
			RegistryHive.Users => "HKEY_USERS", 
			RegistryHive.PerformanceData => "HKEY_PERFORMANCE_DATA", 
			RegistryHive.CurrentConfig => "HKEY_CURRENT_CONFIG", 
			_ => throw new ArgumentOutOfRangeException("registryHive", registryHive, null), 
		};
	}

	public static RegistryHive ResolveRegistryHive(string value)
	{
		return value switch
		{
			"HKEY_CURRENT_CONFIG" => RegistryHive.CurrentConfig, 
			"HKEY_PERFORMANCE_DATA" => RegistryHive.PerformanceData, 
			"HKEY_USERS" => RegistryHive.Users, 
			"HKEY_LOCAL_MACHINE" => RegistryHive.LocalMachine, 
			"HKEY_CURRENT_USER" => RegistryHive.CurrentUser, 
			"HKEY_CLASSES_ROOT" => RegistryHive.ClassesRoot, 
			_ => throw new ArgumentOutOfRangeException("value", value, null), 
		};
	}
}
