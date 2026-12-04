namespace BoosterX.Core;

public static class BiosServiceHelper2
{
	private static readonly object _syncRoot = new object();

	private static BiosService2 _biosService2;

	public static BiosService2 GetBiosService2()
	{
		lock (_syncRoot)
		{
			if (_biosService2 == null)
			{
				_biosService2 = new BiosService2(BiosServiceHelper.CreateBiosService());
			}
			return _biosService2;
		}
	}
}
