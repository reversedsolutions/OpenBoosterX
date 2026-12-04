using System;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

internal static class StateModelHelper
{
	internal static string BuildText(StateModel13 stateModel13)
	{
		if (stateModel13 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder("catalog=");
		stringBuilder.Append(stateModel13.GetText3()).Append('\n');
		stringBuilder.Append("snapshot=").Append(stateModel13.GetSnapshot()).Append('\n');
		stringBuilder.Append("provider=").Append(stateModel13.GetProvider()).Append('\n');
		stringBuilder.Append("board=").Append(stateModel13.GetVendorModel().GetBoard()).Append('\n');
		stringBuilder.Append("tool=").Append(stateModel13.GetToolNameModel().GetTool()).Append('\n');
		foreach (FieldModel item in stateModel13.GetReadOnlyList().OrderBy((FieldModel fieldModel3) => fieldModel3.Field).ThenBy((FieldModel fieldModel4) => fieldModel4.CoreKey, StringComparer.Ordinal))
		{
			stringBuilder.Append("patch=").Append(item.Field).Append('/')
				.Append(item.CoreKey)
				.Append('/')
				.Append(item.Token)
				.Append('/')
				.Append(item.Variable)
				.Append('/')
				.Append(item.Guid)
				.Append('/')
				.Append(item.Offset)
				.Append('/')
				.Append(item.Width)
				.Append('/')
				.Append(item.OldRaw)
				.Append('/')
				.Append(item.NewRaw)
				.Append('/')
				.Append(item.Kind)
				.Append('/')
				.Append(item.NewOptionCode)
				.Append('/')
				.Append(item.NewNumericValue)
				.Append('/')
				.Append(item.NewSignedMargin)
				.Append('/')
				.Append(item.NewState)
				.Append('\n');
		}
		return CryptoHelper12.ComputeHash(stringBuilder.ToString());
	}
}
