using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class ListHelper
{
	internal sealed class CityItem
	{
		public string City { get; set; }

		public string Country { get; set; }

		public string IP { get; set; }

		public int Port { get; set; }
	}

	private static readonly List<CityModel2> _list = new List<CityModel2>
	{
		new CityModel2
		{
			City = "Frankfurt",
			Country = "de",
			IP = "172.104.129.111",
			Port = 27015
		}
	};

	public static async Task<List<CityModel2>> GetListAsync()
	{
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("GetServers", null);
		if (successModel.Success && !string.IsNullOrWhiteSpace(successModel.Message))
		{
			try
			{
				List<CityItem> list = JsonConvert.DeserializeObject<List<CityItem>>(successModel.Message);
				if (list != null && list.Count != 0)
				{
					List<CityModel2> list2 = list.Where((CityItem cityItem3) => !string.IsNullOrWhiteSpace(cityItem3.City) && !string.IsNullOrWhiteSpace(cityItem3.IP)).Select(delegate(CityItem cityItem4)
					{
						CityModel2 obj2 = new CityModel2
						{
							City = cityItem4.City.Trim(),
							Country = (cityItem4.Country ?? "us").Trim().ToLowerInvariant(),
							IP = cityItem4.IP.Trim()
						};
						int port = cityItem4.Port;
						obj2.Port = ((port <= 0 || port > 65535) ? 27015 : cityItem4.Port);
						return obj2;
					}).ToList();
					return (list2.Count > 0) ? list2 : CreateCityModel2();
				}
				return CreateCityModel2();
			}
			catch
			{
				return CreateCityModel2();
			}
		}
		return CreateCityModel2();
	}

	private static List<CityModel2> CreateCityModel2()
	{
		return _list.Select((CityModel2 cityModel25) => new CityModel2
		{
			City = cityModel25.City,
			Country = cityModel25.Country,
			IP = cityModel25.IP,
			Port = cityModel25.Port
		}).ToList();
	}
}
