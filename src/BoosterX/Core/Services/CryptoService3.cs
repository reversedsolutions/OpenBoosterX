using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.RemoteRepairContract;

namespace BoosterX.Core;

internal sealed class CryptoService3
{
	private sealed class State
	{
		public string BootId { get; set; }

		public Dictionary<string, string> Rules { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	}

	private readonly string _name;

	private readonly Func<string> _factory;

	private readonly object _syncRoot = new object();

	private State _state;

	internal CryptoService3(string value, Func<string> selector)
	{
		_name = value;
		_factory = selector;
	}

	private State GetState()
	{
		if (_state != null)
		{
			return _state;
		}
		string text = _factory();
		if (!string.IsNullOrWhiteSpace(text) && !(text == "unknown"))
		{
			State state = (File.Exists(_name) ? JsonConvert.DeserializeObject<State>(ClientConfigManifestService.ReadFile(_name, 262144L)) : null);
			if (state != null && (state.Rules == null || state.Rules.Count > 400))
			{
				throw new InvalidDataException("Invalid repair restart journal.");
			}
			return _state = ((state?.BootId == text) ? state : new State
			{
				BootId = text
			});
		}
		throw new IOException("Cannot identify the Windows boot session.");
	}

	private static string SerializeJson(RepairRule repairRule)
	{
		using SHA256 sHA = SHA256.Create();
		return Convert.ToBase64String(sHA.ComputeHash(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject2(repairRule))));
	}

	internal bool IsValidRepairRule(RepairRule repairRule)
	{
		lock (_syncRoot)
		{
			if (_state == null && !File.Exists(_name))
			{
				return false;
			}
			string value;
			return GetState().Rules.TryGetValue(repairRule.Id, out value) && value == SerializeJson(repairRule);
		}
	}

	internal void SerializeJsonRepairRule(RepairRule repairRule)
	{
		lock (_syncRoot)
		{
			State state = GetState();
			if (state.Rules.Count >= 400 && !state.Rules.ContainsKey(repairRule.Id))
			{
				throw new InvalidDataException("Repair restart journal is full; restart Windows.");
			}
			state.Rules[repairRule.Id] = SerializeJson(repairRule);
			ClientConfigManifestService.WriteFile(_name, JsonConvert.SerializeObject2(state));
		}
	}

	internal void SerializeJson2()
	{
		lock (_syncRoot)
		{
			ClientConfigManifestService.WriteFile(_name, JsonConvert.SerializeObject2(GetState()));
		}
	}
}
