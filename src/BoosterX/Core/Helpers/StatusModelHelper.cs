using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class StatusModelHelper
{
	internal static StatusModel ResolveStatusModel(bool enabled, SuccessMode successMode, ulong? count2, ulong? count3, uint count4, ulong count5, Func<(uint, ulong)> selector, Func<ulong?> selector2, Func<bool> selector3, Func<bool> selector4, Func<SuccessMode> selector5)
	{
		if (!enabled)
		{
			return new StatusModel
			{
				Status = NotFirstControlledRefreshMode.NotFirstControlledRefresh
			};
		}
		if (successMode != SuccessMode.RejectedPrerequisite)
		{
			return new StatusModel
			{
				Status = NotFirstControlledRefreshMode.NotRejectedPrerequisite
			};
		}
		if (count2.HasValue && count3.HasValue && count2.Value == count3.Value)
		{
			if (selector3 == null || !selector3())
			{
				return new StatusModel
				{
					Status = NotFirstControlledRefreshMode.OwnershipLost
				};
			}
			if (selector4 != null && selector4())
			{
				return new StatusModel
				{
					Status = NotFirstControlledRefreshMode.Cancelled
				};
			}
			(uint, ulong) tuple;
			try
			{
				tuple = selector();
			}
			catch (Exception exception)
			{
				StatusModel statusModel = new StatusModel();
				statusModel.Status = NotFirstControlledRefreshMode.PrerequisiteChanged;
				statusModel.SetException2(exception);
				return statusModel;
			}
			if (tuple.Item1 == count4 && tuple.Item2 == count5 && tuple.Item2 != 0L)
			{
				ulong? uInt;
				try
				{
					uInt = selector2();
				}
				catch (Exception exception2)
				{
					StatusModel statusModel2 = new StatusModel();
					statusModel2.Status = NotFirstControlledRefreshMode.CanonicalReadFailed;
					statusModel2.SetNumber(tuple.Item1);
					statusModel2.SetNumberUInt64(tuple.Item2);
					statusModel2.SetException3(exception2);
					return statusModel2;
				}
				if (uInt.HasValue && uInt.Value == count2.Value)
				{
					if (selector3 == null || !selector3())
					{
						StatusModel statusModel3 = new StatusModel();
						statusModel3.Status = NotFirstControlledRefreshMode.OwnershipLost;
						statusModel3.SetNumber(tuple.Item1);
						statusModel3.SetNumberUInt64(tuple.Item2);
						statusModel3.SetUInt64(uInt);
						return statusModel3;
					}
					if (selector4 != null && selector4())
					{
						StatusModel statusModel4 = new StatusModel();
						statusModel4.Status = NotFirstControlledRefreshMode.Cancelled;
						statusModel4.SetNumber(tuple.Item1);
						statusModel4.SetNumberUInt64(tuple.Item2);
						statusModel4.SetUInt64(uInt);
						return statusModel4;
					}
					try
					{
						SuccessMode successMode2 = selector5();
						StatusModel statusModel5 = new StatusModel();
						statusModel5.Status = NotFirstControlledRefreshMode.RetryAttempted;
						statusModel5.SetSuccessMode(successMode2);
						statusModel5.SetNumber(tuple.Item1);
						statusModel5.SetNumberUInt64(tuple.Item2);
						statusModel5.SetUInt64(uInt);
						return statusModel5;
					}
					catch (Exception exception3)
					{
						StatusModel statusModel6 = new StatusModel();
						statusModel6.Status = NotFirstControlledRefreshMode.RetryAttempted;
						statusModel6.SetSuccessMode(SuccessMode.Failed);
						statusModel6.SetException(exception3);
						statusModel6.SetNumber(tuple.Item1);
						statusModel6.SetNumberUInt64(tuple.Item2);
						statusModel6.SetUInt64(uInt);
						return statusModel6;
					}
				}
				StatusModel statusModel7 = new StatusModel();
				statusModel7.Status = NotFirstControlledRefreshMode.ExternalChangeDetected;
				statusModel7.SetNumber(tuple.Item1);
				statusModel7.SetNumberUInt64(tuple.Item2);
				statusModel7.SetUInt64(uInt);
				return statusModel7;
			}
			StatusModel statusModel8 = new StatusModel();
			statusModel8.Status = NotFirstControlledRefreshMode.PrerequisiteChanged;
			statusModel8.SetNumber(tuple.Item1);
			statusModel8.SetNumberUInt64(tuple.Item2);
			return statusModel8;
		}
		return new StatusModel
		{
			Status = NotFirstControlledRefreshMode.SnapshotChangedOrUnreadable
		};
	}
}
