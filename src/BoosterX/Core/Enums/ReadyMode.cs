using BoosterX.Internal.DiscordRPC;

namespace BoosterX.Core;

internal enum ReadyMode
{
	[EnumValue("READY")]
	Ready,
	[EnumValue("ERROR")]
	Error,
	[EnumValue("ACTIVITY_JOIN")]
	ActivityJoin,
	[EnumValue("ACTIVITY_SPECTATE")]
	ActivitySpectate,
	[EnumValue("ACTIVITY_JOIN_REQUEST")]
	ActivityJoinRequest
}
