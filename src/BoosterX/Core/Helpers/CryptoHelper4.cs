using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class CryptoHelper4
{
	internal static void ApplyBuildIdDto(BuildIdDto buildIdDto)
	{
		if (buildIdDto?.Integrity == null)
		{
			throw new InvalidDataException("Submission integrity section is required.");
		}
		CanonicalizationDto integrity = buildIdDto.Integrity;
		ItemsDto artifacts = buildIdDto.Artifacts;
		List<NameDto5> list;
		if (artifacts != null)
		{
			list = artifacts.Items;
			if (list != null)
			{
				goto IL_003b;
			}
		}
		list = new List<NameDto5>();
		goto IL_003b;
		IL_003b:
		integrity.ArtifactManifestSha256 = FormatText2(list);
		buildIdDto.SubmissionId = null;
		buildIdDto.Integrity.CanonicalPayloadSha256 = null;
		string text = ComputeHash(CreateByte(buildIdDto));
		buildIdDto.Integrity.CanonicalPayloadSha256 = text;
		buildIdDto.SubmissionId = "pcbx_" + text.ToLowerInvariant();
	}

	internal static string FormatText(BuildIdDto buildIdDto)
	{
		return FormatTextParentModel(ResolveParentModel(buildIdDto, flag: false));
	}

	internal static byte[] CreateByte(BuildIdDto buildIdDto)
	{
		return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(FormatTextParentModel(ResolveParentModel(buildIdDto, flag: true)));
	}

	internal static bool Matches(BuildIdDto buildIdDto)
	{
		if (buildIdDto?.Integrity != null && !string.IsNullOrWhiteSpace(buildIdDto.SubmissionId))
		{
			string text = ComputeHash(CreateByte(buildIdDto));
			if (CryptoHelper9.Matches(text, buildIdDto.Integrity.CanonicalPayloadSha256))
			{
				return string.Equals(buildIdDto.SubmissionId, "pcbx_" + text.ToLowerInvariant(), StringComparison.Ordinal);
			}
			return false;
		}
		return false;
	}

	internal static string FormatText2(object value)
	{
		return ComputeHash(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(FormatTextParentModel(ResolveParentModel2(ParentModel.Create3(value, GetJsonSerializer())))));
	}

	private static ParentModel ResolveParentModel(BuildIdDto buildIdDto, bool flag)
	{
		ParentModel parentModel = ParentModel.Create3(buildIdDto, GetJsonSerializer());
		if (flag && parentModel is JObject jObject)
		{
			jObject.Remove("submission_id");
			if (jObject["integrity"] is JObject jObject2)
			{
				jObject2.Remove("canonical_payload_sha256");
			}
		}
		CleanupResources(parentModel);
		return ResolveParentModel2(parentModel);
	}

	private static JsonSerializer GetJsonSerializer()
	{
		ErrorModel3 errorModel = new ErrorModel3();
		errorModel.CultureInfo = CultureInfo.InvariantCulture;
		errorModel.ApplyNullValueHandling((NullValueHandling)0);
		errorModel.ApplyJsonSerializerResult2((JsonSerializerResult2)0);
		errorModel.ApplyJsonTextReaderKind2((JsonTextReaderKind2)1);
		errorModel.ApplyJsonTextReaderKind((JsonTextReaderKind)0);
		JsonSerializer jsonSerializer = JsonSerializer.Create(errorModel);
		jsonSerializer.CreateCustomCollection().Add(new CoreController18JsonConverter());
		return jsonSerializer;
	}

	private static ParentModel ResolveParentModel2(ParentModel parentModel)
	{
		if (!(parentModel is JObject jObject))
		{
			if (!(parentModel is JArray source))
			{
				return parentModel.GetParentModel5();
			}
			return new JArray(source.Select(ResolveParentModel2));
		}
		return new JObject(jObject.GetNameModel4().OrderBy((NameModel4 nameModel43) => nameModel43.Name, StringComparer.Ordinal).Select((NameModel4 nameModel44) => new NameModel4(nameModel44.Name, ResolveParentModel2(nameModel44.Value))));
	}

	private static void CleanupResources(ParentModel parentModel)
	{
		IEnumerable<ParentModel> source;
		if (!(parentModel is HasValuesModel2 hasValuesModel))
		{
			IEnumerable<ParentModel> enumerable = new ParentModel[1] { parentModel };
			source = enumerable;
		}
		else
		{
			source = new ParentModel[1] { parentModel }.Concat(hasValuesModel.GetParentModel6());
		}
		foreach (HasValuesModel item in source.OfType<HasValuesModel>())
		{
			if (item.Type == BoosterX.UI.ObjectMode.Float)
			{
				double d = Convert.ToDouble(item.Value, CultureInfo.InvariantCulture);
				if (double.IsNaN(d) || double.IsInfinity(d))
				{
					throw new InvalidDataException("Canonical JSON cannot contain NaN or infinity.");
				}
			}
		}
	}

	private static string FormatTextParentModel(ParentModel parentModel)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		try
		{
			TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
			textWriterTopModel.ApplyJsonSerializerResult3((JsonSerializerResult3)0);
			textWriterTopModel.SetCultureInfo(CultureInfo.InvariantCulture);
			textWriterTopModel.ApplyJsonSerializerResult((JsonSerializerResult)1);
			using TextWriterTopModel textWriterTopModel2 = textWriterTopModel;
			parentModel.ApplyTopModel(textWriterTopModel2);
			textWriterTopModel2.RunAction15();
			return stringBuilder.ToString();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}

	private static string ComputeHash(byte[] bytes)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(bytes)).Replace("-", string.Empty);
	}
}
