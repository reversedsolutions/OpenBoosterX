namespace BoosterX.Core;

public sealed class MessageModel
{
	private bool _flag;

	private CancelledMode _cancelledMode;

	private string _text;

	public string Message { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public CancelledMode GetCancelledMode()
	{
		return _cancelledMode;
	}

	public void SetCancelledMode(CancelledMode cancelledMode)
	{
		_cancelledMode = cancelledMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public static MessageModel GetInstance()
	{
		MessageModel messageModel = new MessageModel();
		messageModel.SetFlag(enabled: true);
		return messageModel;
	}

	public static MessageModel Create(CancelledMode cancelledMode, string text, string text2)
	{
		MessageModel messageModel = new MessageModel();
		messageModel.SetFlag(enabled: false);
		messageModel.SetCancelledMode(cancelledMode);
		messageModel.Message = text;
		messageModel.SetText(text2);
		return messageModel;
	}
}
