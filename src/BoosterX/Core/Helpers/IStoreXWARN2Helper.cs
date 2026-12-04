using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

public static class IStoreXWARN2Helper
{
	private static readonly IAppXPackageProvider _appXPackageProvider = new ConcurrentDictionaryEntry2();

	private static readonly IStoreXWARN2 _storeXWARN2 = new StoreXWARNService6();

	private static readonly IStoreXWARN _storeXWARN = new StoreXWARNService3(GetIAppXPackageProvider());

	private static readonly IStoreXWARN3 _storeXWARN3 = new StoreXWARNService4();

	private static readonly IStoreXWARN4 _storeXWARN4 = new BoosterX.Modules.AppFeatures.Modules.StoreX.StoreXWARNService();

	private static readonly IBoosterXService10 _boosterXService10 = new ProgressHandler();

	private static readonly IStoreX _storeX = new StoreXService(GetIStoreXWARN3(), GetIStoreXWARN4(), GetIBoosterXService10());

	public static IAppXPackageProvider GetIAppXPackageProvider()
	{
		return _appXPackageProvider;
	}

	public static IStoreXWARN2 GetIStoreXWARN2()
	{
		return _storeXWARN2;
	}

	public static IStoreXWARN GetIStoreXWARN()
	{
		return _storeXWARN;
	}

	public static IStoreXWARN3 GetIStoreXWARN3()
	{
		return _storeXWARN3;
	}

	public static IStoreXWARN4 GetIStoreXWARN4()
	{
		return _storeXWARN4;
	}

	public static IBoosterXService10 GetIBoosterXService10()
	{
		return _boosterXService10;
	}

	public static IStoreX GetIStoreX()
	{
		return _storeX;
	}
}
