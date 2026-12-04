using System;

namespace BoosterX.Core;

internal static class TransitionModelManagerHelper
{
	internal static BeforeKind3 ResolveBeforeKind3(TransitionModelManager transitionModelManager, TransitionModelManager transitionModelManager2)
	{
		if (transitionModelManager != null && transitionModelManager2 != null && !string.IsNullOrWhiteSpace(transitionModelManager.GetText14()) && !string.IsNullOrWhiteSpace(transitionModelManager2.GetText14()))
		{
			if (!Matches(transitionModelManager.GetText14(), transitionModelManager2.GetText14()))
			{
				return (BeforeKind3)1;
			}
			bool flag = !string.IsNullOrWhiteSpace(transitionModelManager.GetText22());
			bool flag2 = !string.IsNullOrWhiteSpace(transitionModelManager2.GetText22());
			if (flag || flag2)
			{
				if (flag && flag2 && !Matches(transitionModelManager.GetText22(), transitionModelManager2.GetText22()))
				{
					return (BeforeKind3)5;
				}
				if (flag != flag2)
				{
					return (BeforeKind3)5;
				}
			}
			if (!Matches(transitionModelManager.GetText12(), transitionModelManager2.GetText12()))
			{
				return (BeforeKind3)2;
			}
			if (!Matches(transitionModelManager.GetText10(), transitionModelManager2.GetText10()))
			{
				return (BeforeKind3)3;
			}
			return (BeforeKind3)0;
		}
		return (BeforeKind3)1;
	}

	private static bool Matches(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
