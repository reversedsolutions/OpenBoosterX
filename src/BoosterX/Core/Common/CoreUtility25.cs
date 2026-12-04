using System.Collections.Generic;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class CoreUtility25
{
	public static readonly ErrorModel3 ErrorModel3;

	static CoreUtility25()
	{
		ErrorModel3 errorModel = new ErrorModel3();
		errorModel.ApplyJsonSerializerKind5((JsonSerializerKind5)2);
		errorModel.ApplyJsonTextReaderKind3((JsonTextReaderKind3)0);
		IList<JsonConverter3> items = errorModel.Items;
		DateTimeStylesCustomJsonConverter4 dateTimeStylesCustomJsonConverter = new DateTimeStylesCustomJsonConverter4();
		dateTimeStylesCustomJsonConverter.SetDateTimeStyles(DateTimeStyles.AssumeUniversal);
		items.Add(dateTimeStylesCustomJsonConverter);
		ErrorModel3 = errorModel;
	}
}
