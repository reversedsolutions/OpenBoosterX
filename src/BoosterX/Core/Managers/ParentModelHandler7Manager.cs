using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ParentModelHandler7Manager
{
	private static readonly char[] _chars = new char[3] { '.', 'E', 'e' };

	private readonly string _name;

	private readonly List<ParentModelHandler7> _list;

	private int _count;

	public ParentModelHandler7Manager(string value)
	{
		ValidationUtils.ArgumentNotNull(value, "expression");
		_name = value;
		_list = new List<ParentModelHandler7>();
		RunAction();
	}

	public List<ParentModelHandler7> GetList()
	{
		return _list;
	}

	private void RunAction()
	{
		int count = _count;
		RunAction2();
		if (_name.Length == _count)
		{
			return;
		}
		if (_name[_count] == '$')
		{
			if (_name.Length == 1)
			{
				return;
			}
			char c = _name[_count + 1];
			if (c == '.' || c == '[')
			{
				_count++;
				count = _count;
			}
		}
		if (!IsValidParentModelHandler7(GetList(), count, flag2: false))
		{
			int count2 = _count;
			RunAction2();
			if (_count < _name.Length)
			{
				throw new BoosterXException3("Unexpected character while parsing path: " + _name[count2]);
			}
		}
	}

	private bool IsValidParentModelHandler7(List<ParentModelHandler7> items, int count, bool flag2)
	{
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		while (_count < _name.Length && !flag6)
		{
			char c = _name[_count];
			switch (c)
			{
			case ' ':
				if (_count < _name.Length)
				{
					flag6 = true;
				}
				break;
			default:
				if (flag2 && (c == '=' || c == '<' || c == '!' || c == '>' || c == '|' || c == '&'))
				{
					flag6 = true;
					break;
				}
				if (!flag4)
				{
					_count++;
					break;
				}
				throw new BoosterXException3("Unexpected character following indexer: " + c);
			case ')':
			case ']':
				flag6 = true;
				break;
			case '(':
			case '[':
				if (_count > count)
				{
					string text2 = _name.Substring(count, _count - count);
					if (text2 == "*")
					{
						text2 = null;
					}
					items.Add(CreateParentModelHandler7(text2, flag3));
					flag3 = false;
				}
				items.Add(ResolveParentModelHandler7(c, flag3));
				flag3 = false;
				_count++;
				count = _count;
				flag4 = true;
				flag5 = false;
				break;
			case '.':
				if (_count > count)
				{
					string text = _name.Substring(count, _count - count);
					if (text == "*")
					{
						text = null;
					}
					items.Add(CreateParentModelHandler7(text, flag3));
					flag3 = false;
				}
				if (_count + 1 < _name.Length && _name[_count + 1] == '.')
				{
					flag3 = true;
					_count++;
				}
				_count++;
				count = _count;
				flag4 = false;
				flag5 = true;
				break;
			}
		}
		bool flag7 = _count == _name.Length;
		if (_count > count)
		{
			string text3 = _name.Substring(count, _count - count).TrimEnd();
			if (text3 == "*")
			{
				text3 = null;
			}
			items.Add(CreateParentModelHandler7(text3, flag3));
		}
		else if (flag5 && (flag7 || flag2))
		{
			throw new BoosterXException3("Unexpected end while parsing path.");
		}
		return flag7;
	}

	private static ParentModelHandler7 CreateParentModelHandler7(string value, bool flag)
	{
		if (!flag)
		{
			return new CustomParentModelHandler72(value);
		}
		return new CustomParentModelHandler74(value);
	}

	private ParentModelHandler7 ResolveParentModelHandler7(char ch, bool flag)
	{
		_count++;
		char ch2 = ((ch == '[') ? ']' : ')');
		RunActionString("Path ended with open indexer.");
		RunAction2();
		if (_name[_count] == '\'')
		{
			return ResolveParentModelHandler72(ch2, flag);
		}
		if (_name[_count] == '?')
		{
			return ResolveParentModelHandler7Char(ch2, flag);
		}
		return IsDigitsOnly(ch2);
	}

	private ParentModelHandler7 IsDigitsOnly(char ch)
	{
		int count = _count;
		int? num = null;
		List<int> list = null;
		int num2 = 0;
		int? start = null;
		int? nullable = null;
		int? step = null;
		while (true)
		{
			if (_count < _name.Length)
			{
				char c = _name[_count];
				if (c == ' ')
				{
					num = _count;
					RunAction2();
					continue;
				}
				if (c == ch)
				{
					break;
				}
				switch (c)
				{
				case ',':
				{
					int num4 = (num ?? _count) - count;
					if (num4 != 0)
					{
						if (list == null)
						{
							list = new List<int>();
						}
						string value2 = _name.Substring(count, num4);
						list.Add(Convert.ToInt32(value2, CultureInfo.InvariantCulture));
						_count++;
						RunAction2();
						count = _count;
						num = null;
						continue;
					}
					throw new BoosterXException3("Array index expected.");
				}
				case ':':
				{
					int num3 = (num ?? _count) - count;
					if (num3 > 0)
					{
						int value = Convert.ToInt32(_name.Substring(count, num3), CultureInfo.InvariantCulture);
						switch (num2)
						{
						case 0:
							start = value;
							break;
						case 1:
							nullable = value;
							break;
						default:
							step = value;
							break;
						}
					}
					num2++;
					_count++;
					RunAction2();
					count = _count;
					num = null;
					continue;
				}
				case '*':
					_count++;
					RunActionString("Path ended with open indexer.");
					RunAction2();
					if (_name[_count] != ch)
					{
						throw new BoosterXException3("Unexpected character while parsing path indexer: " + c);
					}
					return new CustomParentModelHandler73();
				}
				if (char.IsDigit(c) || c == '-')
				{
					if (!num.HasValue)
					{
						_count++;
						continue;
					}
					throw new BoosterXException3("Unexpected character while parsing path indexer: " + c);
				}
				throw new BoosterXException3("Unexpected character while parsing path indexer: " + c);
			}
			throw new BoosterXException3("Path ended with open indexer.");
		}
		int num5 = (num ?? _count) - count;
		if (list != null)
		{
			if (num5 == 0)
			{
				throw new BoosterXException3("Array index expected.");
			}
			int item = Convert.ToInt32(_name.Substring(count, num5), CultureInfo.InvariantCulture);
			list.Add(item);
			return new CustomParentModelHandler75(list);
		}
		if (num2 > 0)
		{
			if (num5 > 0)
			{
				int value3 = Convert.ToInt32(_name.Substring(count, num5), CultureInfo.InvariantCulture);
				if (num2 == 1)
				{
					nullable = value3;
				}
				else
				{
					step = value3;
				}
			}
			StartModel startModel = new StartModel();
			startModel.Start = start;
			startModel.SetNullable(nullable);
			startModel.Step = step;
			return startModel;
		}
		if (num5 == 0)
		{
			throw new BoosterXException3("Array index expected.");
		}
		int value4 = Convert.ToInt32(_name.Substring(count, num5), CultureInfo.InvariantCulture);
		CustomParentModelHandler73 customParentModelHandler = new CustomParentModelHandler73();
		customParentModelHandler.SetNullable(value4);
		return customParentModelHandler;
	}

	private void RunAction2()
	{
		while (_count < _name.Length && _name[_count] == ' ')
		{
			_count++;
		}
	}

	private ParentModelHandler7 ResolveParentModelHandler7Char(char ch, bool flag)
	{
		_count++;
		RunActionString("Path ended with open indexer.");
		if (_name[_count] != '(')
		{
			throw new BoosterXException3("Unexpected character while parsing path indexer: " + _name[_count]);
		}
		_count++;
		ParentModelHandler6 parentModelHandler = GetParentModelHandler6();
		_count++;
		RunActionString("Path ended with open indexer.");
		RunAction2();
		if (_name[_count] != ch)
		{
			throw new BoosterXException3("Unexpected character while parsing path indexer: " + _name[_count]);
		}
		if (!flag)
		{
			return new ParentModelHandler3(parentModelHandler);
		}
		return new ParentModelHandler2(parentModelHandler);
	}

	private bool TryGetValue(out List<ParentModelHandler7> items)
	{
		if (_name[_count] == '$')
		{
			items = new List<ParentModelHandler7> { ParentModelHandler.ParentModelHandler2 };
		}
		else
		{
			if (_name[_count] != '@')
			{
				items = null;
				return false;
			}
			items = new List<ParentModelHandler7>();
		}
		_count++;
		if (IsValidParentModelHandler7(items, _count, flag2: true))
		{
			throw new BoosterXException3("Path ended with open query.");
		}
		return true;
	}

	private BoosterXException3 CreateBoosterXException3()
	{
		return new BoosterXException3("Unexpected character while parsing path query: " + _name[_count]);
	}

	private object Compute()
	{
		RunAction2();
		if (TryGetValue(out var items))
		{
			RunAction2();
			RunActionString("Path ended with open query.");
			return items;
		}
		if (!IsDigitsOnly2(out var value))
		{
			throw CreateBoosterXException3();
		}
		RunAction2();
		RunActionString("Path ended with open query.");
		return new HasValuesModel(value);
	}

	private ParentModelHandler6 GetParentModelHandler6()
	{
		ParentModelHandler6 parentModelHandler = null;
		CustomParentModelHandler6 customParentModelHandler = null;
		ParentModelHandler5 parentModelHandler2;
		while (true)
		{
			if (_count < _name.Length)
			{
				object target = Compute();
				object obj = null;
				BoosterXOptionKind22 boosterXOptionKind;
				if (_name[_count] != ')' && _name[_count] != '|' && _name[_count] != '&')
				{
					boosterXOptionKind = GetBoosterXOptionKind22();
					obj = Compute();
				}
				else
				{
					boosterXOptionKind = (BoosterXOptionKind22)3;
				}
				parentModelHandler2 = new ParentModelHandler5(boosterXOptionKind, target, obj);
				if (_name[_count] != ')')
				{
					if (_name[_count] == '&')
					{
						if (!Validate("&&"))
						{
							throw CreateBoosterXException3();
						}
						if (customParentModelHandler == null || customParentModelHandler._boosterXOptionKind22 != (BoosterXOptionKind22)8)
						{
							CustomParentModelHandler6 customParentModelHandler2 = new CustomParentModelHandler6((BoosterXOptionKind22)8);
							customParentModelHandler?.GetList().Add(customParentModelHandler2);
							customParentModelHandler = customParentModelHandler2;
							if (parentModelHandler == null)
							{
								parentModelHandler = customParentModelHandler;
							}
						}
						customParentModelHandler.GetList().Add(parentModelHandler2);
					}
					if (_name[_count] != '|')
					{
						continue;
					}
					if (Validate("||"))
					{
						if (customParentModelHandler == null || customParentModelHandler._boosterXOptionKind22 != (BoosterXOptionKind22)9)
						{
							CustomParentModelHandler6 customParentModelHandler3 = new CustomParentModelHandler6((BoosterXOptionKind22)9);
							customParentModelHandler?.GetList().Add(customParentModelHandler3);
							customParentModelHandler = customParentModelHandler3;
							if (parentModelHandler == null)
							{
								parentModelHandler = customParentModelHandler;
							}
						}
						customParentModelHandler.GetList().Add(parentModelHandler2);
						continue;
					}
					throw CreateBoosterXException3();
				}
				if (customParentModelHandler == null)
				{
					break;
				}
				customParentModelHandler.GetList().Add(parentModelHandler2);
				return parentModelHandler;
			}
			throw new BoosterXException3("Path ended with open query.");
		}
		return parentModelHandler2;
	}

	private bool IsDigitsOnly2(out object value)
	{
		char c = _name[_count];
		if (c == '\'')
		{
			value = BuildText();
			return true;
		}
		if (!char.IsDigit(c) && c != '-')
		{
			switch (c)
			{
			case 't':
				if (Validate("true"))
				{
					value = true;
					return true;
				}
				break;
			case 'f':
				if (Validate("false"))
				{
					value = false;
					return true;
				}
				break;
			case 'n':
				if (Validate("null"))
				{
					value = null;
					return true;
				}
				break;
			case '/':
				value = GetText();
				return true;
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(c);
			_count++;
			while (_count < _name.Length)
			{
				c = _name[_count];
				if (c != ' ' && c != ')')
				{
					stringBuilder.Append(c);
					_count++;
					continue;
				}
				string text = stringBuilder.ToString();
				if (text.IndexOfAny(_chars) != -1)
				{
					double result;
					bool result2 = double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result);
					value = result;
					return result2;
				}
				long result3;
				bool result4 = long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result3);
				value = result3;
				return result4;
			}
		}
		value = null;
		return false;
	}

	private string BuildText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		_count++;
		while (true)
		{
			char c;
			char value;
			if (_count < _name.Length)
			{
				c = _name[_count];
				if (c == '\\' && _count + 1 < _name.Length)
				{
					_count++;
					c = _name[_count];
					if ((uint)c <= 92u)
					{
						if ((uint)c <= 39u)
						{
							if (c == '"' || c == '\'')
							{
								goto IL_0093;
							}
						}
						else if (c == '/' || c == '\\')
						{
							goto IL_0093;
						}
						goto IL_0129;
					}
					if ((uint)c <= 102u)
					{
						if (c != 'b')
						{
							if (c != 'f')
							{
								goto IL_0129;
							}
							value = '\f';
						}
						else
						{
							value = '\b';
						}
					}
					else if (c != 'n')
					{
						if (c != 'r')
						{
							if (c != 't')
							{
								goto IL_0129;
							}
							value = '\t';
						}
						else
						{
							value = '\r';
						}
					}
					else
					{
						value = '\n';
					}
					goto IL_00d2;
				}
				if (c == '\'')
				{
					break;
				}
				_count++;
				stringBuilder.Append(c);
				continue;
			}
			throw new BoosterXException3("Path ended with an open string.");
			IL_00d2:
			stringBuilder.Append(value);
			_count++;
			continue;
			IL_0129:
			throw new BoosterXException3("Unknown escape character: \\" + c);
			IL_0093:
			value = c;
			goto IL_00d2;
		}
		_count++;
		return stringBuilder.ToString();
	}

	private string GetText()
	{
		int count = _count;
		_count++;
		while (true)
		{
			if (_count < _name.Length)
			{
				char c = _name[_count];
				if (c == '\\' && _count + 1 < _name.Length)
				{
					_count += 2;
					continue;
				}
				if (c == '/')
				{
					break;
				}
				_count++;
				continue;
			}
			throw new BoosterXException3("Path ended with an open regex.");
		}
		_count++;
		while (_count < _name.Length)
		{
			char c = _name[_count];
			if (!char.IsLetter(c))
			{
				break;
			}
			_count++;
		}
		return _name.Substring(count, _count - count);
	}

	private bool Validate(string value)
	{
		int num = _count;
		int num2 = 0;
		while (true)
		{
			if (num2 < value.Length)
			{
				if (num >= _name.Length || _name[num] != value[num2])
				{
					break;
				}
				num++;
				num2++;
				continue;
			}
			_count = num;
			return true;
		}
		return false;
	}

	private BoosterXOptionKind22 GetBoosterXOptionKind22()
	{
		if (_count + 1 >= _name.Length)
		{
			throw new BoosterXException3("Path ended with open query.");
		}
		if (Validate("==="))
		{
			return (BoosterXOptionKind22)11;
		}
		if (Validate("=="))
		{
			return (BoosterXOptionKind22)1;
		}
		if (Validate("=~"))
		{
			return (BoosterXOptionKind22)10;
		}
		if (Validate("!=="))
		{
			return (BoosterXOptionKind22)12;
		}
		if (!Validate("!=") && !Validate("<>"))
		{
			if (Validate("<="))
			{
				return (BoosterXOptionKind22)5;
			}
			if (Validate("<"))
			{
				return (BoosterXOptionKind22)4;
			}
			if (Validate(">="))
			{
				return (BoosterXOptionKind22)7;
			}
			if (Validate(">"))
			{
				return (BoosterXOptionKind22)6;
			}
			throw new BoosterXException3("Could not read query operator.");
		}
		return (BoosterXOptionKind22)2;
	}

	private ParentModelHandler7 ResolveParentModelHandler72(char ch, bool flag)
	{
		List<string> list = null;
		string text;
		while (true)
		{
			if (_count < _name.Length)
			{
				text = BuildText();
				RunAction2();
				RunActionString("Path ended with open indexer.");
				if (_name[_count] != ch)
				{
					if (_name[_count] == ',')
					{
						_count++;
						RunAction2();
						if (list == null)
						{
							list = new List<string>();
						}
						list.Add(text);
						continue;
					}
					throw new BoosterXException3("Unexpected character while parsing path indexer: " + _name[_count]);
				}
				if (list == null)
				{
					break;
				}
				list.Add(text);
				if (!flag)
				{
					return new CustomParentModelHandler7(list);
				}
				return new ParentModelHandler4(list);
			}
			throw new BoosterXException3("Path ended with open indexer.");
		}
		return CreateParentModelHandler7(text, flag);
	}

	private void RunActionString(string value)
	{
		if (_count >= _name.Length)
		{
			throw new BoosterXException3(value);
		}
	}

	internal IEnumerable<ParentModel> ResolveParentModel(ParentModel parentModel, ParentModel parentModel2, TimeSpanEntry timeSpanEntry)
	{
		return ResolveParentModelParentModelHandler7(GetList(), parentModel, parentModel2, timeSpanEntry);
	}

	internal static IEnumerable<ParentModel> ResolveParentModelParentModelHandler7(List<ParentModelHandler7> items, ParentModel parentModel, ParentModel parentModel2, TimeSpanEntry timeSpanEntry)
	{
		IEnumerable<ParentModel> enumerable = new ParentModel[1] { parentModel2 };
		foreach (ParentModelHandler7 item in items)
		{
			enumerable = item.CreateParentModel(parentModel, enumerable, timeSpanEntry);
		}
		return enumerable;
	}
}
