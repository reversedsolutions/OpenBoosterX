using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using BoosterX.UI;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService : ISystemManager
{
	private sealed class TypeItem
	{
		private uint _uInt32;

		private IntPtr _intPtr;

		private IntPtr _intPtr2;

		public uint Type { get; set; }

		public uint State { get; set; }

		public string Title { get; set; } = string.Empty;

		public uint GetUInt32()
		{
			return _uInt32;
		}

		public void SetUInt32(uint value)
		{
			_uInt32 = value;
		}

		public IntPtr GetIntPtr()
		{
			return _intPtr;
		}

		public void SetIntPtr(IntPtr handle)
		{
			_intPtr = handle;
		}

		public IntPtr GetIntPtr2()
		{
			return _intPtr2;
		}

		public void SetIntPtr2(IntPtr handle)
		{
			_intPtr2 = handle;
		}
	}

	internal sealed class DisposableScope : IDisposable
	{
		private readonly string _name;

		public string Path { get; }

		private DisposableScope(string value, string text)
		{
			Path = value;
			_name = text;
		}

		public static DisposableScope Create(DisplayNameModel5 displayNameModel5)
		{
			if (displayNameModel5.Kind == DesktopBackgroundMode.Drive)
			{
				return new DisposableScope(System.IO.Path.GetPathRoot(Environment.SystemDirectory), string.Empty);
			}
			if (displayNameModel5.Kind == DesktopBackgroundMode.Directory)
			{
				string text = EnsureDirectory();
				return new DisposableScope(text, text);
			}
			string text2 = FormatText(displayNameModel5);
			if (string.IsNullOrWhiteSpace(text2))
			{
				return new DisposableScope(string.Empty, string.Empty);
			}
			string value = FormatTextString(text2);
			if (!string.IsNullOrWhiteSpace(value))
			{
				return new DisposableScope(value, string.Empty);
			}
			string text3 = EnsureDirectory();
			string text4 = System.IO.Path.Combine(text3, "ContextMenuPreview" + text2);
			using (File.Create(text4))
			{
			}
			return new DisposableScope(text4, text3);
		}

		public void Dispose()
		{
			if (!string.IsNullOrWhiteSpace(_name) && Directory.Exists(_name))
			{
				try
				{
					Directory.Delete(_name, recursive: true);
				}
				catch (IOException ex)
				{
					AppLogger.Warn("ContextMenuEditor temporary Shell item cleanup failed: " + ex.Message);
				}
				catch (UnauthorizedAccessException ex2)
				{
					AppLogger.Warn("ContextMenuEditor temporary Shell item cleanup was denied: " + ex2.Message);
				}
			}
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}

		private static string FormatText(DisplayNameModel5 displayNameModel5)
		{
			string text2;
			if (displayNameModel5.Kind == DesktopBackgroundMode.Extension)
			{
				string text = displayNameModel5.GetText2();
				if (text != null)
				{
					text2 = text.Trim();
					if (text2 != null)
					{
						goto IL_0024;
					}
				}
				text2 = string.Empty;
				goto IL_0024;
			}
			if (displayNameModel5.Kind != DesktopBackgroundMode.AllFiles)
			{
				return string.Empty;
			}
			return ".tmp";
			IL_0024:
			string text3 = text2;
			if (!text3.StartsWith(".", StringComparison.Ordinal))
			{
				return "." + text3;
			}
			return text3;
		}

		private static string FormatTextString(string value)
		{
			try
			{
				return Process.GetCurrentProcess().Modules.Cast<ProcessModule>().Select((ProcessModule processModule7) => processModule7.FileName).FirstOrDefault((string value4) => string.Equals(System.IO.Path.GetExtension(value4), value, StringComparison.OrdinalIgnoreCase) && File.Exists(value4)) ?? string.Empty;
			}
			catch (InvalidOperationException)
			{
				return string.Empty;
			}
			catch (Win32Exception)
			{
				return string.Empty;
			}
		}

		private static string EnsureDirectory()
		{
			string text = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "BoosterX.ContextMenuPreview", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(text);
			return text;
		}
	}

	private static readonly Guid _id = new Guid("000214E6-0000-0000-C000-000000000046");

	private static readonly Guid _id2 = new Guid("000214E4-0000-0000-C000-000000000046");

	public ErrorModel4 ResolveErrorModel4(DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken)
	{
		if (displayNameModel5 == null)
		{
			throw new ArgumentNullException("target");
		}
		ErrorModel4 errorModel4 = new ErrorModel4();
		ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				CleanupResources(displayNameModel5, errorModel4, cancellationToken);
			}
			catch (OperationCanceledException)
			{
				errorModel4.Error = "Native context menu loading was canceled.";
			}
			catch (COMException ex2)
			{
				errorModel4.Error = $"Windows Shell returned 0x{ex2.ErrorCode:X8}: {ex2.Message}";
			}
			catch (UnauthorizedAccessException ex3)
			{
				errorModel4.Error = "Windows Shell access failed: " + ex3.Message;
			}
			catch (IOException ex4)
			{
				errorModel4.Error = "Representative file creation failed: " + ex4.Message;
			}
			finally
			{
				manualResetEventSlim.Set();
			}
		});
		thread.IsBackground = true;
		thread.Name = "BoosterX ContextMenuReader";
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		while (!manualResetEventSlim.Wait(50))
		{
			cancellationToken.ThrowIfCancellationRequested();
		}
		return errorModel4;
	}

	ErrorModel4 ISystemManager.ResolveErrorModel4(DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken)
	{

		return this.ResolveErrorModel4(displayNameModel5, cancellationToken);
	}

	private static void CleanupResources(DisplayNameModel5 displayNameModel5, ErrorModel4 errorModel4, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		using DisposableScope disposableScope = DisposableScope.Create(displayNameModel5);
		if (!string.IsNullOrWhiteSpace(disposableScope.Path))
		{
			errorModel4.SetText(disposableScope.Path);
			IntPtr itemIdList;
			uint attributesOut;
			int num = PManagerX.SHParseDisplayName(disposableScope.Path, IntPtr.Zero, out itemIdList, 0u, out attributesOut);
			if (num != 0 || itemIdList == IntPtr.Zero)
			{
				Marshal.ThrowExceptionForHR(num);
			}
			PManagerX.IShellFolder parent = null;
			PManagerX.IContextMenu contextMenu = null;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr result = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			try
			{
				Guid interfaceId = _id;
				IntPtr childItemIdList;
				int num2 = PManagerX.SHBindToParent(itemIdList, ref interfaceId, out parent, out childItemIdList);
				if (num2 != 0 || parent == null || childItemIdList == IntPtr.Zero)
				{
					Marshal.ThrowExceptionForHR(num2);
				}
				intPtr = Marshal.AllocCoTaskMem(IntPtr.Size);
				Marshal.WriteIntPtr(intPtr, childItemIdList);
				Guid interfaceId2 = _id2;
				int uIObjectOf = parent.GetUIObjectOf(IntPtr.Zero, 1u, intPtr, ref interfaceId2, IntPtr.Zero, out result);
				if (uIObjectOf != 0 || result == IntPtr.Zero)
				{
					Marshal.ThrowExceptionForHR(uIObjectOf);
				}
				contextMenu = (PManagerX.IContextMenu)Marshal.GetObjectForIUnknown(result);
				intPtr2 = PManagerX.CreatePopupMenu();
				if (intPtr2 == IntPtr.Zero)
				{
					throw new InvalidOperationException("CreatePopupMenu returned a null handle.");
				}
				int num3 = contextMenu.QueryContextMenu(intPtr2, 0u, 1u, 32767u, 4u);
				if (num3 < 0)
				{
					Marshal.ThrowExceptionForHR(num3);
				}
				AddEntry(contextMenu, intPtr2, errorModel4.GetList(), cancellationToken);
				return;
			}
			finally
			{
				if (intPtr2 != IntPtr.Zero)
				{
					PManagerX.DestroyMenu(intPtr2);
				}
				if (contextMenu != null && Marshal.IsComObject(contextMenu))
				{
					Marshal.FinalReleaseComObject(contextMenu);
				}
				if (result != IntPtr.Zero)
				{
					Marshal.Release(result);
				}
				if (parent != null && Marshal.IsComObject(parent))
				{
					Marshal.FinalReleaseComObject(parent);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
				Marshal.FreeCoTaskMem(itemIdList);
			}
		}
		errorModel4.Error = "No representative Shell item is available for this target.";
	}

	private static void AddEntry(PManagerX.IContextMenu contextMenu, IntPtr handle, ICollection<TitleModel10> items, CancellationToken cancellationToken)
	{
		int menuItemCount = PManagerX.GetMenuItemCount(handle);
		for (int i = 0; i < menuItemCount; i++)
		{
			cancellationToken.ThrowIfCancellationRequested();
			TypeItem menuItemInfo = GetMenuItemInfo(handle, i);
			TitleModel10 titleModel = new TitleModel10();
			titleModel.IsSeparator = (menuItemInfo.Type & 0x800) != 0;
			titleModel.IsEnabled = (menuItemInfo.State & 3) == 0;
			titleModel.Title = SettingsModel2.BuildText(menuItemInfo.Title);
			titleModel.SetText(FormatText(contextMenu, menuItemInfo.GetUInt32()));
			titleModel.SetTextString(SystemManagerHelper5.FormatTextIntPtr(menuItemInfo.GetIntPtr2()));
			TitleModel10 titleModel2 = titleModel;
			if (menuItemInfo.GetIntPtr() != IntPtr.Zero)
			{
				ApplyContextMenu(contextMenu, menuItemInfo.GetIntPtr(), i);
				AddEntry(contextMenu, menuItemInfo.GetIntPtr(), titleModel2.Children, cancellationToken);
			}
			if (titleModel2.IsSeparator || !string.IsNullOrWhiteSpace(titleModel2.Title) || titleModel2.Children.Count > 0)
			{
				items.Add(titleModel2);
			}
		}
	}

	private static TypeItem GetMenuItemInfo(IntPtr handle, int count)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(4096);
		try
		{
			PManagerX.MenuItemInfo menuItemInfo = default(PManagerX.MenuItemInfo);
			menuItemInfo.Size = (uint)Marshal.SizeOf(typeof(PManagerX.MenuItemInfo));
			menuItemInfo.Mask = 455u;
			menuItemInfo.TypeData = intPtr;
			menuItemInfo.CharacterCount = 2048u;
			PManagerX.MenuItemInfo itemInfo = menuItemInfo;
			if (!PManagerX.GetMenuItemInfo(handle, (uint)count, byPosition: true, ref itemInfo))
			{
				throw new COMException("GetMenuItemInfo failed.", Marshal.GetHRForLastWin32Error());
			}
			TypeItem typeItem = new TypeItem();
			typeItem.Type = itemInfo.Type;
			typeItem.State = itemInfo.State;
			typeItem.SetUInt32(itemInfo.CommandId);
			typeItem.SetIntPtr(itemInfo.Submenu);
			typeItem.SetIntPtr2(itemInfo.ItemBitmap);
			typeItem.Title = Marshal.PtrToStringUni(intPtr) ?? string.Empty;
			return typeItem;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	private static string FormatText(PManagerX.IContextMenu contextMenu, uint count)
	{
		if (count >= 1 && count <= 32767)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			if (contextMenu.GetCommandString(new UIntPtr(count - 1), 4u, IntPtr.Zero, stringBuilder, (uint)stringBuilder.Capacity) != 0)
			{
				return string.Empty;
			}
			return stringBuilder.ToString().Trim();
		}
		return string.Empty;
	}

	private static void ApplyContextMenu(PManagerX.IContextMenu contextMenu, IntPtr handle, int count2)
	{
		IntPtr lParam = new IntPtr(count2 & 0xFFFF);
		if (contextMenu is PManagerX.IContextMenu3 contextMenu2)
		{
			contextMenu2.HandleMenuMsg2(279u, handle, lParam, out var _);
		}
		else if (contextMenu is PManagerX.IContextMenu2 contextMenu3)
		{
			contextMenu3.HandleMenuMsg(279u, handle, lParam);
		}
	}
}
