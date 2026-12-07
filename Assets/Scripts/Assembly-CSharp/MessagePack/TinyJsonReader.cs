using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace MessagePack
{
	internal class TinyJsonReader : global::System.IDisposable
	{
		private readonly global::System.IO.TextReader reader;

		private readonly bool disposeInnerReader;

		private global::System.Text.StringBuilder reusableBuilder;

		public TinyJsonToken TokenType { get; private set; }

		public ValueType ValueType { get; private set; }

		public double DoubleValue { get; private set; }

		public long LongValue { get; private set; }

		public ulong ULongValue { get; private set; }

		public decimal DecimalValue { get; private set; }

		public string StringValue { get; private set; }

		public TinyJsonReader(global::System.IO.TextReader reader, bool disposeInnerReader = true)
		{
			this.reader = reader;
			this.disposeInnerReader = disposeInnerReader;
		}

		public bool Read()
		{
			ReadNextToken();
			ReadValue();
			return TokenType != TinyJsonToken.None;
		}

		public void Dispose()
		{
			global::System.IO.TextReader textReader = reader;
			if (textReader != null)
			{
				if (!disposeInnerReader)
				{
					TokenType = TinyJsonToken.None;
					ValueType = ValueType.Null;
					return;
				}
				textReader.Dispose();
			}
			TokenType = TinyJsonToken.None;
			ValueType = ValueType.Null;
		}

		private void SkipWhiteSpace()
		{
			int num = reader.Peek();
			if (num == -1)
			{
				return;
			}
			ushort c = (ushort)(num & 0xFFFF);
			while (char.IsWhiteSpace((char)c))
			{
				int num2 = reader.Read();
				int num3 = reader.Peek();
				if (num3 == -1)
				{
					break;
				}
				c = (ushort)(num3 & 0xFFFF);
			}
		}

		private char ReadChar()
		{
			return (char)(reader.Read() & 0xFFFF);
		}

		private static bool IsWordBreak(char c)
		{
			if ((uint)c <= 58u)
			{
				if ((uint)c <= 34u)
				{
					if ((ushort)(c | (ushort)2) != 34)
					{
						return false;
					}
					return true;
				}
				if (c != ',' && c != ':')
				{
					return false;
				}
			}
			else if ((uint)c <= 93u)
			{
				if (c != '[' && c != ']')
				{
					return false;
				}
			}
			else if (c != '{' && c != '}')
			{
				return false;
			}
			return true;
		}

		private void ReadNextToken()
		{
			SkipWhiteSpace();
			int num = reader.Peek();
			if (num != -1)
			{
				TinyJsonToken tinyJsonToken;
				if ((uint)(num & 0xFFFF) <= 102u)
				{
					if ((uint)(num & 0xFFFF) <= 91u)
					{
						if ((uint)((num & 0xFFFF) + -48) < 10u)
						{
							tinyJsonToken = TinyJsonToken.Number;
							TokenType = tinyJsonToken;
							return;
						}
						if ((num & 0xFFFF) > 44)
						{
							if ((num & 0xFFFF) == 45)
							{
								tinyJsonToken = TinyJsonToken.Number;
								TokenType = tinyJsonToken;
								return;
							}
							if ((num & 0xFFFF) == 58)
							{
								goto IL_01bf;
							}
							if ((num & 0xFFFF) != 91)
							{
								throw new TinyJsonException("Invalid String:" + (char)(num & 0xFFFF));
							}
							tinyJsonToken = TinyJsonToken.StartArray;
						}
						else
						{
							if ((num & 0xFFFF) != 34)
							{
								if ((num & 0xFFFF) == 44)
								{
									goto IL_01bf;
								}
								throw new TinyJsonException("Invalid String:" + (char)(num & 0xFFFF));
							}
							tinyJsonToken = TinyJsonToken.String;
						}
					}
					else if ((num & 0xFFFF) != 93)
					{
						if ((num & 0xFFFF) != 102)
						{
							throw new TinyJsonException("Invalid String:" + (char)(num & 0xFFFF));
						}
						tinyJsonToken = TinyJsonToken.False;
					}
					else
					{
						tinyJsonToken = TinyJsonToken.EndArray;
					}
				}
				else if ((uint)(num & 0xFFFF) <= 116u)
				{
					if ((num & 0xFFFF) != 110)
					{
						if ((num & 0xFFFF) != 116)
						{
							throw new TinyJsonException("Invalid String:" + (char)(num & 0xFFFF));
						}
						tinyJsonToken = TinyJsonToken.True;
					}
					else
					{
						tinyJsonToken = TinyJsonToken.Null;
					}
				}
				else if ((num & 0xFFFF) != 125)
				{
					if ((num & 0xFFFF) != 123)
					{
						throw new TinyJsonException("Invalid String:" + (char)(num & 0xFFFF));
					}
					tinyJsonToken = TinyJsonToken.StartObject;
				}
				else
				{
					tinyJsonToken = TinyJsonToken.EndObject;
				}
				TokenType = tinyJsonToken;
				return;
			}
			TokenType = TinyJsonToken.None;
			return;
			IL_01bf:
			int num2 = reader.Read();
			ReadNextToken();
			return;
		}

		private void ReadValue()
		{
			TinyJsonToken tinyJsonToken = TokenType;
			ValueType = ValueType.Null;
			if ((uint)tinyJsonToken <= 9u)
			{
				switch (tinyJsonToken)
				{
				case TinyJsonToken.None:
					break;
				case TinyJsonToken.Null:
					if ((reader.Read() & 0xFFFF) != 110 || (reader.Read() & 0xFFFF) != 117 || (reader.Read() & 0xFFFF) != 108 || (reader.Read() & 0xFFFF) != 108)
					{
						goto IL_0428;
					}
					ValueType = ValueType.Null;
					break;
				case TinyJsonToken.False:
					if ((reader.Read() & 0xFFFF) != 102 || (reader.Read() & 0xFFFF) != 97 || (reader.Read() & 0xFFFF) != 108 || (reader.Read() & 0xFFFF) != 115 || (reader.Read() & 0xFFFF) != 101)
					{
						goto IL_0428;
					}
					ValueType = ValueType.False;
					break;
				case TinyJsonToken.True:
					if ((reader.Read() & 0xFFFF) != 116 || (reader.Read() & 0xFFFF) != 114 || (reader.Read() & 0xFFFF) != 117 || (reader.Read() & 0xFFFF) != 101)
					{
						goto IL_0428;
					}
					ValueType = ValueType.True;
					break;
				case TinyJsonToken.String:
					ReadString();
					break;
				case TinyJsonToken.Number:
					ReadNumber();
					break;
				case TinyJsonToken.StartObject:
				case TinyJsonToken.EndObject:
				case TinyJsonToken.StartArray:
				case TinyJsonToken.EndArray:
					{
						reader.Read();
						break;
					}
					IL_0428:
					throw new TinyJsonException("Invalid Token");
				}
				return;
			}
			throw new global::System.ArgumentException("InvalidTokenState:" + tinyJsonToken);
		}

		private void ReadNumber()
		{
			global::System.Text.StringBuilder stringBuilder = reusableBuilder;
			if (stringBuilder != null)
			{
				stringBuilder.Length = 0;
			}
			else
			{
				reusableBuilder = new global::System.Text.StringBuilder();
				stringBuilder = reusableBuilder;
			}
			int num = reader.Peek();
			bool flag;
			if (num != -1)
			{
				ushort c = (ushort)(num & 0xFFFF);
				flag = false;
				while (!IsWordBreak((char)c))
				{
					int num2 = reader.Read() & 0xFFFF;
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append((char)num2);
					num2 += -46;
					if ((uint)num2 <= 55u)
					{
						long num3 = 1L << num2;
						if (((num3 & 1L) | (long)((((ulong)num3 >> 23) & 1L) << 23) | (long)((((ulong)num3 >> 55) & 1L) << 55)) != 0L)
						{
							flag = true;
						}
					}
					int num4 = reader.Peek();
					if (num4 == -1)
					{
						break;
					}
					c = (ushort)(num4 & 0xFFFF);
				}
			}
			else
			{
				flag = false;
			}
			string s = stringBuilder.ToString();
			global::System.Globalization.CultureInfo invariantCulture = global::System.Globalization.CultureInfo.InvariantCulture;
			long result2;
			ulong result3;
			decimal result4;
			if (flag)
			{
				bool flag2 = double.TryParse(s, global::System.Globalization.NumberStyles.Float | global::System.Globalization.NumberStyles.AllowThousands, invariantCulture, out var result);
				ValueType = ValueType.Double;
				DoubleValue = result;
			}
			else if (long.TryParse(s, global::System.Globalization.NumberStyles.Integer, invariantCulture, out result2))
			{
				ValueType = ValueType.Long;
				LongValue = result2;
			}
			else if (ulong.TryParse(s, global::System.Globalization.NumberStyles.Integer, global::System.Globalization.CultureInfo.InvariantCulture, out result3))
			{
				ValueType = ValueType.ULong;
				ULongValue = result3;
			}
			else if (decimal.TryParse(s, global::System.Globalization.NumberStyles.Number, global::System.Globalization.CultureInfo.InvariantCulture, out result4))
			{
				ValueType = ValueType.Decimal;
				DecimalValue = result4;
			}
		}

		private void ReadString()
		{
			int num = reader.Read();
			global::System.Text.StringBuilder stringBuilder = reusableBuilder;
			if (stringBuilder != null)
			{
				stringBuilder.Length = 0;
			}
			else
			{
				reusableBuilder = new global::System.Text.StringBuilder();
				stringBuilder = reusableBuilder;
			}
			if (reader.Peek() != -1)
			{
				do
				{
					int num2 = reader.Read();
					ushort value;
					if ((num2 & 0xFFFF) != 92)
					{
						if ((num2 & 0xFFFF) == 34)
						{
							ValueType = ValueType.String;
							StringValue = stringBuilder.ToString();
							return;
						}
						value = (ushort)(num2 & 0xFFFF);
					}
					else
					{
						if (reader.Peek() == -1)
						{
							throw new TinyJsonException("Invalid Json String");
						}
						int num3 = reader.Read() & 0xFFFF;
						if ((uint)num3 <= 92u)
						{
							int num4 = num3 + -34;
							if ((uint)num4 <= 58u)
							{
								long num5 = 1L << num4;
								if (((num5 & 1L) | (long)((((ulong)num5 >> 13) & 1L) << 13) | (long)((((ulong)num5 >> 58) & 1L) << 58)) != 0L)
								{
									value = (ushort)num3;
									goto IL_0512;
								}
							}
							continue;
						}
						if ((uint)num3 <= 102u)
						{
							if (num3 != 98)
							{
								if (num3 != 102)
								{
									continue;
								}
								value = 12;
							}
							else
							{
								value = 8;
							}
						}
						else
						{
							if ((uint)(num3 + -110) > 7u)
							{
								continue;
							}
							switch (num3 + -110)
							{
							case 7:
								value = (ushort)(global::System.Convert.ToInt32(new string(new char[4]
								{
									(char)(reader.Read() & 0xFFFF),
									(char)(reader.Read() & 0xFFFF),
									(char)(reader.Read() & 0xFFFF),
									(char)(reader.Read() & 0xFFFF)
								}), 16) & 0xFFFF);
								break;
							case 6:
								value = 9;
								break;
							case 4:
								value = 13;
								break;
							default:
								value = 10;
								break;
							case 1:
							case 2:
							case 3:
							case 5:
								continue;
							}
						}
					}
					IL_0512:
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append((char)value);
				}
				while (reader.Peek() != -1);
				throw new TinyJsonException("Invalid Json String");
			}
			throw new TinyJsonException("Invalid Json String");
		}
	}
}
