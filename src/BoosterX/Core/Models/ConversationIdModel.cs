using System;

namespace BoosterX.Core;

public sealed class ConversationIdModel : ObservableViewModelBase
{
	private bool _isSelected;

	public Guid ConversationId { get; set; }

	public string Title { get; set; } = string.Empty;


	public string Date { get; set; } = string.Empty;


	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}
}
