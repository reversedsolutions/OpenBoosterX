namespace BoosterX.Core;

internal sealed class DescriptionModel8
{
	private readonly HistoryService2 _historyService2;

	private readonly uint _uInt32;

	public string Description { get; }

	public string DateCreated { get; }

	public string RestorePointType { get; }

	public RelayCommand Restore => new RelayCommand(ExecuteRestore);

	public RelayCommand Delete => new RelayCommand(ExecuteDelete);

	public DescriptionModel8(DescriptionModel2 descriptionModel2, HistoryService2 historyService2)
	{
		_historyService2 = historyService2;
		_uInt32 = descriptionModel2.GetUInt32();
		Description = (string.IsNullOrWhiteSpace(descriptionModel2.Description) ? LocalizationService.GetString("WindowsRestoreUnnamedPoint") : descriptionModel2.Description);
		DateCreated = descriptionModel2.DateCreated.ToString("dd.MM.yyyy HH:mm");
		RestorePointType = BackupHelper.FormatText(descriptionModel2.RestorePointType);
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	private async void ExecuteRestore(object value)
	{
		await _historyService2.LaunchProcessAsync(GetUInt32());
	}

	private async void ExecuteDelete(object value)
	{
		await _historyService2.ApplyUInt32Async(GetUInt32());
	}
}
