using System.Collections.Generic;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking;

public sealed class TweaksResourceLoader2
{
	private static TweaksResourceLoader2 _tweaksResourceLoader2;

	private CoreItem25 _coreItem25 = new CoreItem25();

	private Dictionary<string, ServiceNameDto> _cache;

	public ServiceNameDto this[string key]
	{
		get
		{
			if (!GetDictionary().TryGetValue(key.ToLower(), out var value))
			{
				return null;
			}
			return value;
		}
		set
		{
			GetDictionary()[key.ToLower()] = value;
		}
	}

	private TweaksResourceLoader2()
	{
	}

	public static TweaksResourceLoader2 GetInstance()
	{
		if (_tweaksResourceLoader2 == null)
		{
			_tweaksResourceLoader2 = new TweaksResourceLoader2();
		}
		return _tweaksResourceLoader2;
	}

	public Dictionary<string, ServiceNameDto> GetDictionary()
	{
		if (_cache == null)
		{
			_cache = new Dictionary<string, ServiceNameDto>();
			_coreItem25.Compute<List<ServiceNameDto>>("BoosterX.Resources.Data.Json.allServices.json").ForEach(SetItem);
		}
		return _cache;
	}

	private void SetItem(ServiceNameDto serviceNameDto)
	{
		this[serviceNameDto.ServiceName] = serviceNameDto;
	}
}
