namespace BoosterX.Core;

public enum HandshakeMode : uint
{
	Handshake,
	Frame,
	Close,
	Ping,
	Pong
}
