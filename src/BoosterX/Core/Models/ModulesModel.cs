using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media.Imaging;

namespace BoosterX.Core;

internal sealed class ModulesModel : ObservableViewModelBase
{
	private KindModel3 _isUser;

	private KindModel3 _kindModel3;

	private KindModel3 _kindModel32;

	private Action _callback;

	private bool _isUser2;

	private bool _isGenerating;

	private bool _isSystemMessage;

	private bool _isMessageOnWrite = true;

	private string _message;

	private bool _isAwaitingResponse;

	private string _reasoning = string.Empty;

	private Visibility _hasReasoning = Visibility.Collapsed;

	private bool _isReasoningExpanded = true;

	private bool _isReasoningActive;

	private BitmapImage _messageImage;

	private Visibility _hasMessageImage = Visibility.Collapsed;

	private Visibility _hasTweak = Visibility.Collapsed;

	private ObservableCollection<NameBModel> _tweaks = new ObservableCollection<NameBModel>();

	public ObservableCollection<KindModel3> Modules { get; } = new ObservableCollection<KindModel3>();


	public bool IsUser
	{
		get
		{
			return _isUser2;
		}
		set
		{
			_isUser2 = value;
			if (value)
			{
				Modules.Clear();
				_isUser = null;
				_kindModel3 = null;
				_kindModel32 = null;
			}
			else
			{
				AddEntry2();
				AddEntry();
				AddEntry3();
			}
			OnPropertyChanged("IsUser");
		}
	}

	public bool IsGenerating
	{
		get
		{
			return _isGenerating;
		}
		set
		{
			_isGenerating = value;
			AddEntry3();
			OnPropertyChanged("IsGenerating");
		}
	}

	public bool IsSystemMessage
	{
		get
		{
			return _isSystemMessage;
		}
		set
		{
			_isSystemMessage = value;
			OnPropertyChanged("IsSystemMessage");
		}
	}

	public bool IsMessageOnWrite
	{
		get
		{
			return _isMessageOnWrite;
		}
		set
		{
			_isMessageOnWrite = value;
			OnPropertyChanged("IsMessageOnWrite");
		}
	}

	public string Message
	{
		get
		{
			return _message;
		}
		set
		{
			_message = value;
			AddEntry();
			OnPropertyChanged("Message");
			if (_isAwaitingResponse && !string.IsNullOrWhiteSpace(value))
			{
				IsAwaitingResponse = false;
			}
		}
	}

	public bool IsAwaitingResponse
	{
		get
		{
			return _isAwaitingResponse;
		}
		set
		{
			_isAwaitingResponse = value;
			OnPropertyChanged("IsAwaitingResponse");
		}
	}

	public string Reasoning
	{
		get
		{
			return _reasoning;
		}
		set
		{
			_reasoning = value ?? string.Empty;
			HasReasoning = (string.IsNullOrWhiteSpace(_reasoning) ? Visibility.Collapsed : Visibility.Visible);
			AddEntry2();
			OnPropertyChanged("Reasoning");
		}
	}

	public Visibility HasReasoning
	{
		get
		{
			return _hasReasoning;
		}
		private set
		{
			_hasReasoning = value;
			OnPropertyChanged("HasReasoning");
		}
	}

	public bool IsReasoningExpanded
	{
		get
		{
			return _isReasoningExpanded;
		}
		set
		{
			_isReasoningExpanded = value;
			if (_kindModel3 != null)
			{
				_kindModel3.IsExpanded = value;
			}
			OnPropertyChanged("IsReasoningExpanded");
		}
	}

	public bool IsReasoningActive
	{
		get
		{
			return _isReasoningActive;
		}
		set
		{
			_isReasoningActive = value;
			if (_kindModel3 != null)
			{
				_kindModel3.IsActive = value;
			}
			OnPropertyChanged("IsReasoningActive");
		}
	}

	public BitmapImage MessageImage
	{
		get
		{
			return _messageImage;
		}
		set
		{
			_messageImage = value;
			OnPropertyChanged("MessageImage");
		}
	}

	public Visibility HasMessageImage
	{
		get
		{
			return _hasMessageImage;
		}
		set
		{
			_hasMessageImage = value;
			OnPropertyChanged("HasMessageImage");
		}
	}

	public Visibility HasTweak
	{
		get
		{
			return _hasTweak;
		}
		set
		{
			_hasTweak = value;
			OnPropertyChanged("HasTweak");
		}
	}

	public ObservableCollection<NameBModel> Tweaks
	{
		get
		{
			return _tweaks;
		}
		set
		{
			_tweaks = value;
			OnPropertyChanged("Tweaks");
		}
	}

	internal Action GetAction()
	{
		return _callback;
	}

	internal void SetAction(Action callback)
	{
		_callback = callback;
	}

	private void AddEntry()
	{
		if (IsUser)
		{
			return;
		}
		if (string.IsNullOrEmpty(_message))
		{
			if (_isUser != null)
			{
				Modules.Remove(_isUser);
				_isUser = null;
			}
			return;
		}
		if (_isUser == null)
		{
			_isUser = new KindModel3("Markdown");
			Modules.Add(_isUser);
		}
		_isUser.Content = _message;
	}

	private void AddEntry2()
	{
		if (IsUser)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(_reasoning))
		{
			if (_kindModel3 != null)
			{
				Modules.Remove(_kindModel3);
				_kindModel3 = null;
			}
			return;
		}
		if (_kindModel3 == null)
		{
			_kindModel3 = new KindModel3("Reasoning")
			{
				IsExpanded = _isReasoningExpanded,
				IsActive = _isReasoningActive
			};
			Modules.Add(_kindModel3);
		}
		_kindModel3.Content = _reasoning;
	}

	private void AddEntry3()
	{
		if (!IsUser && _isGenerating)
		{
			if (_kindModel32 == null)
			{
				_kindModel32 = new KindModel3("Generation")
				{
					IsActive = true
				};
				Modules.Add(_kindModel32);
			}
		}
		else if (_kindModel32 != null)
		{
			Modules.Remove(_kindModel32);
			_kindModel32 = null;
		}
	}
}
