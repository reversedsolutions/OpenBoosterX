using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace BoosterX
{
	internal static class Program
	{
		private static readonly Dictionary<string, Assembly> Loaded = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool SetDllDirectory(string lpPathName);

		[STAThread]
		public static void Main()
		{
			ExtractNativeLibraries();
			AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
			RunApp();
		}

		private static void RunApp()
		{
			App app = new App();
			app.InitializeComponent();
			app.Run();
		}

		private static void ExtractNativeLibraries()
		{
			try
			{
				Assembly asm = typeof(Program).Assembly;
				string version = asm.GetName().Version?.ToString() ?? "1.0.0.0";
				string nativeDir = Path.Combine(Path.GetTempPath(), "OpenBoosterX", "native", version);
				Directory.CreateDirectory(nativeDir);

				const string prefix = "embedded.native.";
				foreach (string resName in asm.GetManifestResourceNames())
				{
					if (!resName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}

					string fileName = resName.Substring(prefix.Length);
					string targetPath = Path.Combine(nativeDir, fileName);
					if (!File.Exists(targetPath))
					{
						using (Stream s = asm.GetManifestResourceStream(resName))
						{
							if (s != null)
							{
								using (FileStream fs = File.Create(targetPath))
								{
									s.CopyTo(fs);
								}
							}
						}
					}
				}

				SetDllDirectory(nativeDir);
			}
			catch
			{
			}
		}

		private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
		{
			string simpleName = new AssemblyName(args.Name).Name;
			if (string.IsNullOrEmpty(simpleName))
			{
				return null;
			}

			lock (Loaded)
			{
				if (Loaded.TryGetValue(simpleName, out Assembly cached))
				{
					return cached;
				}
			}

			Assembly executing = typeof(Program).Assembly;
			string targetRes = "embedded.managed." + simpleName + ".dll";
			string matched = null;
			foreach (string resName in executing.GetManifestResourceNames())
			{
				if (string.Equals(resName, targetRes, StringComparison.OrdinalIgnoreCase))
				{
					matched = resName;
					break;
				}
			}

			if (matched == null)
			{
				return null;
			}

			using (Stream s = executing.GetManifestResourceStream(matched))
			{
				if (s == null)
				{
					return null;
				}

				byte[] buffer = new byte[s.Length];
				int offset = 0;
				while (offset < buffer.Length)
				{
					int read = s.Read(buffer, offset, buffer.Length - offset);
					if (read <= 0)
					{
						break;
					}
					offset += read;
				}

				Assembly loaded = Assembly.Load(buffer);
				lock (Loaded)
				{
					Loaded[simpleName] = loaded;
				}
				return loaded;
			}
		}
	}
}
