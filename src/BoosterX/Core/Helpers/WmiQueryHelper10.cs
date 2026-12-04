using System;
using System.Diagnostics.CodeAnalysis;
using System.Management;

namespace BoosterX.Core;

[ExcludeFromCodeCoverage]
internal static class WmiQueryHelper10
{
	public static string QueryWmi(string value, string text)
	{
		try
		{
			using ManagementObjectCollection managementObjectCollection = new ManagementObjectSearcher(new SelectQuery("SELECT " + text + " FROM " + value)).Get();
			if (managementObjectCollection.Count <= 0)
			{
				throw new Exception("Property from query is not found.");
			}
			ManagementBaseObject[] array = new ManagementBaseObject[managementObjectCollection.Count];
			managementObjectCollection.CopyTo(array, 0);
			PropertyData propertyData = array[0].Properties[text];
			if (propertyData.Type != CimType.String)
			{
				throw new Exception(string.Format("Property from query is not of type {0} but {1}", "String", propertyData.Type));
			}
			return (string)propertyData.Value;
		}
		catch (Exception exception)
		{
			throw new BoosterXException11("Exception while getting property " + text + " from class " + value, exception);
		}
	}
}
