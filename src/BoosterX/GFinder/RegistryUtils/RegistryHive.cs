using System.Runtime.Serialization;

namespace GFinder.RegistryUtils;

[DataContract(Name = "RegistryHive")]
internal enum RegistryHive
{
	[EnumMember(Value = "ClassesRoot")]
	ClassesRoot,
	[EnumMember(Value = "CurrentUser")]
	CurrentUser,
	[EnumMember(Value = "LocalMachine")]
	LocalMachine,
	[EnumMember(Value = "Users")]
	Users,
	[EnumMember(Value = "PerformanceData")]
	PerformanceData,
	[EnumMember(Value = "CurrentConfig")]
	CurrentConfig
}
