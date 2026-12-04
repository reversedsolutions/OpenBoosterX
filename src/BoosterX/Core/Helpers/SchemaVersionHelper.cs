using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;
using BoosterX.RemoteRepairContract;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class SchemaVersionHelper
{
	internal static bool Validate(string value)
	{
		if (!(value == "fixes/general"))
		{
			return value == "gamereadyx/registry";
		}
		return true;
	}

	internal static bool MatchPattern(string value, out RepairRule[] repairRuleArray, out string text2)
	{
		repairRuleArray = Array.Empty<RepairRule>();
		text2 = string.Empty;
		try
		{
			BoosterXOptionKindManager boosterXOptionKindManager = new BoosterXOptionKindManager();
			boosterXOptionKindManager.ApplyBoosterXOptionKind6((BoosterXOptionKind6)2);
			JArray jArray = JArray.Create12(value, boosterXOptionKindManager);
			RunAction(jArray.Count <= 200, "At most 200 rules are allowed per catalog.");
			HashSet<Guid> hashSet = new HashSet<Guid>();
			foreach (ParentModel item in jArray)
			{
				JObject jObject = ResolveJObject(item, "SchemaVersion Id Revision Name Description Enabled MinWindowsBuild MaxWindowsBuild MinAppVersion Architectures RequiresRestart Check Actions");
				ParentModel parentModel4 = jObject["SchemaVersion"];
				RunAction(parentModel4 != null && parentModel4.Type == BoosterX.UI.ObjectMode.Integer && (int)jObject["SchemaVersion"] == 1, "Unsupported rule SchemaVersion.");
				RunAction(Guid.TryParse(FormatText(jObject, "Id", flag2: false), out var result) && result != Guid.Empty && hashSet.Add(result), "Rule Id must be a unique non-empty GUID.");
				ParentModel parentModel5 = jObject["Revision"];
				RunAction(parentModel5 != null && parentModel5.Type == BoosterX.UI.ObjectMode.Integer && (long)jObject["Revision"] > 0L, "Rule Revision must be positive.");
				string[] array = new string[2] { "Name", "Description" };
				foreach (string text3 in array)
				{
					RunAction(Regex.IsMatch(FormatText(jObject, text3, flag2: false), "^RemoteRepair\\.[A-Za-z0-9_.-]{1,120}$"), "Localization keys must start with RemoteRepair.");
				}
				ParentModel parentModel6 = jObject["Enabled"];
				int enabled;
				if (parentModel6 != null && parentModel6.Type == BoosterX.UI.ObjectMode.Boolean)
				{
					ParentModel parentModel7 = jObject["RequiresRestart"];
					enabled = ((parentModel7 != null && parentModel7.Type == BoosterX.UI.ObjectMode.Boolean) ? 1 : 0);
				}
				else
				{
					enabled = 0;
				}
				RunAction((byte)enabled != 0, "Enabled and RequiresRestart must be booleans.");
				int num = CalculateValue(jObject, "MinWindowsBuild");
				int num2 = CalculateValue(jObject, "MaxWindowsBuild");
				RunAction(num >= 0 && num2 >= 0 && (num2 == 0 || num2 >= num), "Invalid Windows build range.");
				RunAction(Version.TryParse(FormatText(jObject, "MinAppVersion", flag2: false), out var _), "MinAppVersion is required.");
				RunAction(jObject["Architectures"] is JArray jArray2 && jArray2.Count > 0 && jArray2.Count <= 3 && jArray2.All((ParentModel parentModel3) => parentModel3.Type == BoosterX.UI.ObjectMode.String && new string[3] { "x86", "x64", "arm64" }.Contains((string)parentModel3)), "Invalid Architectures.");
				int count = 0;
				CleanupResources(jObject["Check"], 0, ref count);
				RunAction(jObject["Actions"] is JArray jArray3 && jArray3.Count > 0 && jArray3.Count <= 32, "Actions must contain 1 to 32 entries.");
				foreach (ParentModel item2 in (JArray)jObject["Actions"])
				{
					ApplyParentModel(item2);
				}
			}
			repairRuleArray = jArray.Compute3<RepairRule[]>();
			return true;
		}
		catch (Exception ex) when (ex is BoosterXException3 || ex is ArgumentException || ex is OverflowException || ex is FormatException)
		{
			text2 = ex.Message;
			return false;
		}
	}

	internal static HashSet<string> ResolveString(string value)
	{
		if (!MatchPattern(value, out var repairRuleArray, out var text))
		{
			throw new ArgumentException(text);
		}
		return new HashSet<string>(repairRuleArray.SelectMany((RepairRule repairRule4) => new string[2] { repairRule4.Name, repairRule4.Description }), StringComparer.OrdinalIgnoreCase);
	}

	private static void CleanupResources(ParentModel parentModel, int count, ref int count2)
	{
		RunAction(count <= 5 && ++count2 <= 64, "Check exceeds nesting or condition limit.");
		JObject jObject = ResolveJObject(parentModel, "All Any Kind Path Name View Operator Value");
		if (jObject["All"] == null && jObject["Any"] == null)
		{
			string text = FormatText(jObject, "Kind", flag2: false);
			string text2 = FormatText(jObject, "Operator", flag2: false);
			RunAction(new string[6] { "registry-value", "registry-key", "service-status", "service-start-mode", "file", "file-version" }.Contains(text), "Unsupported check Kind.");
			RunAction(new string[6] { "exists", "missing", "equals", "not-equals", "less-than", "greater-than" }.Contains(text2), "Unsupported check Operator.");
			if (text.StartsWith("registry-", StringComparison.Ordinal))
			{
				ApplyJObject(jObject, text == "registry-value");
			}
			else if (text.StartsWith("service-", StringComparison.Ordinal))
			{
				MatchPatternString(FormatText(jObject, "Path", flag2: false));
			}
			else
			{
				MatchPattern2(FormatText(jObject, "Path", flag2: false));
			}
			if (text == "registry-key" || text == "file")
			{
				RunAction(text2 == "exists" || text2 == "missing", "Existence checks only support exists/missing.");
			}
			if (text2 != "exists" && text2 != "missing")
			{
				string input = FormatText(jObject, "Value", flag2: true);
				Version result;
				if (text2 == "less-than" || text2 == "greater-than")
				{
					RunAction(text == "file-version" && Version.TryParse(input, out result), "Ordering requires a file version.");
				}
				if (text == "file-version")
				{
					RunAction(Version.TryParse(input, out result), "Invalid file version.");
				}
			}
			return;
		}
		RunAction(jObject.Count == 1, "A condition group must contain only All or Any.");
		JArray jArray = (jObject["All"] ?? jObject["Any"]) as JArray;
		RunAction(jArray != null && jArray.Count > 0 && jArray.Count <= 32, "Empty or oversized condition group.");
		foreach (ParentModel item in jArray)
		{
			CleanupResources(item, count + 1, ref count2);
		}
	}

	private static void ApplyParentModel(ParentModel parentModel)
	{
		JObject jObject = ResolveJObject(parentModel, "Kind Path Name View ValueType Value");
		string text = FormatText(jObject, "Kind", flag2: false);
		RunAction(new string[6] { "registry-set", "registry-delete-value", "service-start", "service-stop", "service-restart", "service-start-mode" }.Contains(text), "Unsupported action Kind.");
		if (text.StartsWith("registry-", StringComparison.Ordinal))
		{
			ApplyJObject(jObject, flag: true);
			if (text == "registry-set")
			{
				string text2 = FormatText(jObject, "ValueType", flag2: false);
				string s = FormatText(jObject, "Value", flag2: true);
				RunAction(new string[4] { "DWord", "QWord", "String", "ExpandString" }.Contains(text2), "Unsupported registry ValueType.");
				if (text2 == "DWord")
				{
					RunAction(uint.TryParse(s, out var _), "DWord requires an unsigned decimal integer.");
				}
				if (text2 == "QWord")
				{
					RunAction(ulong.TryParse(s, out var _), "QWord requires an unsigned decimal integer.");
				}
			}
		}
		else
		{
			MatchPatternString(FormatText(jObject, "Path", flag2: false));
			if (text == "service-start-mode")
			{
				RunAction(new string[3] { "Automatic", "Manual", "Disabled" }.Contains(FormatText(jObject, "Value", flag2: false)), "Unsupported service start mode.");
			}
		}
	}

	private static JObject ResolveJObject(ParentModel parentModel, string text)
	{
		JObject jObject = parentModel as JObject;
		RunAction(jObject != null, "Expected a JSON object.");
		string[] entries = text.Split(' ');
		RunAction(jObject.GetNameModel4().All((NameModel4 nameModel46) => entries.Contains(nameModel46.Name)), "Unknown property in repair rule.");
		return jObject;
	}

	private static string FormatText(JObject jObject, string text, bool flag2)
	{
		ParentModel parentModel = jObject[text];
		RunAction(parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.String, text + " must be a string.");
		string text2 = (string)jObject[text];
		RunAction(text2.Length <= 4096 && text2.IndexOf('\0') < 0 && (flag2 || !string.IsNullOrWhiteSpace(text2)), text + " is invalid.");
		return text2;
	}

	private static int CalculateValue(JObject jObject, string text)
	{
		ParentModel parentModel = jObject[text];
		RunAction(parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.Integer, text + " must be an integer.");
		return (int)jObject[text];
	}

	private static void ApplyJObject(JObject jObject, bool flag)
	{
		string text = FormatText(jObject, "Path", flag2: false);
		RunAction((text.StartsWith("HKLM\\", StringComparison.Ordinal) || text.StartsWith("HKCU\\", StringComparison.Ordinal)) && text.Length > 5, "Use HKLM or HKCU and a registry subkey.");
		RunAction(new string[2] { "Registry32", "Registry64" }.Contains(FormatText(jObject, "View", flag2: false)), "An explicit registry View is required.");
		if (flag)
		{
			FormatText(jObject, "Name", flag2: true);
		}
	}

	private static void MatchPatternString(string value)
	{
		RunAction(Regex.IsMatch(value, "^[A-Za-z0-9_.-]{1,256}$"), "Invalid service name.");
	}

	private static void MatchPattern2(string value)
	{
		RunAction(!value.StartsWith("\\\\", StringComparison.Ordinal) && !value.Contains("..") && (Regex.IsMatch(value, "^[A-Za-z]:\\\\") || Regex.IsMatch(value, "^%(SystemRoot|ProgramFiles|ProgramFiles\\(x86\\)|ProgramData|LocalAppData)%\\\\")), "Use a local absolute file path or a supported environment variable.");
	}

	private static void RunAction(bool enabled, string text)
	{
		if (!enabled)
		{
			throw new ArgumentException(text);
		}
	}
}
