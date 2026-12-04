using System;
using System.Collections.Generic;
using System.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.StresserX;

internal sealed class NameModel
{
	private readonly StresserXService2 _stresserXService2;

	private readonly Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> _selector;

	private readonly NameKind _nameKind;

	internal string Name
	{
		get
		{
			if (GetNameKind() != 0)
			{
				return "LegacyInProcess";
			}
			return "StresserX";
		}
	}

	private NameModel(NameKind nameKind, StresserXService2 stresserXService2, Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> selector)
	{
		_nameKind = nameKind;
		_stresserXService2 = stresserXService2;
		_selector = selector;
	}

	internal NameKind GetNameKind()
	{
		return _nameKind;
	}

	internal Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> GetFunc()
	{
		return _selector;
	}

	internal bool Validate()
	{
		return GetNameKind() == (NameKind)0;
	}

	internal DevelopmentUnsignedService GetDevelopmentUnsignedService()
	{
		return _stresserXService2?.GetDevelopmentUnsignedService();
	}

	internal string GetText()
	{
		if (!Validate())
		{
			return null;
		}
		DevelopmentUnsignedService developmentUnsignedService = GetDevelopmentUnsignedService();
		if (developmentUnsignedService == null)
		{
			return "AmdWorkloadBackendUnavailable";
		}
		if (!developmentUnsignedService.Validate())
		{
			return "AmdWorkloadBackendUnavailable:" + developmentUnsignedService.GetAvailableMode2();
		}
		return null;
	}

	internal string GetText2()
	{
		if (!Validate())
		{
			return null;
		}
		DevelopmentUnsignedService developmentUnsignedService = GetDevelopmentUnsignedService();
		if (developmentUnsignedService != null && developmentUnsignedService.Validate())
		{
			return null;
		}
		return developmentUnsignedService?.GetReason();
	}

	internal static NameModel Create(StresserXService2 stresserXService2)
	{
		StresserXService2 stresserXService3 = stresserXService2 ?? new StresserXService2();
		return new NameModel((NameKind)0, stresserXService3, (IReadOnlyList<GroupModel> items2, TimeSpanManager timeSpanManage2P1, CancellationToken cancellationTo2P2) => stresserXService3.ResolveCancellationTokenSourceManager(items2, timeSpanManage2P1, cancellationTo2P2));
	}

	internal static NameModel GetInstance()
	{
		return new NameModel((NameKind)1, null, null);
	}
}
