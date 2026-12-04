using System;
using GFinder.RegistryUtils;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class RegistryHiveHelper
{
	public static Microsoft.Win32.RegistryHive ResolveRegistryHive(GFinder.RegistryUtils.RegistryHive registryHive)
	{
		return registryHive switch
		{
			GFinder.RegistryUtils.RegistryHive.ClassesRoot => Microsoft.Win32.RegistryHive.ClassesRoot, 
			GFinder.RegistryUtils.RegistryHive.CurrentUser => Microsoft.Win32.RegistryHive.CurrentUser, 
			GFinder.RegistryUtils.RegistryHive.LocalMachine => Microsoft.Win32.RegistryHive.LocalMachine, 
			GFinder.RegistryUtils.RegistryHive.Users => Microsoft.Win32.RegistryHive.Users, 
			GFinder.RegistryUtils.RegistryHive.PerformanceData => Microsoft.Win32.RegistryHive.PerformanceData, 
			GFinder.RegistryUtils.RegistryHive.CurrentConfig => Microsoft.Win32.RegistryHive.CurrentConfig, 
			_ => throw new ArgumentOutOfRangeException("registryHive", registryHive, null), 
		};
	}

	public static RegistryView ResolveRegistryView(Registry64Mode registry64Mode)
	{
		return registry64Mode switch
		{
			Registry64Mode.Default => RegistryView.Default, 
			Registry64Mode.Registry64 => RegistryView.Registry64, 
			Registry64Mode.Registry32 => RegistryView.Registry32, 
			_ => throw new ArgumentOutOfRangeException("view", registry64Mode, null), 
		};
	}

	public static RegistryResult ResolveRegistryResult(RegistryValueKind registryValueKind)
	{
		return registryValueKind switch
		{
			RegistryValueKind.None => (RegistryResult)7, 
			RegistryValueKind.Unknown => (RegistryResult)6, 
			RegistryValueKind.String => (RegistryResult)0, 
			RegistryValueKind.ExpandString => (RegistryResult)1, 
			RegistryValueKind.Binary => (RegistryResult)2, 
			RegistryValueKind.DWord => (RegistryResult)3, 
			RegistryValueKind.MultiString => (RegistryResult)4, 
			RegistryValueKind.QWord => (RegistryResult)5, 
			_ => throw new ArgumentOutOfRangeException("valueKind", registryValueKind, null), 
		};
	}
}
