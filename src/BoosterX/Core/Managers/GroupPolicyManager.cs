using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using PIManagerX;

namespace BoosterX.Core;

internal abstract class GroupPolicyManager
{
	private static readonly Guid _id = new Guid(892833452, 26687, 4562, 168, 154, 0, 192, 79, 187, 207, 162);

	private static readonly Guid _id2;

	protected internal PManagerX.IGroupPolicyObject _groupPolicyObject;

	internal GroupPolicyManager()
	{
		_groupPolicyObject = CreateGroupPolicyObject();
	}

	static GroupPolicyManager()
	{
		Guid id = new Guid(Compute<GuidAttribute>(Assembly.GetExecutingAssembly()).Value);
		_id2 = id;
	}

	private static T Compute<T>(ICustomAttributeProvider customAttributeProvider) where T : Attribute
	{
		try
		{
			object[] customAttributes = customAttributeProvider.GetCustomAttributes(typeof(T), inherit: true);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			return (T)customAttributes[0];
		}
		catch
		{
		}
		return null;
	}

	public void RunAction()
	{
		PManagerX.IGroupPolicyObject groupPolicyObject = _groupPolicyObject;
		Guid id = _id;
		Guid id2 = _id2;
		if (groupPolicyObject.Save(machine: true, add: true, id, id2) != 0)
		{
			throw new Exception("Error saving machine settings");
		}
		PManagerX.IGroupPolicyObject groupPolicyObject2 = _groupPolicyObject;
		Guid id3 = _id;
		Guid id4 = _id2;
		if (groupPolicyObject2.Save(machine: false, add: true, id3, id4) != 0)
		{
			throw new Exception("Error saving user settings");
		}
	}

	public void RunAction2()
	{
		if (_groupPolicyObject.Delete() != 0)
		{
			throw new Exception("Error deleting the GPO");
		}
		_groupPolicyObject = null;
	}

	internal RegistryKey ResolveRegistryKey(GroupPolicySection groupPolicySection)
	{
		if (_groupPolicyObject.GetRegistryKey((uint)groupPolicySection, out var key) != 0)
		{
			throw new Exception($"Unable to get section '{Enum.GetName(typeof(GroupPolicySection), groupPolicySection)}'");
		}
		return RegistryKey.FromHandle(new SafeRegistryHandle(key, ownsHandle: true), RegistryView.Default);
	}

	internal abstract string FormatText(GroupPolicySection groupPolicySection);

	protected static PManagerX.IGroupPolicyObject CreateGroupPolicyObject()
	{
		return (PManagerX.IGroupPolicyObject)new PManagerX.GPClass();
	}
}
