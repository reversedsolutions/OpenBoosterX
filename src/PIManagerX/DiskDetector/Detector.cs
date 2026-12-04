using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using DiskDetector.Exceptions;
using DiskDetector.Models;
using DiskDetector.Tools;
using Microsoft.Win32.SafeHandles;

namespace DiskDetector;

public static class Detector
{
	private struct DiskExtent
	{
		public readonly uint DiskNumber;

		public readonly long StartingOffset;

		public readonly long ExtentLength;
	}

	private struct VolumeDiskExtents
	{
		public readonly uint NumberOfDiskExtents;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public readonly DiskExtent[] Extents;
	}

	private struct StoragePropertyQuery
	{
		public uint PropertyId;

		public uint QueryType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public readonly byte[] AdditionalParameters;
	}

	private struct DeviceSeekPenaltyDescriptor
	{
		public readonly uint Version;

		public readonly uint Size;

		[MarshalAs(UnmanagedType.U1)]
		public readonly bool IncursSeekPenalty;
	}

	private struct AtaPassThroughEx
	{
		public ushort Length;

		public ushort AtaFlags;

		public readonly byte PathId;

		public readonly byte TargetId;

		public readonly byte Lun;

		public readonly byte ReservedAsUchar;

		public uint DataTransferLength;

		public uint TimeOutValue;

		public readonly uint ReservedAsUlong;

		public IntPtr DataBufferOffset;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] PreviousTaskFile;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] CurrentTaskFile;
	}

	private struct AtaIdentifyDeviceQuery
	{
		public AtaPassThroughEx header;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public ushort[] data;
	}

	private const uint AtaFlagsDataIn = 2u;

	private const uint GenericRead = 2147483648u;

	private const uint GenericWrite = 1073741824u;

	private const uint FileShareRead = 1u;

	private const uint FileShareWrite = 2u;

	private const uint OpenExisting = 3u;

	private const uint FileAttributeNormal = 128u;

	private const uint FileDeviceMassStorage = 45u;

	private const uint IoctlStorageBase = 45u;

	private const uint FileDeviceController = 4u;

	private const uint IoctlScsiBase = 4u;

	private const uint MethodBuffered = 0u;

	private const uint FileAnyAccess = 0u;

	private const uint FileReadAccess = 1u;

	private const uint FileWriteAccess = 2u;

	private const uint IoctlVolumeBase = 86u;

	private const uint StorageDeviceSeekPenaltyProperty = 7u;

	private const uint PropertyStandardQuery = 0u;

	public static bool IsAdministrator()
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (current == null)
		{
			return false;
		}
		return new WindowsPrincipal(current).IsInRole(WindowsBuiltInRole.Administrator);
	}

	public static DriveInfoExtended DetectFixedDrive(string driveName, QueryType queryType = QueryType.SeekPenalty, bool useFallbackQuery = true)
	{
		DriveInfoExtended result = new DriveInfoExtended();
		DriveInfo driveInfo = new DriveInfo(driveName);
		if (driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady)
		{
			DriveInfoExtended driveInfoExtended = new DriveInfoExtended
			{
				DriveFormat = driveInfo.DriveFormat,
				VolumeLabel = driveInfo.VolumeLabel,
				Name = driveInfo.Name,
				UncPath = Pathing.GetUNCPath(driveInfo.Name),
				DriveType = driveInfo.DriveType,
				AvailableFreeSpace = driveInfo.AvailableFreeSpace,
				TotalSize = driveInfo.TotalSize,
				TotalFreeSpace = driveInfo.TotalFreeSpace,
				RootDirectory = driveInfo.RootDirectory,
				DriveLetter = driveInfo.Name.Substring(0, 1).ToCharArray()[0]
			};
			int diskId = GetDiskId(driveInfoExtended.DriveLetter);
			if (diskId != -1)
			{
				driveInfoExtended.Id = diskId;
				if (queryType == QueryType.SeekPenalty)
				{
					driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
				}
				else if (IsAdministrator())
				{
					driveInfoExtended.HardwareType = DetectHardwareTypeByRotationRate(diskId);
				}
				else
				{
					if (!useFallbackQuery)
					{
						throw new SecurityException("DetectHardwareTypeBySeekPenalty needs administrative access.");
					}
					driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
				}
				if (driveInfoExtended.HardwareType != 0)
				{
					result = driveInfoExtended;
				}
			}
		}
		return result;
	}

	public static List<DriveInfoExtended> DetectFixedDrives(QueryType queryType = QueryType.SeekPenalty, bool useFallbackQuery = true)
	{
		List<DriveInfoExtended> list = new List<DriveInfoExtended>();
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			if (driveInfo.DriveType != DriveType.Fixed || !driveInfo.IsReady)
			{
				continue;
			}
			DriveInfoExtended driveInfoExtended = new DriveInfoExtended
			{
				DriveFormat = driveInfo.DriveFormat,
				VolumeLabel = driveInfo.VolumeLabel,
				Name = driveInfo.Name,
				UncPath = Pathing.GetUNCPath(driveInfo.Name),
				DriveType = driveInfo.DriveType,
				AvailableFreeSpace = driveInfo.AvailableFreeSpace,
				TotalSize = driveInfo.TotalSize,
				TotalFreeSpace = driveInfo.TotalFreeSpace,
				RootDirectory = driveInfo.RootDirectory,
				DriveLetter = driveInfo.Name.Substring(0, 1).ToCharArray()[0]
			};
			int diskId = GetDiskId(driveInfoExtended.DriveLetter);
			if (diskId == -1)
			{
				continue;
			}
			driveInfoExtended.Id = diskId;
			if (queryType == QueryType.SeekPenalty)
			{
				driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
			}
			else if (IsAdministrator())
			{
				driveInfoExtended.HardwareType = DetectHardwareTypeByRotationRate(diskId);
			}
			else
			{
				if (!useFallbackQuery)
				{
					throw new SecurityException("DetectHardwareTypeBySeekPenalty needs administrative access.");
				}
				driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
			}
			if (driveInfoExtended.HardwareType != 0)
			{
				list.Add(driveInfoExtended);
			}
		}
		return list;
	}

	public static DriveInfoExtended DetectDrive(string driveName, QueryType queryType = QueryType.SeekPenalty, bool useFallbackQuery = true)
	{
		DriveInfoExtended result = new DriveInfoExtended();
		DriveInfo driveInfo = new DriveInfo(driveName);
		if (driveInfo.DriveType == DriveType.Fixed)
		{
			if (driveInfo.IsReady)
			{
				DriveInfoExtended driveInfoExtended = new DriveInfoExtended
				{
					DriveFormat = driveInfo.DriveFormat,
					VolumeLabel = driveInfo.VolumeLabel,
					Name = driveInfo.Name,
					UncPath = Pathing.GetUNCPath(driveInfo.Name),
					DriveType = driveInfo.DriveType,
					AvailableFreeSpace = driveInfo.AvailableFreeSpace,
					TotalSize = driveInfo.TotalSize,
					TotalFreeSpace = driveInfo.TotalFreeSpace,
					RootDirectory = driveInfo.RootDirectory,
					DriveLetter = driveInfo.Name.Substring(0, 1).ToCharArray()[0]
				};
				int diskId = GetDiskId(driveInfoExtended.DriveLetter);
				if (diskId != -1)
				{
					driveInfoExtended.Id = diskId;
					if (queryType == QueryType.SeekPenalty)
					{
						driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
					}
					else if (IsAdministrator())
					{
						driveInfoExtended.HardwareType = DetectHardwareTypeByRotationRate(diskId);
					}
					else
					{
						if (!useFallbackQuery)
						{
							throw new SecurityException("DetectHardwareTypeBySeekPenalty needs administrative access.");
						}
						driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
					}
					result = driveInfoExtended;
				}
			}
		}
		else if (driveInfo.IsReady)
		{
			result = new DriveInfoExtended
			{
				DriveFormat = driveInfo.DriveFormat,
				VolumeLabel = driveInfo.VolumeLabel,
				Name = driveInfo.Name,
				UncPath = Pathing.GetUNCPath(driveInfo.Name),
				DriveType = driveInfo.DriveType,
				AvailableFreeSpace = driveInfo.AvailableFreeSpace,
				TotalSize = driveInfo.TotalSize,
				TotalFreeSpace = driveInfo.TotalFreeSpace,
				RootDirectory = driveInfo.RootDirectory,
				DriveLetter = driveInfo.Name.Substring(0, 1).ToCharArray()[0],
				HardwareType = HardwareType.Unknown,
				Id = -1
			};
		}
		return result;
	}

	public static List<DriveInfoExtended> DetectDrives(QueryType queryType = QueryType.SeekPenalty, bool useFallbackQuery = true)
	{
		List<DriveInfoExtended> list = new List<DriveInfoExtended>();
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			if (driveInfo.DriveType == DriveType.Fixed)
			{
				if (!driveInfo.IsReady)
				{
					continue;
				}
				DriveInfoExtended driveInfoExtended = new DriveInfoExtended
				{
					DriveFormat = driveInfo.DriveFormat,
					VolumeLabel = driveInfo.VolumeLabel,
					Name = driveInfo.Name,
					UncPath = Pathing.GetUNCPath(driveInfo.Name),
					DriveType = driveInfo.DriveType,
					AvailableFreeSpace = driveInfo.AvailableFreeSpace,
					TotalSize = driveInfo.TotalSize,
					TotalFreeSpace = driveInfo.TotalFreeSpace,
					RootDirectory = driveInfo.RootDirectory,
					DriveLetter = driveInfo.Name.Substring(0, 1).ToCharArray()[0]
				};
				int diskId = GetDiskId(driveInfoExtended.DriveLetter);
				if (diskId == -1)
				{
					continue;
				}
				driveInfoExtended.Id = diskId;
				if (queryType == QueryType.SeekPenalty)
				{
					driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
				}
				else if (IsAdministrator())
				{
					driveInfoExtended.HardwareType = DetectHardwareTypeByRotationRate(diskId);
				}
				else
				{
					if (!useFallbackQuery)
					{
						throw new SecurityException("DetectHardwareTypeBySeekPenalty needs administrative access.");
					}
					driveInfoExtended.HardwareType = DetectHardwareTypeBySeekPenalty(diskId);
				}
				list.Add(driveInfoExtended);
			}
			else if (driveInfo.IsReady)
			{
				DriveInfoExtended item = new DriveInfoExtended
				{
					DriveFormat = driveInfo.DriveFormat,
					VolumeLabel = driveInfo.VolumeLabel,
					Name = driveInfo.Name,
					UncPath = Pathing.GetUNCPath(driveInfo.Name),
					DriveType = driveInfo.DriveType,
					AvailableFreeSpace = driveInfo.AvailableFreeSpace,
					TotalSize = driveInfo.TotalSize,
					TotalFreeSpace = driveInfo.TotalFreeSpace,
					RootDirectory = driveInfo.RootDirectory,
					DriveLetter = driveInfo.Name.Substring(0, 1).ToCharArray()[0],
					HardwareType = HardwareType.Unknown,
					Id = -1
				};
				list.Add(item);
			}
		}
		return list;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeviceIoControl(SafeFileHandle hDevice, uint dwIoControlCode, IntPtr lpInBuffer, uint nInBufferSize, ref VolumeDiskExtents lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

	private static int GetDiskId(char driveLetter)
	{
		if (new DriveInfo(driveLetter.ToString()).DriveType != DriveType.Fixed)
		{
			throw new DetectionFailedException($"This drive is not fixed drive: {driveLetter}");
		}
		SafeFileHandle safeFileHandle = CreateFileW("\\\\.\\" + driveLetter + ":", 0u, 3u, IntPtr.Zero, 3u, 128u, IntPtr.Zero);
		if (safeFileHandle == null || safeFileHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			throw new DetectionFailedException($"Could not detect Disk Id of {driveLetter}", new Win32Exception(lastWin32Error));
		}
		uint dwIoControlCode = CTL_CODE(86u, 0u, 0u, 0u);
		VolumeDiskExtents lpOutBuffer = default(VolumeDiskExtents);
		uint lpBytesReturned;
		bool num = DeviceIoControl(safeFileHandle, dwIoControlCode, IntPtr.Zero, 0u, ref lpOutBuffer, (uint)Marshal.SizeOf(lpOutBuffer), out lpBytesReturned, IntPtr.Zero);
		safeFileHandle.Close();
		if (!num)
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			if (lastWin32Error2 != 234 || lpOutBuffer.Extents.Length < 1)
			{
				throw new DetectionFailedException($"Could not detect Disk Id of {driveLetter}", new Win32Exception(lastWin32Error2));
			}
		}
		return (int)lpOutBuffer.Extents[0].DiskNumber;
	}

	public static HardwareType DetectHardwareTypeBySeekPenalty(char driveLetter)
	{
		try
		{
			return DetectHardwareTypeBySeekPenalty(GetDiskId(driveLetter));
		}
		catch (DetectionFailedException)
		{
			return HardwareType.Unknown;
		}
	}

	public static HardwareType DetectHardwareTypeBySeekPenalty(int driveId)
	{
		string physicalDriveName = "\\\\.\\PhysicalDrive" + driveId;
		try
		{
			return HasDriveSeekPenalty(physicalDriveName) ? HardwareType.Hdd : HardwareType.Ssd;
		}
		catch (DetectionFailedException)
		{
			return HardwareType.Unknown;
		}
	}

	public static HardwareType DetectHardwareTypeByRotationRate(char driveLetter)
	{
		try
		{
			return DetectHardwareTypeByRotationRate(GetDiskId(driveLetter));
		}
		catch (DetectionFailedException)
		{
			return HardwareType.Unknown;
		}
	}

	public static HardwareType DetectHardwareTypeByRotationRate(int driveId)
	{
		string physicalDriveName = "\\\\.\\PhysicalDrive" + driveId;
		try
		{
			return HasDriveNominalMediaRotationRate(physicalDriveName) ? HardwareType.Hdd : HardwareType.Ssd;
		}
		catch (DetectionFailedException)
		{
			return HardwareType.Unknown;
		}
	}

	[DllImport("mpr.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int WNetGetConnection([MarshalAs(UnmanagedType.LPTStr)] string localName, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder remoteName, ref int length);

	private static object strToUnc(string path)
	{
		int length = 200;
		StringBuilder remoteName = new StringBuilder(length);
		WNetGetConnection("Z:", remoteName, ref length);
		int length2 = 255;
		StringBuilder stringBuilder = new StringBuilder(length2);
		WNetGetConnection("Z:", stringBuilder, ref length2);
		return stringBuilder.ToString();
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern SafeFileHandle CreateFileW([MarshalAs(UnmanagedType.LPWStr)] string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

	private static uint CTL_CODE(uint DeviceType, uint Function, uint Method, uint Access)
	{
		return (DeviceType << 16) | (Access << 14) | (Function << 2) | Method;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeviceIoControl(SafeFileHandle hDevice, uint dwIoControlCode, ref StoragePropertyQuery lpInBuffer, uint nInBufferSize, ref DeviceSeekPenaltyDescriptor lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeviceIoControl(SafeFileHandle hDevice, uint dwIoControlCode, ref AtaIdentifyDeviceQuery lpInBuffer, uint nInBufferSize, ref AtaIdentifyDeviceQuery lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

	private static bool HasDriveSeekPenalty(string physicalDriveName)
	{
		SafeFileHandle safeFileHandle = CreateFileW(physicalDriveName, 0u, 3u, IntPtr.Zero, 3u, 128u, IntPtr.Zero);
		if (safeFileHandle == null || safeFileHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			throw new DetectionFailedException($"Could not detect SeekPenalty of {physicalDriveName}", new Win32Exception(lastWin32Error));
		}
		uint dwIoControlCode = CTL_CODE(45u, 1280u, 0u, 0u);
		StoragePropertyQuery storagePropertyQuery = default(StoragePropertyQuery);
		storagePropertyQuery.PropertyId = 7u;
		storagePropertyQuery.QueryType = 0u;
		StoragePropertyQuery lpInBuffer = storagePropertyQuery;
		DeviceSeekPenaltyDescriptor lpOutBuffer = default(DeviceSeekPenaltyDescriptor);
		uint lpBytesReturned;
		bool num = DeviceIoControl(safeFileHandle, dwIoControlCode, ref lpInBuffer, (uint)Marshal.SizeOf(lpInBuffer), ref lpOutBuffer, (uint)Marshal.SizeOf(lpOutBuffer), out lpBytesReturned, IntPtr.Zero);
		safeFileHandle.Close();
		if (!num)
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			throw new DetectionFailedException($"Could not detect SeekPenalty of {physicalDriveName}", new Win32Exception(lastWin32Error2));
		}
		if (!lpOutBuffer.IncursSeekPenalty)
		{
			return false;
		}
		return true;
	}

	private static bool HasDriveNominalMediaRotationRate(string physicalDriveName)
	{
		SafeFileHandle safeFileHandle = CreateFileW(physicalDriveName, 3221225472u, 3u, IntPtr.Zero, 3u, 128u, IntPtr.Zero);
		if (safeFileHandle == null || safeFileHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			throw new DetectionFailedException($"Could not detect NominalMediaRotationRate of {physicalDriveName}", new Win32Exception(lastWin32Error));
		}
		uint dwIoControlCode = CTL_CODE(4u, 1035u, 0u, 3u);
		AtaIdentifyDeviceQuery ataIdentifyDeviceQuery = default(AtaIdentifyDeviceQuery);
		ataIdentifyDeviceQuery.data = new ushort[256];
		AtaIdentifyDeviceQuery lpInBuffer = ataIdentifyDeviceQuery;
		lpInBuffer.header.Length = (ushort)Marshal.SizeOf(lpInBuffer.header);
		lpInBuffer.header.AtaFlags = 2;
		lpInBuffer.header.DataTransferLength = (uint)(lpInBuffer.data.Length * 2);
		lpInBuffer.header.TimeOutValue = 3u;
		lpInBuffer.header.DataBufferOffset = Marshal.OffsetOf(typeof(AtaIdentifyDeviceQuery), "data");
		lpInBuffer.header.PreviousTaskFile = new byte[8];
		lpInBuffer.header.CurrentTaskFile = new byte[8];
		lpInBuffer.header.CurrentTaskFile[6] = 236;
		uint lpBytesReturned;
		bool num = DeviceIoControl(safeFileHandle, dwIoControlCode, ref lpInBuffer, (uint)Marshal.SizeOf(lpInBuffer), ref lpInBuffer, (uint)Marshal.SizeOf(lpInBuffer), out lpBytesReturned, IntPtr.Zero);
		safeFileHandle.Close();
		if (!num)
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			throw new DetectionFailedException($"Could not detect NominalMediaRotationRate of {physicalDriveName}", new Win32Exception(lastWin32Error2));
		}
		if (lpInBuffer.data[217] == 1)
		{
			return false;
		}
		return true;
	}
}
