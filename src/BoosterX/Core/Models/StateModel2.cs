namespace BoosterX.Core;

internal sealed class StateModel2
{
	private int _number;

	private bool _flag;

	private SummaryModel _summaryModel;

	private CapturePolicyRevisionModel _capturePolicyRevisionModel;

	private MessageModel2 _messageModel2;

	public State10 State { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public SummaryModel GetSummaryModel()
	{
		return _summaryModel;
	}

	public void SetSummaryModel(SummaryModel summaryModel)
	{
		_summaryModel = summaryModel;
	}

	public CapturePolicyRevisionModel GetCapturePolicyRevisionModel()
	{
		return _capturePolicyRevisionModel;
	}

	public void SetCapturePolicyRevisionModel(CapturePolicyRevisionModel capturePolicyRevisionModel)
	{
		_capturePolicyRevisionModel = capturePolicyRevisionModel;
	}

	public MessageModel2 GetMessageModel2()
	{
		return _messageModel2;
	}

	public void SetMessageModel2(MessageModel2 messageModel2)
	{
		_messageModel2 = messageModel2;
	}
}
