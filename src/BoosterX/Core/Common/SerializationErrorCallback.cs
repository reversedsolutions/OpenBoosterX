using System.Runtime.Serialization;

namespace BoosterX.Core;

public delegate void SerializationErrorCallback(object value, StreamingContext streamingContext, ErrorModel errorModel);
