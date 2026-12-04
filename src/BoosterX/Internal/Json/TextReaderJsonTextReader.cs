using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

internal sealed class TextReaderJsonTextReader : JsonTextReader, IPathModel
{
	private readonly bool _isEnabled;

	private readonly TextReader _reader;

	private char[] _chars;

	private int _count;

	private int _count2;

	private int _count3;

	private int _count4;

	private bool _isEnabled2;

	private PositionRecord _positionRecord;

	private LengthRecord2 _lengthRecord2;

	private BoosterX.Core.IBoosterXService8<char> __value;

	public CharHandler CharHandler { get; set; }

	public BoosterX.Core.IBoosterXService8<char> _value
	{
		get
		{
			return __value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			__value = value;
		}
	}

	public TextReaderJsonTextReader(TextReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		_reader = reader;
		_count4 = 1;
		_isEnabled = GetType() == typeof(TextReaderJsonTextReader);
	}

	public override Task<bool> IsValidCancellationTokenAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.IsValidCancellationTokenAsync(cancellationToken);
		}
		return IsValidCancellationTokenAsyncCancellationToken(cancellationToken);
	}

	internal new Task<bool> IsValidCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		RunAction9();
		Task<bool> task;
		do
		{
			switch (_kind)
			{
			case Kind.PostValue:
				task = IsWhitespaceAsync(enabled: false, cancellationToken);
				if (!task.IsValidTask())
				{
					return ValidateAsync(task, cancellationToken);
				}
				break;
			case Kind.ObjectStart:
			case Kind.Object:
				return IsWhitespaceAsync2(cancellationToken);
			case Kind.Start:
			case Kind.Property:
			case Kind.ArrayStart:
			case Kind.Array:
			case Kind.ConstructorStart:
			case Kind.Constructor:
				return IsWhitespaceAsyncCancellationToken(cancellationToken);
			default:
				throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
			case Kind.Finished:
				return IsValidCancellationTokenAsync2(cancellationToken);
			}
		}
		while (!task.Result);
		return BooleanExtensions.Task2;
	}

	private async Task<bool> ValidateAsync(Task<bool> task, CancellationToken cancellationToken)
	{
		if (await task.ConfigureAwait(continueOnCapturedContext: false))
		{
			return true;
		}
		return await IsValidCancellationTokenAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<bool> IsWhitespaceAsync(bool enabled, CancellationToken cancellationToken)
	{
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			case '/':
				await UpdateAsync2(!enabled, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (!enabled)
				{
					return true;
				}
				continue;
			case '\n':
				RunAction14();
				continue;
			case '\0':
				if (_count == _count2)
				{
					if (await ResolveInt32Async(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
					{
						_kind = Kind.Finished;
						return false;
					}
				}
				else
				{
					_count2++;
				}
				continue;
			case '\t':
			case ' ':
				_count2++;
				continue;
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				continue;
			case ')':
				_count2++;
				ApplyJsonToken(JsonToken.EndConstructor);
				return true;
			case ',':
				_count2++;
				base.RunAction7();
				return false;
			case '}':
				_count2++;
				ApplyJsonToken(JsonToken.EndObject);
				return true;
			case ']':
				_count2++;
				ApplyJsonToken(JsonToken.EndArray);
				return true;
			}
			if (char.IsWhiteSpace(c))
			{
				_count2++;
				continue;
			}
			if (GetFlag2() && CalculateValue() == 0)
			{
				base.RunAction7();
				return false;
			}
			throw PathModel8.CreateJsonTextReader(this, "After parsing a value an unexpected character was encountered: {0}.".FormatText(CultureInfo.InvariantCulture, c));
		}
	}

	private new async Task<bool> IsValidCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		if (!(await ValidateAsyncInt32(0, flag: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			ApplyJsonToken(JsonToken.None);
			return false;
		}
		await IsWhitespaceAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (_isEnabled2)
		{
			ApplyJsonToken(JsonToken.None);
			return false;
		}
		if (_chars[_count2] != '/')
		{
			throw PathModel8.CreateJsonTextReader(this, "Additional text encountered after finished reading JSON content: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
		}
		await UpdateAsync2(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	private Task<int> ResolveInt32Async(bool enabled, CancellationToken cancellationToken)
	{
		return ResolveInt32AsyncBoolean(enabled, 0, cancellationToken);
	}

	private async Task<int> ResolveInt32AsyncBoolean(bool enabled, int count, CancellationToken cancellationToken)
	{
		if (_isEnabled2)
		{
			return 0;
		}
		RunAction5(enabled, count);
		int num = await _reader.ResolveInt32Async(_chars, _count, _chars.Length - _count - 1, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		_count += num;
		if (num == 0)
		{
			_isEnabled2 = true;
		}
		_chars[_count] = '\0';
		return num;
	}

	private async Task<bool> IsWhitespaceAsyncCancellationToken(CancellationToken cancellationToken)
	{
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			default:
				if (char.IsWhiteSpace(c))
				{
					_count2++;
					break;
				}
				if (!char.IsNumber(c) && c != '-' && c != '.')
				{
					throw ResolvePathModel8(c);
				}
				await ApplyJsonContractKindAsync((JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case '\t':
			case ' ':
				_count2++;
				break;
			case '\n':
				RunAction14();
				break;
			case '\0':
				if (_count == _count2)
				{
					if (await ResolveInt32Async(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
					{
						return false;
					}
				}
				else
				{
					_count2++;
				}
				break;
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case ')':
				_count2++;
				ApplyJsonToken(JsonToken.EndConstructor);
				return true;
			case ',':
				ApplyJsonToken(JsonToken.Undefined);
				return true;
			case '-':
				if (!(await ValidateAsyncInt32(1, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) || _chars[_count2 + 1] != 'I')
				{
					await ApplyJsonContractKindAsync((JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await LoadAsync3((JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				return true;
			case '/':
				await UpdateAsync2(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case '"':
			case '\'':
				await ApplyCharAsyncChar(c, (JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case 'N':
				await LoadAsyncJsonContractKind((JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case 'I':
				await LoadAsync2((JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case 'f':
				await ApplyCancellationTokenAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case ']':
				_count2++;
				ApplyJsonToken(JsonToken.EndArray);
				return true;
			case '[':
				_count2++;
				ApplyJsonToken(JsonToken.StartArray);
				return true;
			case 't':
				await ApplyCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			case 'n':
				if (await ValidateAsyncInt32(1, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
				{
					switch (_chars[_count2 + 1])
					{
					case 'u':
						await ApplyCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						break;
					default:
						throw ResolvePathModel8(_chars[_count2]);
					case 'e':
						await IsAlphanumericAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						break;
					}
					return true;
				}
				_count2++;
				throw GetPathModel8();
			case '{':
				_count2++;
				ApplyJsonToken(JsonToken.StartObject);
				return true;
			case 'u':
				await ApplyCancellationTokenAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			}
		}
	}

	private async Task ApplyCharAsync(char ch, CancellationToken cancellationToken)
	{
		int num = _count2;
		int count = _count2;
		int num2 = _count2;
		_positionRecord.Position = 0;
		while (true)
		{
			switch (_chars[num++])
			{
			case '\\':
				_count2 = num;
				if (await ValidateAsyncInt32(0, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
				{
					int count2 = num - 1;
					char c = _chars[num];
					num++;
					char c2;
					switch (c)
					{
					case '\\':
						c2 = '\\';
						goto IL_042d;
					case '"':
					case '\'':
					case '/':
						c2 = c;
						goto IL_042d;
					case 'f':
						c2 = '\f';
						goto IL_042d;
					case 'b':
						c2 = '\b';
						goto IL_042d;
					case 'r':
						c2 = '\r';
						goto IL_042d;
					case 't':
						c2 = '\t';
						goto IL_042d;
					case 'u':
						_count2 = num;
						c2 = await ResolveCharAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						if (StringUtils.IsValidChar2(c2))
						{
							c2 = '\ufffd';
						}
						else if (StringUtils.IsValidChar(c2))
						{
							bool flag;
							do
							{
								flag = false;
								if (await ValidateAsyncInt32(2, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) && _chars[_count2] == '\\' && _chars[_count2 + 1] == 'u')
								{
									char ch2 = c2;
									_count2 += 2;
									c2 = await ResolveCharAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
									if (!StringUtils.IsValidChar2(c2))
									{
										if (StringUtils.IsValidChar(c2))
										{
											ch2 = '\ufffd';
											flag = true;
										}
										else
										{
											ch2 = '\ufffd';
										}
									}
									RunAction3();
									ApplyChar6(ch2, num2, count2);
									num2 = _count2;
								}
								else
								{
									c2 = '\ufffd';
								}
							}
							while (flag);
						}
						num = _count2;
						goto IL_042d;
					case 'n':
						c2 = '\n';
						goto IL_042d;
					default:
						{
							_count2 = num;
							throw PathModel8.CreateJsonTextReader(this, "Bad JSON escape sequence: {0}.".FormatText(CultureInfo.InvariantCulture, "\\" + c));
						}
						IL_042d:
						RunAction3();
						ApplyChar6(c2, num2, count2);
						num2 = num;
						break;
					}
					break;
				}
				throw PathModel8.CreateJsonTextReader(this, "Unterminated string. Expected delimiter: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
			case '"':
			case '\'':
				if (_chars[num - 1] == ch)
				{
					RunAction10(num - 1, count, num2);
					return;
				}
				break;
			case '\n':
				_count2 = num - 1;
				RunAction14();
				num = _count2;
				break;
			case '\0':
				if (_count == num - 1)
				{
					num--;
					if (await ResolveInt32Async(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
					{
						_count2 = num;
						throw PathModel8.CreateJsonTextReader(this, "Unterminated string. Expected delimiter: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
					}
				}
				break;
			case '\r':
				_count2 = num - 1;
				await UpdateAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				num = _count2;
				break;
			}
		}
	}

	private Task UpdateAsync(bool enabled, CancellationToken cancellationToken)
	{
		_count2++;
		Task<bool> task = ValidateAsyncInt32(1, enabled, cancellationToken);
		if (task.IsValidTask())
		{
			RunActionBoolean(task.Result);
			return BooleanExtensions._task;
		}
		return UpdateAsyncBoolean(task);
	}

	private async Task UpdateAsyncBoolean(Task<bool> task)
	{
		RunActionBoolean(await task.ConfigureAwait(continueOnCapturedContext: false));
	}

	private async Task<char> ResolveCharAsync(CancellationToken cancellationToken)
	{
		return ResolveChar(await ValidateAsyncInt32(4, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	private Task<bool> ValidateAsyncInt32(int value, bool flag, CancellationToken cancellationToken)
	{
		if (_count2 + value < _count)
		{
			return BooleanExtensions.Task2;
		}
		if (_isEnabled2)
		{
			return BooleanExtensions.Task;
		}
		return ValidateAsync2(value, flag, cancellationToken);
	}

	private async Task<bool> ValidateAsync2(int value, bool flag, CancellationToken cancellationToken)
	{
		int num = _count2 + value - _count + 1;
		do
		{
			int num2 = await ResolveInt32AsyncBoolean(flag, num, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num2 != 0)
			{
				num -= num2;
				continue;
			}
			return false;
		}
		while (num > 0);
		return true;
	}

	private async Task<bool> IsWhitespaceAsync2(CancellationToken cancellationToken)
	{
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			default:
				if (char.IsWhiteSpace(c))
				{
					_count2++;
					break;
				}
				return await IsValidCancellationTokenAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			case '\t':
			case ' ':
				_count2++;
				break;
			case '\n':
				RunAction14();
				break;
			case '\0':
				if (_count == _count2)
				{
					if (await ResolveInt32Async(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
					{
						return false;
					}
				}
				else
				{
					_count2++;
				}
				break;
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case '}':
				ApplyJsonToken(JsonToken.EndObject);
				_count2++;
				return true;
			case '/':
				await UpdateAsync2(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return true;
			}
		}
	}

	private async Task UpdateAsync2(bool enabled, CancellationToken cancellationToken)
	{
		_count2++;
		if (!(await ValidateAsyncInt32(1, flag: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing comment.");
		}
		bool flag;
		if (_chars[_count2] == '*')
		{
			flag = false;
		}
		else
		{
			if (_chars[_count2] != '/')
			{
				throw PathModel8.CreateJsonTextReader(this, "Error parsing comment. Expected: *, got {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			flag = true;
		}
		_count2++;
		int count = _count2;
		while (true)
		{
			switch (_chars[_count2])
			{
			default:
				_count2++;
				break;
			case '*':
				_count2++;
				if (!flag && await ValidateAsyncInt32(0, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) && _chars[_count2] == '/')
				{
					RunAction17(enabled, count, _count2 - 1);
					_count2++;
					return;
				}
				break;
			case '\n':
				if (!flag)
				{
					RunAction14();
					break;
				}
				RunAction17(enabled, count, _count2);
				return;
			case '\0':
				if (_count == _count2)
				{
					if (await ResolveInt32Async(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
					{
						if (!flag)
						{
							throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing comment.");
						}
						RunAction17(enabled, count, _count2);
						return;
					}
				}
				else
				{
					_count2++;
				}
				break;
			case '\r':
				if (flag)
				{
					RunAction17(enabled, count, _count2);
					return;
				}
				await UpdateAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			}
		}
	}

	private async Task IsWhitespaceAsync3(CancellationToken cancellationToken)
	{
		while (true)
		{
			char c = _chars[_count2];
			if (c == '\0')
			{
				if (_count != _count2)
				{
					_count2++;
				}
				else if (await ResolveInt32Async(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
				{
					break;
				}
			}
			else if (c != '\n')
			{
				if (c != '\r')
				{
					if (c != ' ' && !char.IsWhiteSpace(c))
					{
						break;
					}
					_count2++;
				}
				else
				{
					await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else
			{
				RunAction14();
			}
		}
	}

	private async Task ApplyCharAsyncChar(char ch, JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		_count2++;
		RunAction4();
		await ApplyCharAsync(ch, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ApplyChar3(ch, jsonContractKind);
	}

	private async Task<bool> ValidateAsyncString(string value, CancellationToken cancellationToken)
	{
		return ValidateBoolean(await ValidateAsyncInt32(value.Length - 1, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), value);
	}

	private async Task<bool> ValidateAsync3(string value, CancellationToken cancellationToken)
	{
		if (!(await ValidateAsyncString(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		if (!(await ValidateAsyncInt32(0, flag: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return true;
		}
		return IsWhitespace8(_chars[_count2]) || _chars[_count2] == '\0';
	}

	private async Task UpdateAsyncString(string value, JsonToken jsonToken, object obj2, CancellationToken cancellationToken)
	{
		if (!(await ValidateAsync3(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(this, "Error parsing " + jsonToken.ToString().ToLowerInvariant() + " value.");
		}
		ApplyJsonToken2(jsonToken, obj2);
	}

	private new Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		return UpdateAsyncString(JsonConvert.Name, JsonToken.Boolean, true, cancellationToken);
	}

	private new Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		return UpdateAsyncString(JsonConvert.Name2, JsonToken.Boolean, false, cancellationToken);
	}

	private Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		return UpdateAsyncString(JsonConvert.Name3, JsonToken.Null, null, cancellationToken);
	}

	private async Task IsAlphanumericAsync(CancellationToken cancellationToken)
	{
		if (!(await ValidateAsync3("new", cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(this, "Unexpected content while parsing JSON.");
		}
		await IsWhitespaceAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		int count = _count2;
		int count2;
		while (true)
		{
			char c = _chars[_count2];
			if (c != 0)
			{
				if (!char.IsLetterOrDigit(c))
				{
					switch (c)
					{
					case '\r':
						count2 = _count2;
						await UpdateAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						break;
					case '\n':
						count2 = _count2;
						RunAction14();
						break;
					default:
						if (char.IsWhiteSpace(c))
						{
							count2 = _count2;
							_count2++;
							break;
						}
						if (c == '(')
						{
							count2 = _count2;
							break;
						}
						throw PathModel8.CreateJsonTextReader(this, "Unexpected character while parsing constructor: {0}.".FormatText(CultureInfo.InvariantCulture, c));
					}
					break;
				}
				_count2++;
			}
			else
			{
				if (_count != _count2)
				{
					count2 = _count2;
					_count2++;
					break;
				}
				if (await ResolveInt32Async(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
				{
					throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing constructor.");
				}
			}
		}
		_lengthRecord2 = new LengthRecord2(_chars, count, count2 - count);
		string target = _lengthRecord2.ToString();
		await IsWhitespaceAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (_chars[_count2] != '(')
		{
			throw PathModel8.CreateJsonTextReader(this, "Unexpected character while parsing constructor: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
		}
		_count2++;
		RunAction12();
		ApplyJsonToken2(JsonToken.StartConstructor, target);
	}

	private async Task<object> LoadAsyncJsonContractKind(JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		return Compute7(jsonContractKind, await ValidateAsync3(JsonConvert.Name7, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	private async Task<object> LoadAsync2(JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		return Compute5(jsonContractKind, await ValidateAsync3(JsonConvert.Name5, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	private async Task<object> LoadAsync3(JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		return Compute3(jsonContractKind, await ValidateAsync3(JsonConvert.Name6, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	private async Task ApplyJsonContractKindAsync(JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		RunAction4();
		char ch = _chars[_count2];
		int count = _count2;
		await ApplyCancellationTokenAsync4(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		IsDigitsOnly(jsonContractKind, ch, count);
	}

	private Task ApplyCancellationTokenAsync3(CancellationToken cancellationToken)
	{
		return UpdateAsyncString(JsonConvert.Name4, JsonToken.Undefined, null, cancellationToken);
	}

	private async Task<bool> IsValidCancellationTokenAsync3(CancellationToken cancellationToken)
	{
		char c = _chars[_count2];
		char c2;
		if (c != '"' && c != '\'')
		{
			if (!IsAlphanumeric(c))
			{
				throw PathModel8.CreateJsonTextReader(this, "Invalid property identifier character: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			c2 = '\0';
			RunAction4();
			await ApplyCancellationTokenAsync5(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			_count2++;
			c2 = c;
			RunAction4();
			await ApplyCharAsync(c2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		string target = ((CharHandler == null) ? _lengthRecord2.ToString() : (CharHandler.FormatText(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length) ?? _lengthRecord2.ToString()));
		await IsWhitespaceAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (_chars[_count2] != ':')
		{
			throw PathModel8.CreateJsonTextReader(this, "Invalid character after parsing property name. Expected ':' but got: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
		}
		_count2++;
		ApplyJsonToken2(JsonToken.PropertyName, target);
		_currentChar = c2;
		RunAction12();
		return true;
	}

	private async Task ApplyCancellationTokenAsync4(CancellationToken cancellationToken)
	{
		int num = _count2;
		while (true)
		{
			char c = _chars[num];
			if (c != 0)
			{
				if (IsWhitespaceChar(c, num))
				{
					break;
				}
				num++;
			}
			else
			{
				_count2 = num;
				if (_count != num || await ResolveInt32Async(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
				{
					break;
				}
			}
		}
	}

	private async Task ApplyCancellationTokenAsync5(CancellationToken cancellationToken)
	{
		int count = _count2;
		while (true)
		{
			char c = _chars[_count2];
			if (c != 0)
			{
				if (IsWhitespace5(c, count))
				{
					break;
				}
				continue;
			}
			if (_count == _count2)
			{
				if (await ResolveInt32Async(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
				{
					throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing unquoted property name.");
				}
				continue;
			}
			_lengthRecord2 = new LengthRecord2(_chars, count, _count2 - count);
			break;
		}
	}

	private async Task<bool> IsValidCancellationTokenAsync4(CancellationToken cancellationToken)
	{
		if (_count == _count2)
		{
			if (await ResolveInt32Async(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
			{
				_isEnabled2 = true;
				return true;
			}
		}
		else
		{
			_count2++;
		}
		return false;
	}

	private async Task ApplyCancellationTokenAsync6(CancellationToken cancellationToken)
	{
		if (await ValidateAsyncInt32(1, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			if (_chars[_count2 + 1] != 'u')
			{
				_count2 += 2;
				throw ResolvePathModel8(_chars[_count2 - 1]);
			}
			await ApplyCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		_count2 = _count;
		throw GetPathModel8();
	}

	private async Task ApplyCancellationTokenAsync7(CancellationToken cancellationToken)
	{
		if (await ValidateAsyncInt32(0, flag: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			await IsWhitespaceAsync3(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (_isEnabled2)
			{
				ApplyJsonToken(JsonToken.None);
				return;
			}
			if (_chars[_count2] != '/')
			{
				throw PathModel8.CreateJsonTextReader(this, "Additional text encountered after finished reading JSON content: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			await UpdateAsync2(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		ApplyJsonToken(JsonToken.None);
	}

	private async Task<object> IsWhitespaceAsyncJsonContractKind(JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		RunAction9();
		switch (_kind)
		{
		case Kind.PostValue:
			if (await IsWhitespaceAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				return null;
			}
			break;
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			await ApplyCancellationTokenAsync7(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			break;
		}
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			case '\n':
				RunAction14();
				break;
			case '\0':
				if (!(await IsValidCancellationTokenAsync4(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
				{
					break;
				}
				ApplyJsonToken3(JsonToken.None, null, flag2: false);
				return null;
			case '\t':
			case ' ':
				_count2++;
				break;
			case ',':
				RunAction6();
				break;
			case '/':
				await UpdateAsync2(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			default:
				_count2++;
				if (char.IsWhiteSpace(c))
				{
					break;
				}
				throw ResolvePathModel8(c);
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case 'I':
				return await LoadAsync2(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			case '"':
			case '\'':
				await ApplyCharAsyncChar(c, jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return Compute(jsonContractKind);
			case '-':
				if (await ValidateAsyncInt32(1, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) && _chars[_count2 + 1] == 'I')
				{
					return Compute2(jsonContractKind);
				}
				await ApplyJsonContractKindAsync(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return Value;
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				if (jsonContractKind != (JsonContractKind)4)
				{
					_count2++;
					throw ResolvePathModel8(c);
				}
				await ApplyJsonContractKindAsync((JsonContractKind)4, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return Value;
			case ']':
				_count2++;
				if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
				{
					throw ResolvePathModel8(c);
				}
				ApplyJsonToken(JsonToken.EndArray);
				return null;
			case 'N':
				return await LoadAsyncJsonContractKind(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			case 'n':
				await ApplyCancellationTokenAsync6(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			case 'f':
			case 't':
			{
				if (jsonContractKind != (JsonContractKind)4)
				{
					_count2++;
					throw ResolvePathModel8(c);
				}
				string text = ((c == 't') ? JsonConvert.Name : JsonConvert.Name2);
				if (!(await ValidateAsync3(text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
				{
					throw ResolvePathModel8(_chars[_count2]);
				}
				ApplyJsonToken2(JsonToken.String, text);
				return text;
			}
			}
		}
	}

	private async Task<object> IsWhitespaceAsync4(JsonContractKind jsonContractKind, CancellationToken cancellationToken)
	{
		RunAction9();
		switch (_kind)
		{
		case Kind.PostValue:
			if (await IsWhitespaceAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				return null;
			}
			break;
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			await ApplyCancellationTokenAsync7(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			break;
		}
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			default:
				_count2++;
				if (!char.IsWhiteSpace(c))
				{
					throw ResolvePathModel8(c);
				}
				break;
			case ',':
				RunAction6();
				break;
			case '/':
				await UpdateAsync2(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case '\t':
			case ' ':
				_count2++;
				break;
			case '\n':
				RunAction14();
				break;
			case '\0':
				if (await IsValidCancellationTokenAsync4(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
				{
					ApplyJsonToken3(JsonToken.None, null, flag2: false);
					return null;
				}
				break;
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case '"':
			case '\'':
				await ApplyCharAsyncChar(c, jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return ComputeJsonContractKind(jsonContractKind);
			case '-':
				if (await ValidateAsyncInt32(1, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) && _chars[_count2 + 1] == 'I')
				{
					return await LoadAsync3(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				await ApplyJsonContractKindAsync(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return Value;
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				await ApplyJsonContractKindAsync(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return Value;
			case 'N':
				return await LoadAsyncJsonContractKind(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			case 'I':
				return await LoadAsync2(jsonContractKind, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			case 'n':
				await ApplyCancellationTokenAsync6(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			case ']':
				_count2++;
				if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
				{
					throw ResolvePathModel8(c);
				}
				ApplyJsonToken(JsonToken.EndArray);
				return null;
			}
		}
	}

	public override Task<bool?> ResolveNullableAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ResolveNullableAsync(cancellationToken);
		}
		return IsWhitespaceAsync5(cancellationToken);
	}

	internal async Task<bool?> IsWhitespaceAsync5(CancellationToken cancellationToken)
	{
		RunAction9();
		switch (_kind)
		{
		case Kind.PostValue:
			if (await IsWhitespaceAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				return null;
			}
			break;
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			await ApplyCancellationTokenAsync7(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			break;
		}
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			default:
				_count2++;
				if (!char.IsWhiteSpace(c))
				{
					throw ResolvePathModel8(c);
				}
				break;
			case ',':
				RunAction6();
				break;
			case '/':
				await UpdateAsync2(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case '\t':
			case ' ':
				_count2++;
				break;
			case '\n':
				RunAction14();
				break;
			case '\0':
				if (await IsValidCancellationTokenAsync4(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
				{
					ApplyJsonToken3(JsonToken.None, null, flag2: false);
					return null;
				}
				break;
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case '"':
			case '\'':
				await ApplyCharAsyncChar(c, (JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return ResolveBoolean(_lengthRecord2.ToString());
			case '-':
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			{
				await ApplyJsonContractKindAsync((JsonContractKind)0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				bool flag2 = ((!(Value is BigInteger bigInteger)) ? Convert.ToBoolean(Value, CultureInfo.InvariantCulture) : (bigInteger != 0L));
				ApplyJsonToken3(JsonToken.Boolean, flag2, flag2: false);
				return flag2;
			}
			case ']':
				_count2++;
				if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
				{
					throw ResolvePathModel8(c);
				}
				ApplyJsonToken(JsonToken.EndArray);
				return null;
			case 'f':
			case 't':
			{
				bool flag = c == 't';
				if (!(await ValidateAsync3(flag ? JsonConvert.Name : JsonConvert.Name2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
				{
					throw ResolvePathModel8(_chars[_count2]);
				}
				ApplyJsonToken2(JsonToken.Boolean, flag);
				return flag;
			}
			case 'n':
				await ApplyCancellationTokenAsync6(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			}
		}
	}

	public override Task<byte[]> LoadAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.LoadAsync(cancellationToken);
		}
		return IsWhitespaceAsync6(cancellationToken);
	}

	internal async Task<byte[]> IsWhitespaceAsync6(CancellationToken cancellationToken)
	{
		RunAction9();
		bool flag = false;
		switch (_kind)
		{
		case Kind.PostValue:
			if (await IsWhitespaceAsync(enabled: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				return null;
			}
			break;
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			await ApplyCancellationTokenAsync7(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			break;
		}
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			case '\n':
				RunAction14();
				break;
			case '\0':
				if (!(await IsValidCancellationTokenAsync4(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
				{
					break;
				}
				ApplyJsonToken3(JsonToken.None, null, flag2: false);
				return null;
			case '\t':
			case ' ':
				_count2++;
				break;
			case '/':
				await UpdateAsync2(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case ',':
				RunAction6();
				break;
			default:
				_count2++;
				if (char.IsWhiteSpace(c))
				{
					break;
				}
				throw ResolvePathModel8(c);
			case '{':
				_count2++;
				ApplyJsonToken(JsonToken.StartObject);
				await ApplyCancellationTokenAsync8(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				flag = true;
				break;
			case '\r':
				await UpdateAsync(enabled: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case '"':
			case '\'':
			{
				await ApplyCharAsyncChar(c, (JsonContractKind)3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				byte[] array = (byte[])Value;
				if (flag)
				{
					await base.ApplyCancellationTokenAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (GetJsonToken() != JsonToken.EndObject)
					{
						throw PathModel8.CreateJsonTextReader(this, "Error reading bytes. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, GetJsonToken()));
					}
					ApplyJsonToken3(JsonToken.Bytes, array, flag2: false);
				}
				return array;
			}
			case '[':
				_count2++;
				ApplyJsonToken(JsonToken.StartArray);
				return await LoadAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			case 'n':
				await ApplyCancellationTokenAsync6(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			case ']':
				_count2++;
				if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
				{
					throw ResolvePathModel8(c);
				}
				ApplyJsonToken(JsonToken.EndArray);
				return null;
			}
		}
	}

	private async Task ApplyCancellationTokenAsync8(CancellationToken cancellationToken)
	{
		await base.ApplyCancellationTokenAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (Value != null && Value.ToString() == "$type")
		{
			await base.ApplyCancellationTokenAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (Value != null && Value.ToString().StartsWith("System.Byte[]", StringComparison.Ordinal))
			{
				await base.ApplyCancellationTokenAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (Value.ToString() == "$value")
				{
					return;
				}
			}
		}
		throw PathModel8.CreateJsonTextReader(this, "Error reading bytes. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, JsonToken.StartObject));
	}

	public override Task<DateTime?> ResolveNullableAsync2(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ResolveNullableAsync2(cancellationToken);
		}
		return ResolveNullableAsyncCancellationToken(cancellationToken);
	}

	internal async Task<DateTime?> ResolveNullableAsyncCancellationToken(CancellationToken cancellationToken)
	{
		return (DateTime?)(await IsWhitespaceAsyncJsonContractKind((JsonContractKind)6, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public override Task<DateTimeOffset?> ResolveNullableAsync3(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ResolveNullableAsync3(cancellationToken);
		}
		return ResolveNullableAsync7(cancellationToken);
	}

	internal async Task<DateTimeOffset?> ResolveNullableAsync7(CancellationToken cancellationToken)
	{
		return (DateTimeOffset?)(await IsWhitespaceAsyncJsonContractKind((JsonContractKind)7, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public override Task<decimal?> ResolveNullableAsync4(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ResolveNullableAsync4(cancellationToken);
		}
		return ResolveNullableAsync8(cancellationToken);
	}

	internal async Task<decimal?> ResolveNullableAsync8(CancellationToken cancellationToken)
	{
		return (decimal?)(await IsWhitespaceAsync4((JsonContractKind)5, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public override Task<double?> ResolveNullableAsync5(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ResolveNullableAsync5(cancellationToken);
		}
		return ResolveNullableAsync9(cancellationToken);
	}

	internal async Task<double?> ResolveNullableAsync9(CancellationToken cancellationToken)
	{
		return (double?)(await IsWhitespaceAsync4((JsonContractKind)8, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public override Task<int?> ResolveNullableAsync6(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ResolveNullableAsync6(cancellationToken);
		}
		return ResolveNullableAsync10(cancellationToken);
	}

	internal async Task<int?> ResolveNullableAsync10(CancellationToken cancellationToken)
	{
		return (int?)(await IsWhitespaceAsync4((JsonContractKind)1, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public override Task<string> FormatTextAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.FormatTextAsync(cancellationToken);
		}
		return FormatTextAsyncCancellationToken(cancellationToken);
	}

	internal async Task<string> FormatTextAsyncCancellationToken(CancellationToken cancellationToken)
	{
		return (string)(await IsWhitespaceAsyncJsonContractKind((JsonContractKind)4, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	private new void RunAction3()
	{
		if (_positionRecord.Validate())
		{
			_positionRecord = new PositionRecord(__value, 1024);
		}
	}

	private new void RunActionBoolean(bool enabled)
	{
		if (enabled && _chars[_count2] == '\n')
		{
			_count2++;
		}
		RunActionInt32(_count2);
	}

	private void RunActionInt32(int value)
	{
		_count4++;
		_count3 = value;
	}

	private void ApplyChar2(char ch, JsonContractKind jsonContractKind)
	{
		_count2++;
		RunAction4();
		ApplyChar5(ch);
		ApplyChar3(ch, jsonContractKind);
	}

	private void ApplyChar3(char ch, JsonContractKind jsonContractKind)
	{
		base.RunActionBoolean(enabled: true);
		switch (jsonContractKind)
		{
		case (JsonContractKind)3:
		{
			Guid id;
			byte[] target2 = ((_lengthRecord2.Length == 0) ? CollectionHelper.GetValue<byte>() : ((_lengthRecord2.Length != 36 || !JToken.TryGetValue2(_lengthRecord2.ToString(), out id)) ? Convert.FromBase64CharArray(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length) : id.ToByteArray()));
			ApplyJsonToken3(JsonToken.Bytes, target2, flag2: false);
			return;
		}
		case (JsonContractKind)4:
		{
			string target = _lengthRecord2.ToString();
			ApplyJsonToken3(JsonToken.String, target, flag2: false);
			_currentChar = ch;
			return;
		}
		case (JsonContractKind)1:
		case (JsonContractKind)5:
		case (JsonContractKind)9:
			return;
		}
		if (_jsonTextReaderKind3 != 0)
		{
			DateTimeOffset timestamp2;
			if (jsonContractKind switch
			{
				(JsonContractKind)6 => 1,
				(JsonContractKind)7 => 2,
				_ => (int)_jsonTextReaderKind3,
			} == 1)
			{
				if (DateTimeExtensions2.IsDigitsOnly(_lengthRecord2, GetJsonTextReaderKind2(), GetText2(), base.CultureInfo, out var timestamp))
				{
					ApplyJsonToken3(JsonToken.Date, timestamp, flag2: false);
					return;
				}
			}
			else if (DateTimeExtensions2.IsDigitsOnlyLengthRecord2(_lengthRecord2, GetText2(), base.CultureInfo, out timestamp2))
			{
				ApplyJsonToken3(JsonToken.Date, timestamp2, flag2: false);
				return;
			}
		}
		ApplyJsonToken3(JsonToken.String, _lengthRecord2.ToString(), flag2: false);
		_currentChar = ch;
	}

	private static void ApplyChar4(char[] chars, int count, char[] chars2, int count3, int count4)
	{
		Buffer.BlockCopy(chars, count * 2, chars2, count3 * 2, count4 * 2);
	}

	private new void RunAction4()
	{
		int num = _chars.Length;
		if ((double)(num - _count2) <= (double)num * 0.1 || num >= 1073741823)
		{
			int num2 = _count - _count2;
			if (num2 > 0)
			{
				ApplyChar4(_chars, _count2, _chars, 0, num2);
			}
			_count3 -= _count2;
			_count2 = 0;
			_count = num2;
			_chars[_count] = '\0';
		}
	}

	private int CalculateValueBoolean(bool enabled)
	{
		return CalculateValue4(enabled, 0);
	}

	private void RunAction5(bool enabled, int count)
	{
		if (_count + count < _chars.Length - 1)
		{
			return;
		}
		if (enabled)
		{
			int num = _chars.Length * 2;
			int count2 = Math.Max((num < 0) ? int.MaxValue : num, _count + count + 1);
			char[] array = CharHelper.ResolveChar(__value, count2);
			ApplyChar4(_chars, 0, array, 0, _chars.Length);
			CharHelper.ApplyBoosterXService8(__value, _chars);
			_chars = array;
			return;
		}
		int num2 = _count - _count2;
		if (num2 + count + 1 >= _chars.Length)
		{
			char[] array2 = CharHelper.ResolveChar(__value, num2 + count + 1);
			if (num2 > 0)
			{
				ApplyChar4(_chars, _count2, array2, 0, num2);
			}
			CharHelper.ApplyBoosterXService8(__value, _chars);
			_chars = array2;
		}
		else if (num2 > 0)
		{
			ApplyChar4(_chars, _count2, _chars, 0, num2);
		}
		_count3 -= _count2;
		_count2 = 0;
		_count = num2;
	}

	private int CalculateValue4(bool enabled, int count)
	{
		if (_isEnabled2)
		{
			return 0;
		}
		RunAction5(enabled, count);
		int count2 = _chars.Length - _count - 1;
		int num = _reader.Read(_chars, _count, count2);
		_count += num;
		if (num == 0)
		{
			_isEnabled2 = true;
		}
		_chars[_count] = '\0';
		return num;
	}

	private bool ValidateInt32(int value, bool flag)
	{
		if (_count2 + value >= _count)
		{
			return Validate3(value, flag);
		}
		return true;
	}

	private bool Validate3(int value, bool flag)
	{
		if (_isEnabled2)
		{
			return false;
		}
		int num = _count2 + value - _count + 1;
		int num2 = 0;
		do
		{
			int num3 = CalculateValue4(flag, num - num2);
			if (num3 == 0)
			{
				break;
			}
			num2 += num3;
		}
		while (num2 < num);
		if (num2 < num)
		{
			return false;
		}
		return true;
	}

	public override bool Validate()
	{
		RunAction9();
		do
		{
			switch (_kind)
			{
			case Kind.PostValue:
				break;
			case Kind.ObjectStart:
			case Kind.Object:
				return IsWhitespace4();
			case Kind.Start:
			case Kind.Property:
			case Kind.ArrayStart:
			case Kind.Array:
			case Kind.ConstructorStart:
			case Kind.Constructor:
				return IsWhitespace6();
			default:
				throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
			case Kind.Finished:
				if (ValidateInt32(0, flag: false))
				{
					IsWhitespace7();
					if (_isEnabled2)
					{
						ApplyJsonToken(JsonToken.None);
						return false;
					}
					if (_chars[_count2] == '/')
					{
						RunAction16(enabled: true);
						return true;
					}
					throw PathModel8.CreateJsonTextReader(this, "Additional text encountered after finished reading JSON content: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
				}
				ApplyJsonToken(JsonToken.None);
				return false;
			}
		}
		while (!IsWhitespaceBoolean(enabled: false));
		return true;
	}

	public override int? GetInt32()
	{
		return (int?)IsWhitespace3((JsonContractKind)1);
	}

	public override DateTime? GetDateTime()
	{
		return (DateTime?)IsWhitespaceJsonContractKind((JsonContractKind)6);
	}

	public override string GetText()
	{
		return (string)IsWhitespaceJsonContractKind((JsonContractKind)4);
	}

	public override byte[] IsWhitespace()
	{
		RunAction9();
		bool flag = false;
		switch (_kind)
		{
		case Kind.PostValue:
			if (IsWhitespaceBoolean(enabled: true))
			{
				return null;
			}
			goto case Kind.Start;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			while (true)
			{
				char c = _chars[_count2];
				switch (c)
				{
				case '/':
					RunAction16(enabled: false);
					break;
				case ',':
					RunAction6();
					break;
				default:
					_count2++;
					if (!char.IsWhiteSpace(c))
					{
						throw ResolvePathModel8(c);
					}
					break;
				case '{':
					_count2++;
					ApplyJsonToken(JsonToken.StartObject);
					base.RunAction4();
					flag = true;
					break;
				case '\n':
					RunAction14();
					break;
				case '\r':
					RunAction15(enabled: false);
					break;
				case '\0':
					if (Validate4())
					{
						ApplyJsonToken3(JsonToken.None, null, flag2: false);
						return null;
					}
					break;
				case '\t':
				case ' ':
					_count2++;
					break;
				case '"':
				case '\'':
				{
					ApplyChar2(c, (JsonContractKind)3);
					byte[] array = (byte[])Value;
					if (flag)
					{
						base.RunAction3();
						if (GetJsonToken() != JsonToken.EndObject)
						{
							throw PathModel8.CreateJsonTextReader(this, "Error reading bytes. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, GetJsonToken()));
						}
						ApplyJsonToken3(JsonToken.Bytes, array, flag2: false);
					}
					return array;
				}
				case '[':
					_count2++;
					ApplyJsonToken(JsonToken.StartArray);
					return GetByte();
				case 'n':
					RunAction7();
					return null;
				case ']':
					_count2++;
					if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
					{
						throw ResolvePathModel8(c);
					}
					ApplyJsonToken(JsonToken.EndArray);
					return null;
				}
			}
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			RunAction8();
			return null;
		}
	}

	private object IsWhitespaceJsonContractKind(JsonContractKind jsonContractKind)
	{
		RunAction9();
		switch (_kind)
		{
		case Kind.PostValue:
			if (IsWhitespaceBoolean(enabled: true))
			{
				return null;
			}
			goto case Kind.Start;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			while (true)
			{
				char c = _chars[_count2];
				switch (c)
				{
				default:
					_count2++;
					if (!char.IsWhiteSpace(c))
					{
						throw ResolvePathModel8(c);
					}
					break;
				case '\n':
					RunAction14();
					break;
				case '\r':
					RunAction15(enabled: false);
					break;
				case '\0':
					if (Validate4())
					{
						ApplyJsonToken3(JsonToken.None, null, flag2: false);
						return null;
					}
					break;
				case '\t':
				case ' ':
					_count2++;
					break;
				case ',':
					RunAction6();
					break;
				case '/':
					RunAction16(enabled: false);
					break;
				case 'I':
					return Compute4(jsonContractKind);
				case '"':
				case '\'':
					ApplyChar2(c, jsonContractKind);
					return Compute(jsonContractKind);
				case '-':
					if (ValidateInt32(1, flag: true) && _chars[_count2 + 1] == 'I')
					{
						return Compute2(jsonContractKind);
					}
					ApplyJsonContractKind(jsonContractKind);
					return Value;
				case '.':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					if (jsonContractKind != (JsonContractKind)4)
					{
						_count2++;
						throw ResolvePathModel8(c);
					}
					ApplyJsonContractKind((JsonContractKind)4);
					return Value;
				case ']':
					_count2++;
					if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
					{
						throw ResolvePathModel8(c);
					}
					ApplyJsonToken(JsonToken.EndArray);
					return null;
				case 'N':
					return Compute6(jsonContractKind);
				case 'n':
					RunAction7();
					return null;
				case 'f':
				case 't':
				{
					if (jsonContractKind != (JsonContractKind)4)
					{
						_count2++;
						throw ResolvePathModel8(c);
					}
					string text = ((c == 't') ? JsonConvert.Name : JsonConvert.Name2);
					if (!Validate6(text))
					{
						throw ResolvePathModel8(_chars[_count2]);
					}
					ApplyJsonToken2(JsonToken.String, text);
					return text;
				}
				}
			}
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			RunAction8();
			return null;
		}
	}

	private object Compute(JsonContractKind jsonContractKind)
	{
		switch (jsonContractKind)
		{
		case (JsonContractKind)3:
		case (JsonContractKind)4:
			return Value;
		default:
			throw new ArgumentOutOfRangeException("readType");
		case (JsonContractKind)6:
			if (Value is DateTime dateTime)
			{
				return dateTime;
			}
			return ResolveDateTime((string)Value);
		case (JsonContractKind)7:
			if (Value is DateTimeOffset dateTimeOffset)
			{
				return dateTimeOffset;
			}
			return ResolveDateTimeOffset((string)Value);
		}
	}

	private PathModel8 ResolvePathModel8(char ch)
	{
		return PathModel8.CreateJsonTextReader(this, "Unexpected character encountered while parsing value: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
	}

	public override bool? IsWhitespace2()
	{
		RunAction9();
		switch (_kind)
		{
		case Kind.PostValue:
			if (IsWhitespaceBoolean(enabled: true))
			{
				return null;
			}
			goto case Kind.Start;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			while (true)
			{
				char c = _chars[_count2];
				switch (c)
				{
				default:
					_count2++;
					if (!char.IsWhiteSpace(c))
					{
						throw ResolvePathModel8(c);
					}
					break;
				case ',':
					RunAction6();
					break;
				case '/':
					RunAction16(enabled: false);
					break;
				case '\t':
				case ' ':
					_count2++;
					break;
				case '\n':
					RunAction14();
					break;
				case '\r':
					RunAction15(enabled: false);
					break;
				case '\0':
					if (Validate4())
					{
						ApplyJsonToken3(JsonToken.None, null, flag2: false);
						return null;
					}
					break;
				case '"':
				case '\'':
					ApplyChar2(c, (JsonContractKind)0);
					return ResolveBoolean(_lengthRecord2.ToString());
				case '-':
				case '.':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				{
					ApplyJsonContractKind((JsonContractKind)0);
					bool flag2 = ((!(Value is BigInteger bigInteger)) ? Convert.ToBoolean(Value, CultureInfo.InvariantCulture) : (bigInteger != 0L));
					ApplyJsonToken3(JsonToken.Boolean, flag2, flag2: false);
					return flag2;
				}
				case ']':
					_count2++;
					if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
					{
						throw ResolvePathModel8(c);
					}
					ApplyJsonToken(JsonToken.EndArray);
					return null;
				case 'f':
				case 't':
				{
					bool flag;
					string value = ((flag = c == 't') ? JsonConvert.Name : JsonConvert.Name2);
					if (!Validate6(value))
					{
						throw ResolvePathModel8(_chars[_count2]);
					}
					ApplyJsonToken2(JsonToken.Boolean, Int64Helper.Compute(flag));
					return flag;
				}
				case 'n':
					RunAction7();
					return null;
				}
			}
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			RunAction8();
			return null;
		}
	}

	private void RunAction6()
	{
		_count2++;
		if (_kind != Kind.PostValue)
		{
			ApplyJsonToken(JsonToken.Undefined);
			PathModel8 pathModel = ResolvePathModel8(',');
			_count2--;
			throw pathModel;
		}
		base.RunAction7();
	}

	private object IsWhitespace3(JsonContractKind jsonContractKind)
	{
		RunAction9();
		switch (_kind)
		{
		case Kind.PostValue:
			if (IsWhitespaceBoolean(enabled: true))
			{
				return null;
			}
			goto case Kind.Start;
		case Kind.Start:
		case Kind.Property:
		case Kind.ArrayStart:
		case Kind.Array:
		case Kind.ConstructorStart:
		case Kind.Constructor:
			while (true)
			{
				char c = _chars[_count2];
				switch (c)
				{
				default:
					_count2++;
					if (!char.IsWhiteSpace(c))
					{
						throw ResolvePathModel8(c);
					}
					break;
				case ',':
					RunAction6();
					break;
				case '/':
					RunAction16(enabled: false);
					break;
				case '\t':
				case ' ':
					_count2++;
					break;
				case '\n':
					RunAction14();
					break;
				case '\r':
					RunAction15(enabled: false);
					break;
				case '\0':
					if (Validate4())
					{
						ApplyJsonToken3(JsonToken.None, null, flag2: false);
						return null;
					}
					break;
				case '"':
				case '\'':
					ApplyChar2(c, jsonContractKind);
					return ComputeJsonContractKind(jsonContractKind);
				case '-':
					if (ValidateInt32(1, flag: true) && _chars[_count2 + 1] == 'I')
					{
						return Compute2(jsonContractKind);
					}
					ApplyJsonContractKind(jsonContractKind);
					return Value;
				case '.':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					ApplyJsonContractKind(jsonContractKind);
					return Value;
				case 'N':
					return Compute6(jsonContractKind);
				case 'I':
					return Compute4(jsonContractKind);
				case 'n':
					RunAction7();
					return null;
				case ']':
					_count2++;
					if (_kind != Kind.Array && _kind != Kind.ArrayStart && _kind != Kind.PostValue)
					{
						throw ResolvePathModel8(c);
					}
					ApplyJsonToken(JsonToken.EndArray);
					return null;
				}
			}
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}.".FormatText(CultureInfo.InvariantCulture, GetKind()));
		case Kind.Finished:
			RunAction8();
			return null;
		}
	}

	private object ComputeJsonContractKind(JsonContractKind jsonContractKind)
	{
		return jsonContractKind switch
		{
			(JsonContractKind)8 => ResolveDouble(_lengthRecord2.ToString()),
			(JsonContractKind)5 => ResolveDecimal(_lengthRecord2.ToString()),
			(JsonContractKind)1 => ResolveInt32(_lengthRecord2.ToString()),
			_ => throw new ArgumentOutOfRangeException("readType"),
		};
	}

	public override DateTimeOffset? GetDateTimeOffset()
	{
		return (DateTimeOffset?)IsWhitespaceJsonContractKind((JsonContractKind)7);
	}

	public override decimal? GetDecimal()
	{
		return (decimal?)IsWhitespace3((JsonContractKind)5);
	}

	public override double? GetDouble()
	{
		return (double?)IsWhitespace3((JsonContractKind)8);
	}

	private new void RunAction7()
	{
		if (ValidateInt32(1, flag: true))
		{
			if (_chars[_count2 + 1] != 'u')
			{
				_count2 += 2;
				throw ResolvePathModel8(_chars[_count2 - 1]);
			}
			RunAction19();
			return;
		}
		_count2 = _count;
		throw GetPathModel8();
	}

	private void RunAction8()
	{
		if (ValidateInt32(0, flag: false))
		{
			IsWhitespace7();
			if (_isEnabled2)
			{
				return;
			}
			if (_chars[_count2] != '/')
			{
				throw PathModel8.CreateJsonTextReader(this, "Additional text encountered after finished reading JSON content: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			RunAction16(enabled: false);
		}
		ApplyJsonToken(JsonToken.None);
	}

	private new bool Validate4()
	{
		if (_count == _count2)
		{
			if (CalculateValueBoolean(enabled: false) == 0)
			{
				_isEnabled2 = true;
				return true;
			}
		}
		else
		{
			_count2++;
		}
		return false;
	}

	private new void RunAction9()
	{
		if (_chars == null)
		{
			_chars = CharHelper.ResolveChar(__value, 1024);
			_chars[0] = '\0';
		}
	}

	private void ApplyChar5(char ch)
	{
		int num = _count2;
		int count = _count2;
		int num2 = _count2;
		_positionRecord.Position = 0;
		while (true)
		{
			switch (_chars[num++])
			{
			case '\\':
				_count2 = num;
				if (ValidateInt32(0, flag: true))
				{
					int count2 = num - 1;
					char c = _chars[num];
					num++;
					char c2;
					switch (c)
					{
					case '\\':
						c2 = '\\';
						goto IL_01da;
					case '"':
					case '\'':
					case '/':
						c2 = c;
						goto IL_01da;
					case 'f':
						c2 = '\f';
						goto IL_01da;
					case 'b':
						c2 = '\b';
						goto IL_01da;
					case 'r':
						c2 = '\r';
						goto IL_01da;
					case 't':
						c2 = '\t';
						goto IL_01da;
					case 'u':
						_count2 = num;
						c2 = GetChar2();
						if (StringUtils.IsValidChar2(c2))
						{
							c2 = '\ufffd';
						}
						else if (StringUtils.IsValidChar(c2))
						{
							bool flag;
							do
							{
								flag = false;
								if (!ValidateInt32(2, flag: true) || _chars[_count2] != '\\' || _chars[_count2 + 1] != 'u')
								{
									c2 = '\ufffd';
									continue;
								}
								char ch2 = c2;
								_count2 += 2;
								c2 = GetChar2();
								if (!StringUtils.IsValidChar2(c2))
								{
									if (StringUtils.IsValidChar(c2))
									{
										ch2 = '\ufffd';
										flag = true;
									}
									else
									{
										ch2 = '\ufffd';
									}
								}
								RunAction3();
								ApplyChar6(ch2, num2, count2);
								num2 = _count2;
							}
							while (flag);
						}
						num = _count2;
						goto IL_01da;
					case 'n':
						c2 = '\n';
						goto IL_01da;
					default:
						{
							_count2 = num;
							throw PathModel8.CreateJsonTextReader(this, "Bad JSON escape sequence: {0}.".FormatText(CultureInfo.InvariantCulture, "\\" + c));
						}
						IL_01da:
						RunAction3();
						ApplyChar6(c2, num2, count2);
						num2 = num;
						break;
					}
					break;
				}
				throw PathModel8.CreateJsonTextReader(this, "Unterminated string. Expected delimiter: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
			case '"':
			case '\'':
				if (_chars[num - 1] == ch)
				{
					RunAction10(num - 1, count, num2);
					return;
				}
				break;
			case '\r':
				_count2 = num - 1;
				RunAction15(enabled: true);
				num = _count2;
				break;
			case '\n':
				_count2 = num - 1;
				RunAction14();
				num = _count2;
				break;
			case '\0':
				if (_count == num - 1)
				{
					num--;
					if (CalculateValueBoolean(enabled: true) == 0)
					{
						_count2 = num;
						throw PathModel8.CreateJsonTextReader(this, "Unterminated string. Expected delimiter: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
					}
				}
				break;
			}
		}
	}

	private void RunAction10(int value, int count, int count2)
	{
		if (count == count2)
		{
			_lengthRecord2 = new LengthRecord2(_chars, count, value - count);
		}
		else
		{
			RunAction3();
			if (value > count2)
			{
				_positionRecord.ApplyBoosterXService82(__value, _chars, count2, value - count2);
			}
			_lengthRecord2 = new LengthRecord2(_positionRecord.GetChar(), 0, _positionRecord.Position);
		}
		_count2 = value + 1;
	}

	private void ApplyChar6(char ch, int count, int count2)
	{
		if (count2 > count)
		{
			_positionRecord.ApplyBoosterXService82(__value, _chars, count, count2 - count);
		}
		_positionRecord.ApplyBoosterXService8(__value, ch);
	}

	private char ResolveChar(bool enabled)
	{
		if (enabled)
		{
			if (!JToken.TryGetValueChar(_chars, _count2, _count2 + 4, out var count))
			{
				throw PathModel8.CreateJsonTextReader(this, "Invalid Unicode escape sequence: \\u{0}.".FormatText(CultureInfo.InvariantCulture, new string(_chars, _count2, 4)));
			}
			char result = Convert.ToChar(count);
			_count2 += 4;
			return result;
		}
		throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing Unicode escape sequence.");
	}

	private char GetChar2()
	{
		return ResolveChar(ValidateInt32(4, flag: true));
	}

	private void RunAction11()
	{
		int num = _count2;
		while (true)
		{
			char c = _chars[num];
			if (c != 0)
			{
				if (IsWhitespaceChar(c, num))
				{
					break;
				}
				num++;
			}
			else
			{
				_count2 = num;
				if (_count != num || CalculateValueBoolean(enabled: true) == 0)
				{
					break;
				}
			}
		}
	}

	private bool IsWhitespaceChar(char ch, int count)
	{
		switch (ch)
		{
		default:
			_count2 = count;
			if (!char.IsWhiteSpace(ch) && ch != ',' && ch != '}' && ch != ']' && ch != ')' && ch != '/')
			{
				throw PathModel8.CreateJsonTextReader(this, "Unexpected character encountered while parsing number: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
			}
			return true;
		case '+':
		case '-':
		case '.':
		case '0':
		case '1':
		case '2':
		case '3':
		case '4':
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
		case 'A':
		case 'B':
		case 'C':
		case 'D':
		case 'E':
		case 'F':
		case 'X':
		case 'a':
		case 'b':
		case 'c':
		case 'd':
		case 'e':
		case 'f':
		case 'x':
			return false;
		}
	}

	private void RunAction12()
	{
		_positionRecord.Position = 0;
		_lengthRecord2 = default(LengthRecord2);
	}

	private bool IsWhitespaceBoolean(bool enabled)
	{
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			case '/':
				RunAction16(!enabled);
				if (!enabled)
				{
					return true;
				}
				continue;
			case '\n':
				RunAction14();
				continue;
			case '\r':
				RunAction15(enabled: false);
				continue;
			case '\0':
				if (_count == _count2)
				{
					if (CalculateValueBoolean(enabled: false) == 0)
					{
						_kind = Kind.Finished;
						return false;
					}
				}
				else
				{
					_count2++;
				}
				continue;
			case '\t':
			case ' ':
				_count2++;
				continue;
			case ')':
				_count2++;
				ApplyJsonToken(JsonToken.EndConstructor);
				return true;
			case ',':
				_count2++;
				base.RunAction7();
				return false;
			case '}':
				_count2++;
				ApplyJsonToken(JsonToken.EndObject);
				return true;
			case ']':
				_count2++;
				ApplyJsonToken(JsonToken.EndArray);
				return true;
			}
			if (char.IsWhiteSpace(c))
			{
				_count2++;
				continue;
			}
			if (GetFlag2() && CalculateValue() == 0)
			{
				base.RunAction7();
				return false;
			}
			throw PathModel8.CreateJsonTextReader(this, "After parsing a value an unexpected character was encountered: {0}.".FormatText(CultureInfo.InvariantCulture, c));
		}
	}

	private bool IsWhitespace4()
	{
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			default:
				if (char.IsWhiteSpace(c))
				{
					_count2++;
					break;
				}
				return Validate5();
			case '\t':
			case ' ':
				_count2++;
				break;
			case '\n':
				RunAction14();
				break;
			case '\r':
				RunAction15(enabled: false);
				break;
			case '\0':
				if (_count == _count2)
				{
					if (CalculateValueBoolean(enabled: false) == 0)
					{
						return false;
					}
				}
				else
				{
					_count2++;
				}
				break;
			case '}':
				ApplyJsonToken(JsonToken.EndObject);
				_count2++;
				return true;
			case '/':
				RunAction16(enabled: true);
				return true;
			}
		}
	}

	private bool Validate5()
	{
		char c = _chars[_count2];
		char c2;
		if (c != '"' && c != '\'')
		{
			if (!IsAlphanumeric(c))
			{
				throw PathModel8.CreateJsonTextReader(this, "Invalid property identifier character: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			c2 = '\0';
			RunAction4();
			RunAction13();
		}
		else
		{
			_count2++;
			c2 = c;
			RunAction4();
			ApplyChar5(c2);
		}
		string text;
		if (CharHandler != null)
		{
			text = CharHandler.FormatText(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length);
			if (text == null)
			{
				text = _lengthRecord2.ToString();
			}
		}
		else
		{
			text = _lengthRecord2.ToString();
		}
		IsWhitespace7();
		if (_chars[_count2] != ':')
		{
			throw PathModel8.CreateJsonTextReader(this, "Invalid character after parsing property name. Expected ':' but got: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
		}
		_count2++;
		ApplyJsonToken2(JsonToken.PropertyName, text);
		_currentChar = c2;
		RunAction12();
		return true;
	}

	private bool IsAlphanumeric(char ch)
	{
		if (!char.IsLetterOrDigit(ch) && ch != '_')
		{
			return ch == '$';
		}
		return true;
	}

	private void RunAction13()
	{
		int count = _count2;
		while (true)
		{
			char c = _chars[_count2];
			if (c != 0)
			{
				if (IsWhitespace5(c, count))
				{
					return;
				}
				continue;
			}
			if (_count != _count2)
			{
				break;
			}
			if (CalculateValueBoolean(enabled: true) == 0)
			{
				throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing unquoted property name.");
			}
		}
		_lengthRecord2 = new LengthRecord2(_chars, count, _count2 - count);
	}

	private bool IsWhitespace5(char ch, int count)
	{
		if (IsAlphanumeric(ch))
		{
			_count2++;
			return false;
		}
		if (!char.IsWhiteSpace(ch) && ch != ':')
		{
			throw PathModel8.CreateJsonTextReader(this, "Invalid JavaScript property identifier character: {0}.".FormatText(CultureInfo.InvariantCulture, ch));
		}
		_lengthRecord2 = new LengthRecord2(_chars, count, _count2 - count);
		return true;
	}

	private bool IsWhitespace6()
	{
		while (true)
		{
			char c = _chars[_count2];
			switch (c)
			{
			default:
				if (char.IsWhiteSpace(c))
				{
					_count2++;
					break;
				}
				if (!char.IsNumber(c) && c != '-' && c != '.')
				{
					throw ResolvePathModel8(c);
				}
				ApplyJsonContractKind((JsonContractKind)0);
				return true;
			case '\t':
			case ' ':
				_count2++;
				break;
			case '\n':
				RunAction14();
				break;
			case '\r':
				RunAction15(enabled: false);
				break;
			case '\0':
				if (_count == _count2)
				{
					if (CalculateValueBoolean(enabled: false) == 0)
					{
						return false;
					}
				}
				else
				{
					_count2++;
				}
				break;
			case ')':
				_count2++;
				ApplyJsonToken(JsonToken.EndConstructor);
				return true;
			case ',':
				ApplyJsonToken(JsonToken.Undefined);
				return true;
			case '-':
				if (ValidateInt32(1, flag: true) && _chars[_count2 + 1] == 'I')
				{
					Compute2((JsonContractKind)0);
				}
				else
				{
					ApplyJsonContractKind((JsonContractKind)0);
				}
				return true;
			case '/':
				RunAction16(enabled: true);
				return true;
			case '"':
			case '\'':
				ApplyChar2(c, (JsonContractKind)0);
				return true;
			case 'N':
				Compute6((JsonContractKind)0);
				return true;
			case 'I':
				Compute4((JsonContractKind)0);
				return true;
			case 'f':
				RunAction21();
				return true;
			case ']':
				_count2++;
				ApplyJsonToken(JsonToken.EndArray);
				return true;
			case '[':
				_count2++;
				ApplyJsonToken(JsonToken.StartArray);
				return true;
			case 't':
				RunAction18();
				return true;
			case 'n':
				if (ValidateInt32(1, flag: true))
				{
					char c2 = _chars[_count2 + 1];
					if (c2 == 'u')
					{
						RunAction19();
					}
					else
					{
						if (c2 != 'e')
						{
							throw ResolvePathModel8(_chars[_count2]);
						}
						IsAlphanumeric2();
					}
					return true;
				}
				_count2++;
				throw GetPathModel8();
			case '{':
				_count2++;
				ApplyJsonToken(JsonToken.StartObject);
				return true;
			case 'u':
				RunAction20();
				return true;
			}
		}
	}

	private void RunAction14()
	{
		_count2++;
		RunActionInt32(_count2);
	}

	private void RunAction15(bool enabled)
	{
		_count2++;
		RunActionBoolean(ValidateInt32(1, enabled));
	}

	private void IsWhitespace7()
	{
		while (true)
		{
			char c = _chars[_count2];
			if (c == '\0')
			{
				if (_count == _count2)
				{
					if (CalculateValueBoolean(enabled: false) == 0)
					{
						break;
					}
				}
				else
				{
					_count2++;
				}
			}
			else if (c != '\n')
			{
				if (c != '\r')
				{
					if (c != ' ' && !char.IsWhiteSpace(c))
					{
						break;
					}
					_count2++;
				}
				else
				{
					RunAction15(enabled: false);
				}
			}
			else
			{
				RunAction14();
			}
		}
	}

	private void IsAlphanumeric2()
	{
		if (Validate6("new"))
		{
			IsWhitespace7();
			int count = _count2;
			int count2;
			while (true)
			{
				char c = _chars[_count2];
				if (c != 0)
				{
					if (!char.IsLetterOrDigit(c))
					{
						switch (c)
						{
						case '\r':
							count2 = _count2;
							RunAction15(enabled: true);
							break;
						case '\n':
							count2 = _count2;
							RunAction14();
							break;
						default:
							if (char.IsWhiteSpace(c))
							{
								count2 = _count2;
								_count2++;
								break;
							}
							if (c == '(')
							{
								count2 = _count2;
								break;
							}
							throw PathModel8.CreateJsonTextReader(this, "Unexpected character while parsing constructor: {0}.".FormatText(CultureInfo.InvariantCulture, c));
						}
						break;
					}
					_count2++;
				}
				else
				{
					if (_count != _count2)
					{
						count2 = _count2;
						_count2++;
						break;
					}
					if (CalculateValueBoolean(enabled: true) == 0)
					{
						throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing constructor.");
					}
				}
			}
			if (count == count2)
			{
				throw PathModel8.CreateJsonTextReader(this, "Empty constructor name.");
			}
			_lengthRecord2 = new LengthRecord2(_chars, count, count2 - count);
			string target = _lengthRecord2.ToString();
			IsWhitespace7();
			if (_chars[_count2] != '(')
			{
				throw PathModel8.CreateJsonTextReader(this, "Unexpected character while parsing constructor: {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			_count2++;
			RunAction12();
			ApplyJsonToken2(JsonToken.StartConstructor, target);
			return;
		}
		throw PathModel8.CreateJsonTextReader(this, "Unexpected content while parsing JSON.");
	}

	private void ApplyJsonContractKind(JsonContractKind jsonContractKind)
	{
		RunAction4();
		char ch = _chars[_count2];
		int count = _count2;
		RunAction11();
		IsDigitsOnly(jsonContractKind, ch, count);
	}

	private void IsDigitsOnly(JsonContractKind jsonContractKind, char ch1, int count2)
	{
		base.RunActionBoolean(enabled: true);
		_lengthRecord2 = new LengthRecord2(_chars, count2, _count2 - count2);
		bool flag = char.IsDigit(ch1) && _lengthRecord2.Length == 1;
		bool flag2 = ch1 == '0' && _lengthRecord2.Length > 1 && _lengthRecord2.GetChar()[_lengthRecord2.GetNumber() + 1] != '.' && _lengthRecord2.GetChar()[_lengthRecord2.GetNumber() + 1] != 'e' && _lengthRecord2.GetChar()[_lengthRecord2.GetNumber() + 1] != 'E';
		object target;
		JsonToken jsonToken;
		switch (jsonContractKind)
		{
		case (JsonContractKind)1:
			if (flag)
			{
				target = Int64Helper.ComputeInt32(ch1 - 48);
			}
			else if (flag2)
			{
				string text5 = _lengthRecord2.ToString();
				try
				{
					target = Int64Helper.ComputeInt32(text5.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt32(text5, 16) : Convert.ToInt32(text5, 8));
				}
				catch (Exception exception4)
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid integer.".FormatText(CultureInfo.InvariantCulture, text5), exception4);
				}
			}
			else
			{
				int count4;
				JTokenResult jTokenResult2 = JToken.TryResolveChar(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length, out count4);
				if (jTokenResult2 != (JTokenResult)1)
				{
					if (jTokenResult2 == (JTokenResult)2)
					{
						throw ResolvePathModel8String("JSON integer {0} is too large or small for an Int32.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
					}
					throw ResolvePathModel8String("Input string '{0}' is not a valid integer.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
				}
				target = Int64Helper.ComputeInt32(count4);
			}
			jsonToken = JsonToken.Integer;
			break;
		case (JsonContractKind)0:
		case (JsonContractKind)2:
		{
			if (flag)
			{
				target = Int64Helper.ComputeInt64(ch1 - 48L);
				jsonToken = JsonToken.Integer;
				break;
			}
			if (flag2)
			{
				string text2 = _lengthRecord2.ToString();
				try
				{
					target = Int64Helper.ComputeInt64(text2.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text2, 16) : Convert.ToInt64(text2, 8));
				}
				catch (Exception exception2)
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid number.".FormatText(CultureInfo.InvariantCulture, text2), exception2);
				}
				jsonToken = JsonToken.Integer;
				break;
			}
			long count3;
			switch (JToken.TryResolve3(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length, out count3))
			{
			case (JTokenResult)1:
				target = Int64Helper.ComputeInt64(count3);
				jsonToken = JsonToken.Integer;
				break;
			case (JTokenResult)2:
			{
				string text3 = _lengthRecord2.ToString();
				if (text3.Length > 380)
				{
					throw ResolvePathModel8String("JSON integer {0} is too large to parse.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
				}
				target = ComputeString(text3, CultureInfo.InvariantCulture);
				jsonToken = JsonToken.Integer;
				break;
			}
			default:
				if (_jsonTextReaderKind == (JsonTextReaderKind)1)
				{
					decimal amount;
					JTokenResult jTokenResult = JToken.TryResolve4(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length, out amount);
					if (jTokenResult != (JTokenResult)1)
					{
						throw ResolvePathModel8String("Input string '{0}' is not a valid decimal.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
					}
					target = Int64Helper.ComputeDecimal(amount);
				}
				else
				{
					if (!double.TryParse(_lengthRecord2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
					{
						throw ResolvePathModel8String("Input string '{0}' is not a valid number.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
					}
					target = Int64Helper.ComputeDouble(result2);
				}
				jsonToken = JsonToken.Float;
				break;
			}
			break;
		}
		case (JsonContractKind)4:
		{
			string text6 = _lengthRecord2.ToString();
			double result3;
			if (flag2)
			{
				try
				{
					if (text6.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
					{
						Convert.ToInt64(text6, 16);
					}
					else
					{
						Convert.ToInt64(text6, 8);
					}
				}
				catch (Exception exception5)
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid number.".FormatText(CultureInfo.InvariantCulture, text6), exception5);
				}
			}
			else if (!double.TryParse(text6, NumberStyles.Float, CultureInfo.InvariantCulture, out result3))
			{
				throw ResolvePathModel8String("Input string '{0}' is not a valid number.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
			}
			jsonToken = JsonToken.String;
			target = text6;
			break;
		}
		case (JsonContractKind)5:
			if (flag)
			{
				target = Int64Helper.ComputeDecimal((decimal)ch1 - 48m);
			}
			else if (flag2)
			{
				string text4 = _lengthRecord2.ToString();
				try
				{
					target = Int64Helper.ComputeDecimal(Convert.ToDecimal(text4.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text4, 16) : Convert.ToInt64(text4, 8)));
				}
				catch (Exception exception3)
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid decimal.".FormatText(CultureInfo.InvariantCulture, text4), exception3);
				}
			}
			else
			{
				if (JToken.TryResolve4(_lengthRecord2.GetChar(), _lengthRecord2.GetNumber(), _lengthRecord2.Length, out var amount2) != (JTokenResult)1)
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid decimal.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
				}
				target = Int64Helper.ComputeDecimal(amount2);
			}
			jsonToken = JsonToken.Float;
			break;
		default:
			throw PathModel8.CreateJsonTextReader(this, "Cannot read number value as type.");
		case (JsonContractKind)8:
			if (flag)
			{
				target = Int64Helper.ComputeDouble((double)(int)ch1 - 48.0);
			}
			else if (flag2)
			{
				string text = _lengthRecord2.ToString();
				try
				{
					target = Int64Helper.ComputeDouble(Convert.ToDouble(text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Convert.ToInt64(text, 16) : Convert.ToInt64(text, 8)));
				}
				catch (Exception exception)
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid double.".FormatText(CultureInfo.InvariantCulture, text), exception);
				}
			}
			else
			{
				if (!double.TryParse(_lengthRecord2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					throw ResolvePathModel8String("Input string '{0}' is not a valid double.".FormatText(CultureInfo.InvariantCulture, _lengthRecord2.ToString()), null);
				}
				target = Int64Helper.ComputeDouble(result);
			}
			jsonToken = JsonToken.Float;
			break;
		}
		RunAction12();
		ApplyJsonToken3(jsonToken, target, flag2: false);
	}

	private PathModel8 ResolvePathModel8String(string value, Exception exception)
	{
		ApplyJsonToken3(JsonToken.Undefined, null, flag2: false);
		return PathModel8.Create2(this, value, exception);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static object ComputeString(string value, CultureInfo formatProvider)
	{
		return BigInteger.Parse(value, formatProvider);
	}

	private void RunAction16(bool enabled)
	{
		_count2++;
		if (!ValidateInt32(1, flag: false))
		{
			throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing comment.");
		}
		bool flag;
		if (_chars[_count2] == '*')
		{
			flag = false;
		}
		else
		{
			if (_chars[_count2] != '/')
			{
				throw PathModel8.CreateJsonTextReader(this, "Error parsing comment. Expected: *, got {0}.".FormatText(CultureInfo.InvariantCulture, _chars[_count2]));
			}
			flag = true;
		}
		_count2++;
		int count = _count2;
		while (true)
		{
			switch (_chars[_count2])
			{
			default:
				_count2++;
				break;
			case '*':
				_count2++;
				if (!flag && ValidateInt32(0, flag: true) && _chars[_count2] == '/')
				{
					RunAction17(enabled, count, _count2 - 1);
					_count2++;
					return;
				}
				break;
			case '\r':
				if (!flag)
				{
					RunAction15(enabled: true);
					break;
				}
				RunAction17(enabled, count, _count2);
				return;
			case '\n':
				if (!flag)
				{
					RunAction14();
					break;
				}
				RunAction17(enabled, count, _count2);
				return;
			case '\0':
				if (_count == _count2)
				{
					if (CalculateValueBoolean(enabled: true) == 0)
					{
						if (!flag)
						{
							throw PathModel8.CreateJsonTextReader(this, "Unexpected end while parsing comment.");
						}
						RunAction17(enabled, count, _count2);
						return;
					}
				}
				else
				{
					_count2++;
				}
				break;
			}
		}
	}

	private void RunAction17(bool enabled, int count, int count2)
	{
		if (enabled)
		{
			ApplyJsonToken2(JsonToken.Comment, new string(_chars, count, count2 - count));
		}
	}

	private bool ValidateString(string value)
	{
		return ValidateBoolean(ValidateInt32(value.Length - 1, flag: true), value);
	}

	private bool ValidateBoolean(bool enabled, string text)
	{
		if (!enabled)
		{
			_count2 = _count;
			throw GetPathModel8();
		}
		int num = 0;
		while (true)
		{
			if (num < text.Length)
			{
				if (_chars[_count2 + num] != text[num])
				{
					break;
				}
				num++;
				continue;
			}
			_count2 += text.Length;
			return true;
		}
		_count2 += num;
		return false;
	}

	private bool Validate6(string value)
	{
		if (!ValidateString(value))
		{
			return false;
		}
		if (!ValidateInt32(0, flag: false))
		{
			return true;
		}
		if (!IsWhitespace8(_chars[_count2]))
		{
			return _chars[_count2] == '\0';
		}
		return true;
	}

	private bool IsWhitespace8(char ch)
	{
		switch (ch)
		{
		case ')':
			if (GetKind() == Kind.Constructor || GetKind() == Kind.ConstructorStart)
			{
				return true;
			}
			goto IL_0096;
		case '\t':
		case '\n':
		case '\r':
		case ' ':
			return true;
		case '/':
		{
			if (!ValidateInt32(1, flag: false))
			{
				return false;
			}
			char c = _chars[_count2 + 1];
			if (c != '*')
			{
				return c == '/';
			}
			return true;
		}
		default:
			if (char.IsWhiteSpace(ch))
			{
				return true;
			}
			goto IL_0096;
		case ',':
		case ']':
		case '}':
			{
				return true;
			}
			IL_0096:
			return false;
		}
	}

	private void RunAction18()
	{
		if (!Validate6(JsonConvert.Name))
		{
			throw PathModel8.CreateJsonTextReader(this, "Error parsing boolean value.");
		}
		ApplyJsonToken2(JsonToken.Boolean, Int64Helper._syncRoot);
	}

	private void RunAction19()
	{
		if (!Validate6(JsonConvert.Name3))
		{
			throw PathModel8.CreateJsonTextReader(this, "Error parsing null value.");
		}
		ApplyJsonToken(JsonToken.Null);
	}

	private void RunAction20()
	{
		if (!Validate6(JsonConvert.Name4))
		{
			throw PathModel8.CreateJsonTextReader(this, "Error parsing undefined value.");
		}
		ApplyJsonToken(JsonToken.Undefined);
	}

	private void RunAction21()
	{
		if (!Validate6(JsonConvert.Name2))
		{
			throw PathModel8.CreateJsonTextReader(this, "Error parsing boolean value.");
		}
		ApplyJsonToken2(JsonToken.Boolean, Int64Helper._syncRoot2);
	}

	private object Compute2(JsonContractKind jsonContractKind)
	{
		return Compute3(jsonContractKind, Validate6(JsonConvert.Name6));
	}

	private object Compute3(JsonContractKind jsonContractKind, bool flag)
	{
		if (flag)
		{
			switch (jsonContractKind)
			{
			case (JsonContractKind)4:
				ApplyJsonToken2(JsonToken.String, JsonConvert.Name6);
				return JsonConvert.Name6;
			case (JsonContractKind)0:
			case (JsonContractKind)8:
				if (_jsonTextReaderKind == (JsonTextReaderKind)0)
				{
					ApplyJsonToken2(JsonToken.Float, Int64Helper._syncRoot25);
					return double.NegativeInfinity;
				}
				goto default;
			default:
				throw PathModel8.CreateJsonTextReader(this, "Cannot read -Infinity value.");
			}
		}
		throw PathModel8.CreateJsonTextReader(this, "Error parsing -Infinity value.");
	}

	private object Compute4(JsonContractKind jsonContractKind)
	{
		return Compute5(jsonContractKind, Validate6(JsonConvert.Name5));
	}

	private object Compute5(JsonContractKind jsonContractKind, bool flag)
	{
		if (flag)
		{
			switch (jsonContractKind)
			{
			case (JsonContractKind)4:
				ApplyJsonToken2(JsonToken.String, JsonConvert.Name5);
				return JsonConvert.Name5;
			case (JsonContractKind)0:
			case (JsonContractKind)8:
				if (_jsonTextReaderKind == (JsonTextReaderKind)0)
				{
					ApplyJsonToken2(JsonToken.Float, Int64Helper._syncRoot24);
					return double.PositiveInfinity;
				}
				goto default;
			default:
				throw PathModel8.CreateJsonTextReader(this, "Cannot read Infinity value.");
			}
		}
		throw PathModel8.CreateJsonTextReader(this, "Error parsing Infinity value.");
	}

	private object Compute6(JsonContractKind jsonContractKind)
	{
		return Compute7(jsonContractKind, Validate6(JsonConvert.Name7));
	}

	private object Compute7(JsonContractKind jsonContractKind, bool flag)
	{
		if (flag)
		{
			switch (jsonContractKind)
			{
			case (JsonContractKind)4:
				ApplyJsonToken2(JsonToken.String, JsonConvert.Name7);
				return JsonConvert.Name7;
			case (JsonContractKind)0:
			case (JsonContractKind)8:
				if (_jsonTextReaderKind == (JsonTextReaderKind)0)
				{
					ApplyJsonToken2(JsonToken.Float, Int64Helper._syncRoot23);
					return double.NaN;
				}
				goto default;
			default:
				throw PathModel8.CreateJsonTextReader(this, "Cannot read NaN value.");
			}
		}
		throw PathModel8.CreateJsonTextReader(this, "Error parsing NaN value.");
	}

	public override void RunAction()
	{
		base.RunAction();
		if (_chars != null)
		{
			CharHelper.ApplyBoosterXService8(__value, _chars);
			_chars = null;
		}
		if (GetFlag())
		{
			_reader?.Close();
		}
		_positionRecord.ApplyBoosterXService83(__value);
	}

	public bool Validate2()
	{
		return true;
	}

	bool IPathModel.Validate2()
	{

		return this.Validate2();
	}

	[SpecialName]
	public int CalculateValue2()
	{
		if (GetKind() == Kind.Start && CalculateValue3() == 0 && GetJsonToken() != JsonToken.Comment)
		{
			return 0;
		}
		return _count4;
	}

	int IPathModel.CalculateValue2()
	{

		return this.CalculateValue2();
	}

	[SpecialName]
	public int CalculateValue3()
	{
		return _count2 - _count3;
	}

	int IPathModel.CalculateValue3()
	{

		return this.CalculateValue3();
	}
}
