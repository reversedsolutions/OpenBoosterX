namespace BoosterX.Core;

public sealed class ErrorMessageModel5
{
	private bool _flag;

	private bool _flag2;

	private SchemaVersionModel5 _schemaVersionModel5;

	public string ErrorMessage { get; set; } = string.Empty;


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

	public SchemaVersionModel5 GetSchemaVersionModel5()
	{
		return _schemaVersionModel5;
	}

	public void SetSchemaVersionModel5(SchemaVersionModel5 schemaVersionModel5)
	{
		_schemaVersionModel5 = schemaVersionModel5;
	}
}
