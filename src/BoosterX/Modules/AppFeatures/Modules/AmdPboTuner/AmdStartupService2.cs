using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using BoosterX.Core;
using Microsoft.Win32.TaskScheduler;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdStartupService2 : IAmdStartup
{
	private readonly Func<TaskService> _factory;

	private readonly ExceptionHandler _exceptionHandler;

	internal AmdStartupService2(Func<TaskService> selector = null, ExceptionHandler exceptionHandler = null)
	{
		_factory = selector ?? ((Func<TaskService>)(() => new TaskService()));
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
	}

	public RegisteredModeManager ResolveRegisteredModeManager(ExecutablePathModel3 executablePathModel3)
	{
		if (!Matches(executablePathModel3))
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, executablePathModel3?.GetText(), "AmdPboProductStartupPlanInvalid");
		}
		try
		{
			using TaskService taskService = _factory();
			Task task = Compute(taskService, executablePathModel3.GetText());
			if (task == null)
			{
				return CreateRegisteredModeManager(RegisteredMode.NotRegistered, executablePathModel3.GetText(), null);
			}
			return MatchesTask(task, executablePathModel3) ? CreateRegisteredModeManager(RegisteredMode.Registered, executablePathModel3.GetText(), null) : CreateRegisteredModeManager(RegisteredMode.NotRegistered, executablePathModel3.GetText(), "AmdPboProductStartupRegistrarMismatch");
		}
		catch (UnauthorizedAccessException)
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, executablePathModel3.GetText(), "AmdPboProductStartupRegistrationDenied");
		}
		catch (COMException ex2) when (ex2.HResult == -2147024891)
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, executablePathModel3.GetText(), "AmdPboProductStartupRegistrationDenied");
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] task query failed", exception);
			return CreateRegisteredModeManager(RegisteredMode.Failed, executablePathModel3.GetText(), "AmdPboProductStartupRegistrationFailed");
		}
	}

	RegisteredModeManager IAmdStartup.ResolveRegisteredModeManager(ExecutablePathModel3 executablePathModel3)
	{

		return this.ResolveRegisteredModeManager(executablePathModel3);
	}

	public RegisteredModeManager ResolveRegisteredModeManager2(ExecutablePathModel3 executablePathModel3)
	{
		if (!Matches(executablePathModel3))
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, executablePathModel3?.GetText(), "AmdPboProductStartupPlanInvalid");
		}
		try
		{
			using TaskService taskService = _factory();
			Task task = Compute(taskService, executablePathModel3.GetText());
			if (task != null && MatchesTask(task, executablePathModel3))
			{
				return CreateRegisteredModeManager(RegisteredMode.AlreadyRegistered, executablePathModel3.GetText(), null);
			}
			TaskDefinition taskDefinition = taskService.NewTask();
			taskDefinition.RegistrationInfo.Description = "BoosterX AMD PBO tuner runtime apply at logon (opt-in, runtime-only).";
			taskDefinition.RegistrationInfo.Author = "BoosterX";
			SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
			if ((object)user != null)
			{
				string value = user.Value;
				if (value != null)
				{
					string userId = value;
					taskDefinition.Principal.UserId = userId;
					taskDefinition.Principal.LogonType = TaskLogonType.InteractiveToken;
					taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
					taskDefinition.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
					taskDefinition.Settings.AllowDemandStart = false;
					taskDefinition.Settings.DisallowStartIfOnBatteries = false;
					taskDefinition.Settings.StopIfGoingOnBatteries = false;
					taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.Zero;
					taskDefinition.Settings.StartWhenAvailable = false;
					taskDefinition.Triggers.Add(new LogonTrigger
					{
						UserId = userId
					});
					taskDefinition.Actions.Add(new ExecAction(CryptoHelper.GetText(), CryptoHelper._name, Path.GetDirectoryName(CryptoHelper.GetText())));
					taskService.RootFolder.RegisterTaskDefinition(executablePathModel3.GetText(), taskDefinition, TaskCreation.CreateOrUpdate, userId, null, TaskLogonType.InteractiveToken);
					_exceptionHandler.RunAction("[AmdStartup] task registered; task=" + executablePathModel3.GetText() + "; exe=" + executablePathModel3.ExecutablePath + "; hardware_writes=0");
					return CreateRegisteredModeManager(RegisteredMode.Registered, executablePathModel3.GetText(), null);
				}
			}
			throw new UnauthorizedAccessException("Current user SID is unavailable.");
		}
		catch (UnauthorizedAccessException)
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, executablePathModel3.GetText(), "AmdPboProductStartupRegistrationDenied");
		}
		catch (COMException ex2) when (ex2.HResult == -2147024891)
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, executablePathModel3.GetText(), "AmdPboProductStartupRegistrationDenied");
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] task registration failed", exception);
			return CreateRegisteredModeManager(RegisteredMode.Failed, executablePathModel3.GetText(), "AmdPboProductStartupRegistrationFailed");
		}
	}

	RegisteredModeManager IAmdStartup.ResolveRegisteredModeManager2(ExecutablePathModel3 executablePathModel3)
	{

		return this.ResolveRegisteredModeManager2(executablePathModel3);
	}

	public RegisteredModeManager ResolveRegisteredModeManager3(string value)
	{
		if (!CryptoHelper.MatchesString(value))
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, value, "AmdPboProductStartupPlanInvalid");
		}
		try
		{
			using TaskService taskService = _factory();
			if (Compute(taskService, value) == null)
			{
				return CreateRegisteredModeManager(RegisteredMode.NotRegistered, value, null);
			}
			taskService.RootFolder.DeleteTask(value, exceptionOnNotExists: false);
			_exceptionHandler.RunAction("[AmdStartup] task removed; task=" + value + "; hardware_writes=0");
			return CreateRegisteredModeManager(RegisteredMode.Removed, value, null);
		}
		catch (FileNotFoundException)
		{
			return CreateRegisteredModeManager(RegisteredMode.NotRegistered, value, null);
		}
		catch (COMException ex2) when (ex2.HResult == -2147024894)
		{
			return CreateRegisteredModeManager(RegisteredMode.NotRegistered, value, null);
		}
		catch (UnauthorizedAccessException)
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, value, "AmdPboProductStartupRegistrationDenied");
		}
		catch (COMException ex4) when (ex4.HResult == -2147024891)
		{
			return CreateRegisteredModeManager(RegisteredMode.Denied, value, "AmdPboProductStartupRegistrationDenied");
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] task removal failed", exception);
			return CreateRegisteredModeManager(RegisteredMode.Failed, value, "AmdPboProductStartupRemovalFailed");
		}
	}

	RegisteredModeManager IAmdStartup.ResolveRegisteredModeManager3(string value)
	{

		return this.ResolveRegisteredModeManager3(value);
	}

	private static bool Matches(ExecutablePathModel3 executablePathModel3)
	{
		if (executablePathModel3 != null && CryptoHelper.MatchesString(executablePathModel3.GetText()) && string.Equals(executablePathModel3.GetText2(), "-AmdStartupApply", StringComparison.Ordinal))
		{
			return CryptoHelper.Matches(executablePathModel3);
		}
		return false;
	}

	private static Task Compute(TaskService taskService, string text)
	{
		try
		{
			return taskService.GetTask(text);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (COMException ex2) when (ex2.HResult == -2147024894)
		{
			return null;
		}
	}

	private static bool MatchesTask(Task task, ExecutablePathModel3 executablePathModel3)
	{
		TaskDefinition definition = task.Definition;
		if (definition == null)
		{
			return false;
		}
		if (!task.Enabled)
		{
			return false;
		}
		if (definition.Principal.RunLevel != TaskRunLevel.Highest)
		{
			return false;
		}
		string text = WindowsIdentity.GetCurrent().User?.Value;
		if (!string.IsNullOrEmpty(text) && definition.Principal.LogonType == TaskLogonType.InteractiveToken && Validate(definition.Principal.UserId, text))
		{
			if (definition.Triggers.Count == 1 && definition.Triggers[0] is LogonTrigger logonTrigger && Validate(logonTrigger.UserId, text))
			{
				if (definition.Actions.Count == 1 && definition.Actions[0] is ExecAction execAction)
				{
					if (string.Equals(execAction.Path ?? string.Empty, CryptoHelper.GetText(), StringComparison.OrdinalIgnoreCase) && string.Equals(execAction.Arguments ?? string.Empty, CryptoHelper._name, StringComparison.Ordinal))
					{
						return string.Equals(execAction.WorkingDirectory ?? string.Empty, Path.GetDirectoryName(CryptoHelper.GetText()), StringComparison.OrdinalIgnoreCase);
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool Validate(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		try
		{
			return value.StartsWith("S-1-", StringComparison.Ordinal) ? (value == text) : (((SecurityIdentifier)new NTAccount(value).Translate(typeof(SecurityIdentifier))).Value == text);
		}
		catch (IdentityNotMappedException)
		{
			return false;
		}
	}

	private static RegisteredModeManager CreateRegisteredModeManager(RegisteredMode registeredMode, string text, string text2)
	{
		RegisteredModeManager registeredModeManager = new RegisteredModeManager();
		registeredModeManager.SetRegisteredMode(registeredMode);
		registeredModeManager.SetTextString(text);
		registeredModeManager.SetText(text2);
		return registeredModeManager;
	}
}
