using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark;

namespace BoosterX.Core;

internal sealed class CryptoService
{
	internal sealed class ParticipantIdItem
	{
		public Guid ParticipantId { get; set; }

		public string Secret { get; set; }
	}

	private static readonly byte[] _buffer = Encoding.UTF8.GetBytes("BoosterX.PcBenchmark.Participant.v1");

	private readonly string _name;

	internal CryptoService(string value = null)
	{
		_name = value ?? Path.Combine(BoosterX.Modules.PcBenchmark.HistoryHelper.GetString(), "participant.dat");
	}

	internal ParticipantIdItem ReadFile()
	{
		if (!File.Exists(_name))
		{
			return null;
		}
		try
		{
			byte[] bytes = ProtectedData.Unprotect(File.ReadAllBytes(_name), _buffer, DataProtectionScope.CurrentUser);
			return JsonConvert.DeserializeObject<ParticipantIdItem>(Encoding.UTF8.GetString(bytes));
		}
		catch (Exception ex) when (((ex is CryptographicException || ex is IOException || ex is BoosterXException3) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	internal void WriteFile(Guid id, string text)
	{
		if (!(id == Guid.Empty) && !string.IsNullOrWhiteSpace(text))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_name) ?? throw new InvalidDataException("Participant path has no directory."));
			byte[] bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject2(new ParticipantIdItem
			{
				ParticipantId = id,
				Secret = text
			})), _buffer, DataProtectionScope.CurrentUser);
			string text2 = _name + "." + Guid.NewGuid().ToString("N") + ".tmp";
			File.WriteAllBytes(text2, bytes);
			if (File.Exists(_name))
			{
				File.Replace(text2, _name, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text2, _name);
			}
			return;
		}
		throw new ArgumentException("Participant credentials are required.");
	}
}
