using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace BoosterX.Core;

internal static class CryptoHelper3
{
	internal static void DeletePath(string value, string text, long count2, int count3)
	{
		if (count2 > 0L && count3 >= 1)
		{
			string fullPath = Path.GetFullPath(value);
			using SHA256 sHA = SHA256.Create();
			string text2 = BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(fullPath.ToUpperInvariant()))).Replace("-", string.Empty);
			Mutex mutex = new Mutex(initiallyOwned: false, "Local\\BoosterX.Log." + text2);
			try
			{
				bool flag = false;
				try
				{
					try
					{
						flag = mutex.WaitOne(TimeSpan.FromSeconds(2.0));
					}
					catch (AbandonedMutexException)
					{
						flag = true;
					}
					if (!flag)
					{
						throw new IOException("Log writer mutex timed out.");
					}
					FileInfo fileInfo = new FileInfo(fullPath);
					if (fileInfo.Exists && fileInfo.Length > 0L && fileInfo.Length + Encoding.UTF8.GetByteCount(text) + 3L > count2)
					{
						for (int num = count3; num >= 1; num--)
						{
							string text3 = ((num == 1) ? fullPath : (fullPath + "." + (num - 1)));
							string text4 = fullPath + "." + num;
							if (File.Exists(text3))
							{
								if (File.Exists(text4))
								{
									File.Delete(text4);
								}
								File.Move(text3, text4);
							}
						}
					}
					File.AppendAllText(fullPath, text, Encoding.UTF8);
					return;
				}
				finally
				{
					if (flag)
					{
						mutex.ReleaseMutex();
					}
				}
			}
			finally
			{
				((IDisposable)mutex).Dispose();
			}
		}
		throw new ArgumentOutOfRangeException();
	}
}
