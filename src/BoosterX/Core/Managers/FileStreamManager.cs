using System.IO;

namespace BoosterX.Core;

public sealed class FileStreamManager
{
	private FileStream _fileStream;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	internal FileStream GetFileStream()
	{
		return _fileStream;
	}

	internal void SetFileStream(FileStream fileStream)
	{
		_fileStream = fileStream;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}
}
