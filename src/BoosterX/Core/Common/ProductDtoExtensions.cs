using BoosterX.Internal.Json;

namespace BoosterX.Core;

public static class ProductDtoExtensions
{
	public static string FormatText(this ProductDto productDto)
	{
		return JsonConvert.FormatText16(productDto, CoreItem30.ErrorModel3);
	}
}
