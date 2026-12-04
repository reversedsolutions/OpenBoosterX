using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

internal sealed class ReasonModel23
{
	private string _provider = string.Empty;

	private VendorModel _vendorModel = VendorModel.GetInstance();

	private ToolNameModel _toolNameModel = ToolNameModel.GetInstance();

	private string _exportSha256 = string.Empty;

	private string _snapshotSha256 = string.Empty;

	private string _catalog = string.Empty;

	private string _text = string.Empty;

	private ProposedMode _proposedMode;

	private IReadOnlyList<KindModel8> _items = Array.Empty<KindModel8>();

	private bool _flag;

	private bool _flag2;

	public InvalidMode State { get; set; }

	public string Reason { get; set; } = string.Empty;


	public string GetProvider()
	{
		return _provider;
	}

	public void SetText(string value)
	{
		_provider = value;
	}

	public VendorModel GetVendorModel()
	{
		return _vendorModel;
	}

	public void SetVendorModel(VendorModel vendorModel)
	{
		_vendorModel = vendorModel;
	}

	public ToolNameModel GetToolNameModel()
	{
		return _toolNameModel;
	}

	public void SetToolNameModel(ToolNameModel toolNameModel)
	{
		_toolNameModel = toolNameModel;
	}

	public string GetExportSha256()
	{
		return _exportSha256;
	}

	public void SetTextString(string value)
	{
		_exportSha256 = value;
	}

	public string GetSnapshotSha256()
	{
		return _snapshotSha256;
	}

	public void SetText2(string value)
	{
		_snapshotSha256 = value;
	}

	public string GetCatalog()
	{
		return _catalog;
	}

	public void SetText3(string value)
	{
		_catalog = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText4(string value)
	{
		_text = value;
	}

	public ProposedMode GetProposedMode()
	{
		return _proposedMode;
	}

	public void SetProposedMode(ProposedMode proposedMode)
	{
		_proposedMode = proposedMode;
	}

	public IReadOnlyList<KindModel8> GetReadOnlyList()
	{
		return _items;
	}

	public void SetKindModel8(IReadOnlyList<KindModel8> items)
	{
		_items = items;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetWriteHardwareQualified()
	{
		return State == InvalidMode.Qualified;
	}

	internal bool CreateBoolean()
	{
		return GetReadOnlyList().Any(delegate(KindModel8 kindModel83)
		{
			MissingMode state = kindModel83.State;
			return ((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false;
		});
	}

	internal bool Validate()
	{
		if (GetVendorModel().Validate() && GetToolNameModel().Validate() && !string.IsNullOrWhiteSpace(GetProvider()) && !string.IsNullOrWhiteSpace(GetExportSha256()))
		{
			return !string.IsNullOrWhiteSpace(GetSnapshotSha256());
		}
		return false;
	}

	internal string BuildText()
	{
		StringBuilder stringBuilder = new StringBuilder("state=");
		stringBuilder.Append(State).Append('\n');
		stringBuilder.Append("MappingKnown=").Append(GetFlag()).Append(";ReadbackParsed=")
			.Append(GetFlag2())
			.Append(";WriteHardwareQualified=")
			.Append(GetWriteHardwareQualified())
			.Append('\n');
		stringBuilder.Append("reason=").Append(Reason).Append('\n');
		stringBuilder.Append("provider=").Append(GetProvider()).Append('\n');
		stringBuilder.Append("board=").Append(GetVendorModel().GetBoard()).Append('\n');
		stringBuilder.Append("tool=").Append(GetToolNameModel().GetTool()).Append('\n');
		stringBuilder.Append("export_sha256=").Append(GetExportSha256()).Append('\n');
		stringBuilder.Append("snapshot_sha256=").Append(GetSnapshotSha256()).Append('\n');
		stringBuilder.Append("catalog=").Append(GetCatalog()).Append('/')
			.Append(GetText())
			.Append('\n');
		stringBuilder.Append("evidence=").Append(GetProposedMode()).Append('\n');
		foreach (KindModel8 item in GetReadOnlyList().OrderBy((KindModel8 kindModel84) => kindModel84.GetPboModeMode()).ThenBy((KindModel8 kindModel85) => kindModel85.GetText4(), StringComparer.Ordinal))
		{
			stringBuilder.Append("field=").Append(item.GetPboModeMode()).Append(';')
				.Append(item.GetText4())
				.Append(';')
				.Append(item.Kind)
				.Append(';')
				.Append(item.GetText5())
				.Append(';')
				.Append(item.GetText6())
				.Append(';')
				.Append(item.Guid)
				.Append(';')
				.Append(item.GetText7())
				.Append(';')
				.Append(item.Width)
				.Append(';')
				.Append(item.State)
				.Append(';')
				.Append(item.GetText8())
				.Append(';')
				.Append(item.GetText())
				.Append(';')
				.Append(item.GetText2())
				.Append(';')
				.Append(item.GetText3())
				.Append(';')
				.Append(item.GetScewinCurrentSelectionMode())
				.Append(';')
				.Append(item.GetModerateMode())
				.Append('\n');
		}
		return stringBuilder.ToString();
	}
}
