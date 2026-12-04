using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CustomHasValuesModel : HasValuesModel
{
	public CustomHasValuesModel(CustomHasValuesModel customHasValuesModel)
		: base(customHasValuesModel, null)
	{
	}

	internal CustomHasValuesModel(CustomHasValuesModel customHasValuesModel, CoreItem3 coreItem3)
		: base(customHasValuesModel, coreItem3)
	{
	}

	public CustomHasValuesModel(object value)
		: base(value, BoosterX.UI.ObjectMode.Raw)
	{
	}

	public static async Task<CustomHasValuesModel> ResolveCustomHasValuesModelAsync(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
		await textWriterTopModel.ApplyJsonTextReaderAsync3(jsonTextReader, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return new CustomHasValuesModel(stringWriter.ToString());
	}

	public static CustomHasValuesModel Create(JsonTextReader jsonTextReader)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
			try
			{
				textWriterTopModel.ApplyJsonTextReader2(jsonTextReader);
				return new CustomHasValuesModel(stringWriter.ToString());
			}
			finally
			{
				((IDisposable)textWriterTopModel).Dispose();
			}
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}

	internal override ParentModel CreateParentModel(CoreItem3 coreItem3)
	{
		return new CustomHasValuesModel(this, coreItem3);
	}
}
