using System.Collections.Generic;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal static class CoreUtility11
{
	public static readonly IDictionary<string, JsonSchemaType> Cache = new Dictionary<string, JsonSchemaType>
	{
		{
			"string",
			JsonSchemaType.String
		},
		{
			"object",
			JsonSchemaType.Object
		},
		{
			"integer",
			JsonSchemaType.Integer
		},
		{
			"number",
			JsonSchemaType.Float
		},
		{
			"null",
			JsonSchemaType.Null
		},
		{
			"boolean",
			JsonSchemaType.Boolean
		},
		{
			"array",
			JsonSchemaType.Array
		},
		{
			"any",
			JsonSchemaType.Any
		}
	};
}
