namespace BoosterX.Core;

public enum SuccessMode2
{
	Success = 0,
	PipeException = 1,
	ReadCorrupt = 2,
	NotImplemented = 10,
	UnknownError = 1000,
	InvalidPayload = 4000,
	InvalidCommand = 4002,
	InvalidEvent = 4004
}
