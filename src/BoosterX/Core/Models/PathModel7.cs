using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PathModel7 : EventArgs
{
	private readonly PathModel9 _path;

	public string Path => _path.Path;

	public string Message => _path.Message;

	internal PathModel7(PathModel9 pathModel9)
	{
		ValidationUtils.ArgumentNotNull(pathModel9, "ex");
		_path = pathModel9;
	}

	public PathModel9 GetPathModel9()
	{
		return _path;
	}
}
