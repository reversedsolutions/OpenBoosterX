using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter9 : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		DataTable obj = (DataTable)target;
		ShouldSerializeService shouldSerializeService = jsonSerializer.GetIJsonContractProvider() as ShouldSerializeService;
		topModel.RunAction5();
		foreach (DataRow row in obj.Rows)
		{
			topModel.RunAction10();
			foreach (DataColumn column in row.Table.Columns)
			{
				object obj2 = row[column];
				if (jsonSerializer.GetNullValueHandling() != (NullValueHandling)1 || (obj2 != null && obj2 != DBNull.Value))
				{
					topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString(column.ColumnName) : column.ColumnName);
					jsonSerializer.ApplyTopModel3(topModel, obj2);
				}
			}
			topModel.RunAction11();
		}
		topModel.RunAction6();
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			return null;
		}
		DataTable dataTable = obj2 as DataTable;
		if (dataTable == null)
		{
			dataTable = ((type == typeof(DataTable)) ? new DataTable() : ((DataTable)Activator.CreateInstance(type)));
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
		{
			dataTable.TableName = (string)jsonTextReader.Value;
			jsonTextReader.RunAction9();
			if (jsonTextReader.GetJsonToken() == JsonToken.Null)
			{
				return dataTable;
			}
		}
		if (jsonTextReader.GetJsonToken() != JsonToken.StartArray)
		{
			throw PathModel3.Create(jsonTextReader, "Unexpected JSON token when reading DataTable. Expected StartArray, got {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		jsonTextReader.RunAction9();
		while (jsonTextReader.GetJsonToken() != JsonToken.EndArray)
		{
			AddEntry(jsonTextReader, dataTable, jsonSerializer);
			jsonTextReader.RunAction9();
		}
		return dataTable;
	}

	private static void AddEntry(JsonTextReader jsonTextReader, DataTable dataTable, JsonSerializer jsonSerializer)
	{
		DataRow dataRow = dataTable.NewRow();
		jsonTextReader.RunAction9();
		while (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
		{
			string text = (string)jsonTextReader.Value;
			jsonTextReader.RunAction9();
			DataColumn dataColumn = dataTable.Columns[text];
			if (dataColumn == null)
			{
				Type dataType = ResolveType(jsonTextReader);
				dataColumn = new DataColumn(text, dataType);
				dataTable.Columns.Add(dataColumn);
			}
			if (dataColumn.DataType == typeof(DataTable))
			{
				if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
				{
					jsonTextReader.RunAction9();
				}
				DataTable dataTable2 = new DataTable();
				while (jsonTextReader.GetJsonToken() != JsonToken.EndArray)
				{
					AddEntry(jsonTextReader, dataTable2, jsonSerializer);
					jsonTextReader.RunAction9();
				}
				dataRow[text] = dataTable2;
			}
			else if (dataColumn.DataType.IsArray && dataColumn.DataType != typeof(byte[]))
			{
				if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
				{
					jsonTextReader.RunAction9();
				}
				List<object> list = new List<object>();
				while (jsonTextReader.GetJsonToken() != JsonToken.EndArray)
				{
					list.Add(jsonTextReader.Value);
					jsonTextReader.RunAction9();
				}
				Array array = Array.CreateInstance(dataColumn.DataType.GetElementType(), list.Count);
				((ICollection)list).CopyTo(array, 0);
				dataRow[text] = array;
			}
			else
			{
				object value = ((jsonTextReader.Value != null) ? (jsonSerializer.Compute3(jsonTextReader, dataColumn.DataType) ?? DBNull.Value) : DBNull.Value);
				dataRow[text] = value;
			}
			jsonTextReader.RunAction9();
		}
		dataRow.EndEdit();
		dataTable.Rows.Add(dataRow);
	}

	private static Type ResolveType(JsonTextReader jsonTextReader)
	{
		JsonToken jsonToken = jsonTextReader.GetJsonToken();
		switch (jsonToken)
		{
		case JsonToken.StartArray:
			jsonTextReader.RunAction9();
			if (jsonTextReader.GetJsonToken() == JsonToken.StartObject)
			{
				return typeof(DataTable);
			}
			return ResolveType(jsonTextReader).MakeArrayType();
		case JsonToken.Null:
		case JsonToken.Undefined:
		case JsonToken.EndArray:
			return typeof(string);
		default:
			throw PathModel3.Create(jsonTextReader, "Unexpected JSON token when reading DataTable: {0}".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Date:
		case JsonToken.Bytes:
			return jsonTextReader.TargetType;
		}
	}

	public override bool CanConvert(Type type)
	{
		return typeof(DataTable).IsAssignableFrom(type);
	}
}
