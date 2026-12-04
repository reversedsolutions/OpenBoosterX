using System;

namespace BoosterX.Core;

internal static class EngineMissingModeHelper
{
	internal static EngineMissingMode ResolveEngineMissingMode(int value, ErrorSchemaVersionDto errorSchemaVersionDto)
	{
		return value switch
		{
			10 => EngineMissingMode.UnsupportedGpu, 
			11 => (errorSchemaVersionDto == null || !(errorSchemaVersionDto.Error?.Category?.IndexOf("windows", StringComparison.OrdinalIgnoreCase) >= 0)) ? EngineMissingMode.InvalidEnvironment : EngineMissingMode.UnsupportedWindows, 
			12 => EngineMissingMode.ProtocolMismatch, 
			13 => EngineMissingMode.CorruptResult, 
			14 => EngineMissingMode.InternalEngineError, 
			3 => EngineMissingMode.Canceled, 
			1 => EngineMissingMode.ControlledEngineFailure, 
			_ => EngineMissingMode.UnknownEngineFailure, 
		};
	}
}
