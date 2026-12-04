namespace BoosterX.Core;

internal sealed class CoreItem18
{
	private readonly object _syncRoot;

	private readonly BoosterX.Core.MethodInvoker<object, object> _methodInvoker;

	public CoreItem18(object value, BoosterX.Core.MethodInvoker<object, object> methodInvoker)
	{
		_syncRoot = value;
		_methodInvoker = methodInvoker;
	}

	public object Compute(object[] args)
	{
		return _methodInvoker(_syncRoot, args);
	}
}
