using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class CoreController11Handler
{
	public static CoreController40 ResolveCoreController40(CoreController11 coreController11)
	{
		CoreController40 coreController12 = new CoreController40();
		try
		{
			List<GeForceHelper.NameItem> items = GeForceHelper.ResolveNameItem(CpuModel.Cpu);
			List<GeForceHelper.NameItem> items2 = GeForceHelper.ResolveNameItem(CpuModel.Gpu);
			var (nameItem, value) = GeForceHelper.ResolveValueTuple2(coreController11.GetText(), items);
			var (nameItem2, amount) = GeForceHelper.ResolveValueTuple2(coreController11.GetText2(), items2);
			var (number, numberInt) = GeForceHelper.ResolveValueTuple3(value, amount, coreController11.GetText3());
			coreController12.SetNumber(number);
			coreController12.SetNumberInt32(numberInt);
			coreController12.SetTextString(nameItem2.Name);
			coreController12.SetText(nameItem.Name);
			coreController12.SetText2(coreController11.GetText3());
			return coreController12;
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			return null;
		}
	}
}
