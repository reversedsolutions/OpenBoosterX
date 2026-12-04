namespace BoosterX.Core;

public sealed class SingleManager4
{
	private string _text;

	private float _single;

	private float _single2;

	private float _single3;

	private float _single4;

	private float _single5;

	private float _single6;

	private float _single7;

	private float _single8;

	private float _single9;

	private float _single10;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private ByteManager2 _byteManager2;

	private BoosterXOptionKind27 _boosterXOptionKind27;

	public SingleManager4(string value, int[] int32Array)
	{
		SetText(value);
		ByteManager2 byteManager = new ByteManager2();
		byteManager.SetByte2((byte)int32Array[5]);
		byteManager.SetByte3((byte)int32Array[6]);
		byteManager.SetByte4((byte)int32Array[7]);
		byteManager.SetByte((byte)int32Array[8]);
		SetByteManager2(byteManager);
		SetSingle4(int32Array[11] & 7);
		SetFlag(((int32Array[14] >> 4) & 4) != 0);
		SetSingle6((float)int32Array[4] / 2f);
		SetFlagBoolean((int32Array[11] & 8) != 0);
		SetSingle9((float)(int32Array[11] >> 4) / 10f);
		SetSingle8((float)(int32Array[12] >> 4) / 10f);
		SetSingle10((float)(int32Array[12] & 0xF) / 10f);
		SetSingle7(int32Array[9]);
		SetSingle((float)int32Array[15] / 10f);
		SetSingle2((float)int32Array[13] / 10f);
		SetFlag3(((int32Array[14] >> 4) & 8) != 0);
		SetFlag2(((int32Array[14] >> 4) & 1) != 0);
		SetBoosterXOptionKind27((BoosterXOptionKind27)((int32Array[14] & 0xF) >> 1));
		SetSingle3((float)(int32Array[3] << 24 >> 24) / 10f);
		SetSingle5((float)(int32Array[10] << 24 >> 24) / 10f);
		SetFlag4(((int32Array[14] >> 4) & 2) == 2);
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public float GetSingle()
	{
		return _single;
	}

	private void SetSingle(float value)
	{
		_single = value;
	}

	public float GetSingle2()
	{
		return _single2;
	}

	private void SetSingle2(float value)
	{
		_single2 = value;
	}

	public float GetSingle3()
	{
		return _single3;
	}

	private void SetSingle3(float value)
	{
		_single3 = value;
	}

	public float GetSingle4()
	{
		return _single4;
	}

	private void SetSingle4(float value)
	{
		_single4 = value;
	}

	public float GetSingle5()
	{
		return _single5;
	}

	private void SetSingle5(float value)
	{
		_single5 = value;
	}

	public float GetSingle6()
	{
		return _single6;
	}

	private void SetSingle6(float value)
	{
		_single6 = value;
	}

	public float GetSingle7()
	{
		return _single7;
	}

	private void SetSingle7(float value)
	{
		_single7 = value;
	}

	public float GetSingle8()
	{
		return _single8;
	}

	private void SetSingle8(float value)
	{
		_single8 = value;
	}

	public float GetSingle9()
	{
		return _single9;
	}

	private void SetSingle9(float value)
	{
		_single9 = value;
	}

	public float GetSingle10()
	{
		return _single10;
	}

	private void SetSingle10(float value)
	{
		_single10 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	private void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	private void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	private void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	private void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public ByteManager2 GetByteManager2()
	{
		return _byteManager2;
	}

	private void SetByteManager2(ByteManager2 byteManager2)
	{
		_byteManager2 = byteManager2;
	}

	public BoosterXOptionKind27 GetBoosterXOptionKind27()
	{
		return _boosterXOptionKind27;
	}

	private void SetBoosterXOptionKind27(BoosterXOptionKind27 boosterXOptionKind27)
	{
		_boosterXOptionKind27 = boosterXOptionKind27;
	}
}
