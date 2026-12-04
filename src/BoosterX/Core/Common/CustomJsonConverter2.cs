using System;
using System.Data;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter2 : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		DataSet obj = (DataSet)target;
		ShouldSerializeService shouldSerializeService = jsonSerializer.GetIJsonContractProvider() as ShouldSerializeService;
		CustomJsonConverter9 customJsonConverter = new CustomJsonConverter9();
		topModel.RunAction10();
		foreach (DataTable table in obj.Tables)
		{
			topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString(table.TableName) : table.TableName);
			customJsonConverter.WriteJson(topModel, table, jsonSerializer);
		}
		topModel.RunAction11();
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			return null;
		}
		DataSet dataSet = ((type == typeof(DataSet)) ? new DataSet() : ((DataSet)Activator.CreateInstance(type)));
		CustomJsonConverter9 customJsonConverter = new CustomJsonConverter9();
		jsonTextReader.RunAction9();
		while (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
		{
			DataTable dataTable = dataSet.Tables[(string)jsonTextReader.Value];
			bool num = dataTable != null;
			dataTable = (DataTable)customJsonConverter.ReadJson(jsonTextReader, typeof(DataTable), dataTable, jsonSerializer);
			if (!num)
			{
				dataSet.Tables.Add(dataTable);
			}
			jsonTextReader.RunAction9();
		}
		return dataSet;
	}

	public override bool CanConvert(Type type)
	{
		return typeof(DataSet).IsAssignableFrom(type);
	}
}
