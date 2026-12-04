using System;
using System.Globalization;
using System.IO;
using System.Management;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Xml;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal static class WmiQueryHelper4
{
	private static readonly object _syncRoot = new object();

	internal static string FormatText(string value, string text)
	{
		string text2 = ((value == null || !value.StartsWith("./User/Vendor/MSFT/Policy/Config/", StringComparison.Ordinal)) ? "./Device/Vendor/MSFT/Policy/Config/" : "./User/Vendor/MSFT/Policy/Config/");
		if (value == null || !value.StartsWith(text2, StringComparison.Ordinal) || !Validate(value.Substring(text2.Length)) || !Validate(text))
		{
			throw new ArgumentException("Expected a User/Device Policy/Config area and a policy name.");
		}
		return value + "/" + text;
	}

	private static bool Validate(string value)
	{
		if (!string.IsNullOrEmpty(value) && value.Length <= 256)
		{
			int num = 0;
			while (true)
			{
				if (num < value.Length)
				{
					bool flag;
					switch (value[num])
					{
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
					case 'A':
					case 'B':
					case 'C':
					case 'D':
					case 'E':
					case 'F':
					case 'G':
					case 'H':
					case 'I':
					case 'J':
					case 'K':
					case 'L':
					case 'M':
					case 'N':
					case 'O':
					case 'P':
					case 'Q':
					case 'R':
					case 'S':
					case 'T':
					case 'U':
					case 'V':
					case 'W':
					case 'X':
					case 'Y':
					case 'Z':
					case '_':
					case 'a':
					case 'b':
					case 'c':
					case 'd':
					case 'e':
					case 'f':
					case 'g':
					case 'h':
					case 'i':
					case 'j':
					case 'k':
					case 'l':
					case 'm':
					case 'n':
					case 'o':
					case 'p':
					case 'q':
					case 'r':
					case 's':
					case 't':
					case 'u':
					case 'v':
					case 'w':
					case 'x':
					case 'y':
					case 'z':
						flag = true;
						break;
					default:
						flag = false;
						break;
					}
					if (!flag)
					{
						break;
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	internal static CoreController17 ReadRegistryValue(string value, string text)
	{
		try
		{
			FormatText(value, text);
			string text2 = value.Substring(value.LastIndexOf('/') + 1);
			string text3 = (value.StartsWith("./User/", StringComparison.Ordinal) ? GetText() : "device");
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\PolicyManager\\default\\" + text2 + "\\" + text);
			if (registryKey2 != null)
			{
				using (RegistryKey registryKey3 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\" + text3 + "\\" + text2))
				{
					return ResolveCoreController17(registryKey3?.GetValue(text), registryKey2.GetValue("value"));
				}
			}
			CoreController17 coreController = new CoreController17();
			coreController.SetBoosterXOptionKind18((BoosterXOptionKind18)2);
			coreController.SetText("Policy metadata is absent.");
			return coreController;
		}
		catch (Exception ex)
		{
			CoreController17 coreController2 = new CoreController17();
			coreController2.SetBoosterXOptionKind18((BoosterXOptionKind18)3);
			coreController2.SetText(ex.Message);
			return coreController2;
		}
	}

	internal static CoreController17 ResolveCoreController17(object value, object target)
	{
		if ((value ?? target) is int value2)
		{
			CoreController17 coreController = new CoreController17();
			coreController.SetBoosterXOptionKind18((value == null) ? ((BoosterXOptionKind18)1) : ((BoosterXOptionKind18)0));
			coreController.SetInt32(value2);
			return coreController;
		}
		CoreController17 coreController2 = new CoreController17();
		coreController2.SetBoosterXOptionKind18((BoosterXOptionKind18)3);
		coreController2.SetText("Policy is not an integer or has no known default.");
		return coreController2;
	}

	private static string GetText()
	{
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		if (windowsIdentity.User == null || windowsIdentity.IsSystem || windowsIdentity.User.IsWellKnown(WellKnownSidType.LocalServiceSid) || windowsIdentity.User.IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			throw new InvalidOperationException("User policy requires the target user's identity.");
		}
		return windowsIdentity.User.Value;
	}

	internal static void RunAction(string value, string text, int count2)
	{
		RunAction2(value, text, count2);
	}

	internal static void RunActionString(string value, string text)
	{
		RunAction2(value, text, null);
	}

	private static void RunAction2(string value, string text, int? count2)
	{
		string text3 = FormatText(value, text);
		CoreController17 coreController = ReadRegistryValue(value, text);
		if (!coreController.Validate())
		{
			throw new InvalidOperationException("Cannot access MDM policy " + text3 + ": " + coreController.GetText());
		}
		if (!Environment.Is64BitProcess)
		{
			throw new PlatformNotSupportedException("Local MDM policies require a 64-bit process.");
		}
		string text2 = (value.StartsWith("./User/", StringComparison.Ordinal) ? GetText() : null);
		Exception exception = null;
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				lock (_syncRoot)
				{
					if (text2 != null && GetText() != text2)
					{
						throw new InvalidOperationException("MDM worker identity differs from the target user.");
					}
					RunActionInt32(() => PManagerX.RegisterDeviceWithLocalManagement(out var _), delegate
					{
						RunAction3(text3, count2, FormatText2);
					}, ReadRegistryValueAction, AppLogger.Info);
				}
			}
			catch (Exception ex)
			{
				exception = ex;
			}
		});
		thread.SetApartmentState(ApartmentState.MTA);
		thread.Start();
		thread.Join();
		if (exception != null)
		{
			ExceptionDispatchInfo.Capture(exception).Throw();
		}
	}

	internal static void RunActionInt32(Func<int> selector, Action callback, Action<Action> callback2, Action<string> callback3)
	{
		int num = selector();
		if (num != -2147024846)
		{
			Marshal.ThrowExceptionForHR(num);
			callback();
			return;
		}
		callback3("MDM: RegisterDeviceWithLocalManagement returned 0x80070032; retrying with temporary Embedded Mode.");
		callback2(delegate
		{
			Marshal.ThrowExceptionForHR(selector());
			callback();
		});
		callback3("MDM: Embedded Mode fallback succeeded; original Flags restored.");
	}

	private static void ReadRegistryValueAction(Action callback)
	{
		byte[] buffer = null;
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT UUID FROM Win32_ComputerSystemProduct");
		try
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				using (item)
				{
					if (Guid.TryParse(Convert.ToString(item["UUID"], CultureInfo.InvariantCulture), out var result) && !(result == Guid.Empty))
					{
						using SHA256 sHA = SHA256.Create();
						buffer = sHA.ComputeHash(result.ToByteArray());
					}
				}
			}
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
		if (buffer == null)
		{
			throw new InvalidOperationException("Embedded Mode fallback requires a valid SMBIOS UUID.");
		}
		using RegistryKey registryKey2 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
		RegistryKey registryKey = registryKey2.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\EmbeddedMode\\Parameters", writable: true);
		try
		{
			if (registryKey == null)
			{
				throw new InvalidOperationException("Embedded Mode parameters are unavailable.");
			}
			bool isEnabled = Array.Exists(registryKey.GetValueNames(), (string value6) => string.Equals(value6, "Flags", StringComparison.OrdinalIgnoreCase));
			object state = registryKey.GetValue("Flags", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
			RegistryValueKind registryValueKind = (isEnabled ? registryKey.GetValueKind("Flags") : RegistryValueKind.None);
			ApplyAction(delegate
			{
				registryKey.SetValue("Flags", buffer, RegistryValueKind.Binary);
			}, callback, delegate
			{
				if (isEnabled)
				{
					registryKey.SetValue("Flags", state, registryValueKind);
				}
				else
				{
					registryKey.DeleteValue("Flags", throwOnMissingValue: false);
				}
			});
		}
		finally
		{
			if (registryKey != null)
			{
				((IDisposable)registryKey).Dispose();
			}
		}
	}

	internal static void ApplyAction(Action callback, Action callback2, Action callback3)
	{
		Exception ex = null;
		try
		{
			callback();
			callback2();
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		finally
		{
			try
			{
				callback3();
			}
			catch (Exception ex3)
			{
				ex = ((ex == null) ? ex3 : new AggregateException("MDM fallback and Flags restoration failed.", ex, ex3));
			}
		}
		if (ex != null)
		{
			ExceptionDispatchInfo.Capture(ex).Throw();
		}
	}

	internal static void RunAction3(string value, int? count, Func<string, string> selector)
	{
		string text = (count.HasValue ? "Replace" : "Delete");
		ResolveInt32(selector(FormatTextString(value, text, count, "1")), value, text, "1", !count.HasValue);
		if (ResolveInt32(selector(FormatTextString(value, "Get", null, "2")), value, "Get", "2", !count.HasValue) != count)
		{
			throw new InvalidDataException("MDM policy readback does not match the requested assignment.");
		}
		if (count.HasValue)
		{
			string text2 = value.Replace("/Policy/Config/", "/Policy/Result/");
			if (ResolveInt32(selector(FormatTextString(text2, "Get", null, "3")), text2, "Get", "3", flag4: false) != count)
			{
				throw new InvalidOperationException("MDM policy was assigned, but the effective policy differs.");
			}
		}
	}

	internal static string FormatTextString(string value, string text, int? count2, string text3)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			}))
			{
				xmlWriter.WriteStartElement("SyncBody");
				xmlWriter.WriteStartElement(text);
				xmlWriter.WriteElementString("CmdID", text3);
				xmlWriter.WriteStartElement("Item");
				xmlWriter.WriteStartElement("Target");
				xmlWriter.WriteElementString("LocURI", value);
				xmlWriter.WriteEndElement();
				if (count2.HasValue)
				{
					xmlWriter.WriteStartElement("Meta");
					xmlWriter.WriteElementString("Format", "syncml:metinf", "int");
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("Data", count2.Value.ToString(CultureInfo.InvariantCulture));
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
			return stringWriter.ToString();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}

	internal static int? ResolveInt32(string value, string text, string text2, string text3, bool flag4)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new InvalidDataException("Empty local MDM response.");
		}
		XmlDocument xmlDocument = new XmlDocument
		{
			XmlResolver = null
		};
		using (XmlReader reader = XmlReader.Create(new StringReader(value), new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			XmlResolver = null
		}))
		{
			xmlDocument.Load(reader);
		}
		bool flag5 = false;
		bool flag6 = false;
		foreach (XmlNode item in xmlDocument.SelectNodes("//*[local-name()='Status']"))
		{
			if (!(FormatTextXmlNode(item, "Cmd") != text2) && !(FormatTextXmlNode(item, "CmdRef") != text3))
			{
				if (flag5)
				{
					throw new InvalidDataException("Duplicate MDM command status.");
				}
				flag5 = true;
				if (!int.TryParse(FormatTextXmlNode(item, "Data"), out var result))
				{
					throw new InvalidDataException("Invalid MDM status code.");
				}
				if (!(flag6 = flag4 && result == 404) && result != 200 && result != 201 && result != 204)
				{
					throw new InvalidOperationException($"MDM {text2} failed for {text}: status {result}.");
				}
			}
		}
		if (!flag5)
		{
			throw new InvalidDataException("MDM response has no matching command status.");
		}
		if (text2 != "Get" || flag6)
		{
			return null;
		}
		int? num = null;
		foreach (XmlNode item2 in xmlDocument.SelectNodes("//*[local-name()='Results']"))
		{
			if (FormatTextXmlNode(item2, "CmdRef") != text3)
			{
				continue;
			}
			foreach (XmlNode item3 in item2.SelectNodes("*[local-name()='Item']"))
			{
				if (!(item3.SelectSingleNode("*[local-name()='Source']/*[local-name()='LocURI']")?.InnerText != text))
				{
					if (num.HasValue || !int.TryParse(FormatTextXmlNode(item3, "Data"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
					{
						throw new InvalidDataException("Invalid or duplicate integer policy result.");
					}
					num = result2;
				}
			}
		}
		return num ?? throw new InvalidDataException("MDM response has no matching integer policy result.");
	}

	private static string FormatTextXmlNode(XmlNode xmlNode, string text)
	{
		return xmlNode.SelectSingleNode("*[local-name()='" + text + "']")?.InnerText;
	}

	private static string FormatText2(string value)
	{
		IntPtr result = IntPtr.Zero;
		try
		{
			Marshal.ThrowExceptionForHR(PManagerX.ApplyLocalManagementSyncML(value, out result));
			return (result == IntPtr.Zero) ? null : Marshal.PtrToStringUni(result);
		}
		finally
		{
			if (result != IntPtr.Zero)
			{
				PPowerManager.LocalFree(result);
			}
		}
	}
}
