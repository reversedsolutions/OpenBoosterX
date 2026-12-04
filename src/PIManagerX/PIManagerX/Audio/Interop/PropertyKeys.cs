using System;

namespace PIManagerX.Audio.Interop;

internal static class PropertyKeys
{
	private static readonly Guid DeviceFormat = new Guid("F19F064D-082C-4E27-BC73-6882A1BB8E4C");

	private static readonly Guid OemFormat = new Guid("E4870E26-3CC5-4CD2-BA46-CA0A9A70ED04");

	private static readonly Guid Endpoint = new Guid("1DA5D803-D492-4EDD-8C23-E0C0FFEE7F0E");

	private static readonly Guid Device = new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0");

	private static readonly Guid DeviceInstance = new Guid("78C34FC8-104A-4ACA-9EA4-524D52996E57");

	private static readonly Guid DeviceContainer = new Guid("8C7ED206-3F8A-4827-B3AB-AE9E1FAEFC6C");

	private static readonly Guid DeviceInterface = new Guid("026E516E-B814-414B-83CD-856D6FEF4822");

	internal static PropertyKey FriendlyName = new PropertyKey(Device, 14u);

	internal static PropertyKey DeviceDescription = new PropertyKey(Device, 2u);

	internal static PropertyKey InterfaceFriendlyName = new PropertyKey(DeviceInterface, 2u);

	internal static PropertyKey InstanceId = new PropertyKey(DeviceInstance, 256u);

	internal static PropertyKey ContainerId = new PropertyKey(DeviceContainer, 2u);

	internal static PropertyKey FormFactor = new PropertyKey(Endpoint, 0u);

	internal static PropertyKey PhysicalSpeakers = new PropertyKey(Endpoint, 3u);

	internal static PropertyKey EndpointGuid = new PropertyKey(Endpoint, 4u);

	internal static PropertyKey AudioEngineDeviceFormat = new PropertyKey(DeviceFormat, 0u);

	internal static PropertyKey AudioEngineOemFormat = new PropertyKey(OemFormat, 3u);

	internal static PropertyKey DisableSystemEffects = new PropertyKey(Endpoint, 5u);

	internal static PropertyKey FullRangeSpeakers = new PropertyKey(Endpoint, 6u);

	internal static PropertyKey SupportsEventDrivenMode = new PropertyKey(Endpoint, 7u);

	internal static PropertyKey JackSubType = new PropertyKey(Endpoint, 8u);

	internal static PropertyKey DefaultVolumeDecibels = new PropertyKey(Endpoint, 9u);
}
