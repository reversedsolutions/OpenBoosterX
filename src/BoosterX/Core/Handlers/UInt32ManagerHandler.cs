using System;

namespace BoosterX.Core;

internal sealed class UInt32ManagerHandler
{
	private readonly Func<CoreController30Manager> _factory;

	internal UInt32ManagerHandler(Func<CoreController30Manager> selector = null)
	{
		_factory = selector ?? ((Func<CoreController30Manager>)(() => new AmdAodReadOnlyService().GetCoreController30Manager()));
	}

	internal UInt32Manager GetUInt32Manager()
	{
		try
		{
			return UInt32Manager.Create(_factory(), null);
		}
		catch (Exception ex)
		{
			return UInt32Manager.Create(null, ex.GetType().Name);
		}
	}
}
