using System;
using System.Threading;
using BoosterX.Domain.Tweaks;

namespace BoosterX.Core;

internal sealed class TweakingModeControllerService
{
	private static readonly TweakingModeControllerService __value = new TweakingModeControllerService();

	private Action _callback;

	private TweakingMode _tweakingMode;

	private TweakingModeControllerService()
	{
		SetTweakingMode(GetTweakingMode2());
		RunAction();
	}

	internal static TweakingModeControllerService GetInstance()
	{
		return __value;
	}

	internal void Subscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Unsubscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal TweakingMode GetTweakingMode()
	{
		return _tweakingMode;
	}

	private void SetTweakingMode(TweakingMode tweakingMode)
	{
		_tweakingMode = tweakingMode;
	}

	internal bool Validate()
	{
		return GetTweakingMode() != TweakingMode.Safe;
	}

	internal void ApplyTweakingMode(TweakingMode tweakingMode)
	{
		if (GetTweakingMode() != tweakingMode)
		{
			SetTweakingMode(tweakingMode);
			RunAction();
			_callback?.Invoke();
		}
	}

	internal bool IsValidIsEditableDto(IsEditableDto isEditableDto)
	{
		return ContainsItem(isEditableDto, GetTweakingMode(), null);
	}

	internal static TweakingMode? ResolveTweakingMode(IsEditableDto isEditableDto)
	{
		if ((isEditableDto != null && (isEditableDto.Arguments?.Contains("EXPERT")).GetValueOrDefault()) || (isEditableDto != null && isEditableDto.ContainsItem()))
		{
			return TweakingMode.Expert;
		}
		if (isEditableDto != null && (isEditableDto.Arguments?.Contains("ADVANCED")).GetValueOrDefault())
		{
			return TweakingMode.Advanced;
		}
		return null;
	}

	internal static bool ContainsItem(IsEditableDto isEditableDto, TweakingMode tweakingMode, bool? flag2)
	{
		if (isEditableDto == null)
		{
			return false;
		}
		TweakingMode? tweakingMode2 = ResolveTweakingMode(isEditableDto);
		bool flag3 = tweakingMode2.GetValueOrDefault() == TweakingMode.Expert;
		bool flag4 = tweakingMode2.GetValueOrDefault() == TweakingMode.Advanced;
		bool num = isEditableDto.Arguments?.Contains("ONLYSAFE") ?? false;
		bool flag5 = isEditableDto.Arguments?.Contains("TWEAKERMODE") ?? false;
		if (num && tweakingMode != 0)
		{
			return false;
		}
		if (flag5 && !(flag2 ?? AppSettings.Stored.GetTweakerMode().GetValueOrDefault()))
		{
			return false;
		}
		return tweakingMode switch
		{
			TweakingMode.Safe => !flag3 && !flag4, 
			TweakingMode.Advanced => !flag3, 
			TweakingMode.Expert => true, 
			_ => false, 
		};
	}

	private void RunAction()
	{
		AppSettings.Stored.SetICanReadAndBeCareful(GetTweakingMode() != TweakingMode.Safe);
		AppSettings.Stored.SetFullTweakingMode(GetTweakingMode() == TweakingMode.Expert);
	}

	private static TweakingMode GetTweakingMode2()
	{
		try
		{
			return ResolveTweakingModeBoolean(AppSettings.Stored.GetFullTweakingMode(), AppSettings.Stored.GetICanReadAndBeCareful());
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweakingModeController] Failed to read stored mode; using Safe.", exception);
			return TweakingMode.Safe;
		}
	}

	internal static TweakingMode ResolveTweakingModeBoolean(bool? enabled, bool? flag)
	{
		if (!enabled.GetValueOrDefault())
		{
			if (!flag.GetValueOrDefault())
			{
				return TweakingMode.Safe;
			}
			return TweakingMode.Advanced;
		}
		return TweakingMode.Expert;
	}
}
