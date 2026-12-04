using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace PIManagerX;

public static class BoosterXAssemblyResolver
{
	private static readonly object Sync = new object();

	private static Assembly _source;

	private static Lazy<Assembly> _hardwareMonitor;

	public static void Register(Assembly resourceAssembly)
	{
		if (resourceAssembly == null)
		{
			throw new ArgumentNullException("resourceAssembly");
		}
		lock (Sync)
		{
			if (_source != null)
			{
				if ((object)_source != resourceAssembly)
				{
					throw new InvalidOperationException("The architecture resolver already has a resource assembly.");
				}
				return;
			}
			_source = resourceAssembly;
			_hardwareMonitor = new Lazy<Assembly>(() => LoadHardwareMonitor(resourceAssembly));
			AppDomain.CurrentDomain.AssemblyResolve += ResolveArchitectureAssembly;
		}
	}

	private static Assembly ResolveArchitectureAssembly(object sender, ResolveEventArgs args)
	{
		if (!string.Equals(new AssemblyName(args.Name).Name, "LibreHardwareMonitorLib", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return _hardwareMonitor.Value;
	}

	private static Assembly LoadHardwareMonitor(Assembly resourceAssembly)
	{
		string text = RuntimeInformation.ProcessArchitecture switch
		{
			Architecture.X64 => "BoosterX.Dependencies.x64.LibreHardwareMonitorLib.dll", 
			Architecture.Arm64 => "BoosterX.Dependencies.arm64.LibreHardwareMonitorLib.dll", 
			_ => throw new PlatformNotSupportedException($"LibreHardwareMonitor does not support {RuntimeInformation.ProcessArchitecture}."), 
		};
		using Stream stream = resourceAssembly.GetManifestResourceStream(text) ?? throw new FileNotFoundException("Embedded LibreHardwareMonitor assembly was not found.", text);
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return Assembly.Load(memoryStream.ToArray());
	}
}
