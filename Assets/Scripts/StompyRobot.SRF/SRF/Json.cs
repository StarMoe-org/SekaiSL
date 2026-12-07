using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace SRF
{
	public static class Json
	{
		private sealed class Parser : global::System.IDisposable
		{
			private enum TOKEN
			{
				NONE,
				CURLY_OPEN,
				CURLY_CLOSE,
				SQUARED_OPEN,
				SQUARED_CLOSE,
				COLON,
				COMMA,
				STRING,
				NUMBER,
				TRUE,
				FALSE,
				NULL
			}

			private const string WORD_BREAK = "{}[],:\"";

			private global::System.IO.StringReader json;

			private char PeekChar => global::System.Convert.ToChar(json.Peek());

			private char NextChar => global::System.Convert.ToChar(json.Read());

			private string NextWord
			{
				get
				{
					global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
					while (!IsWordBreak(PeekChar))
					{
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(NextChar);
						if (json.Peek() == -1)
						{
							break;
						}
					}
					return stringBuilder.ToString();
				}
			}

			private TOKEN NextToken
			{
				get
				{
					EatWhitespace();
					if (json.Peek() != -1)
					{
						char peekChar = PeekChar;
						if ((uint)peekChar <= 91u)
						{
							if ((uint)(peekChar + -34) <= 24u)
							{
								switch (peekChar + -34)
								{
								case 24:
									return TOKEN.COLON;
								case 11:
								case 14:
								case 15:
								case 16:
								case 17:
								case 18:
								case 19:
								case 20:
								case 21:
								case 22:
								case 23:
									return TOKEN.NUMBER;
								case 10:
								{
									int num = json.Read();
									return TOKEN.COMMA;
								}
								default:
									return TOKEN.STRING;
								case 1:
								case 2:
								case 3:
								case 4:
								case 5:
								case 6:
								case 7:
								case 8:
								case 9:
								case 12:
								case 13:
									break;
								}
							}
							else if (peekChar == '[')
							{
								return TOKEN.SQUARED_OPEN;
							}
						}
						else
						{
							if (peekChar == ']')
							{
								int num2 = json.Read();
								return TOKEN.SQUARED_CLOSE;
							}
							if (peekChar == '{')
							{
								return TOKEN.CURLY_OPEN;
							}
							if (peekChar == '}')
							{
								int num3 = json.Read();
								return TOKEN.CURLY_CLOSE;
							}
						}
						int result;
						switch (NextWord)
						{
						case "false":
							return TOKEN.FALSE;
						case "true":
							return TOKEN.TRUE;
						case "null":
							result = 11;
							break;
						default:
							result = 0;
							break;
						}
						return (TOKEN)result;
					}
					return TOKEN.NONE;
				}
			}

			private Parser(string jsonString)
			{
				json = new global::System.IO.StringReader(jsonString);
			}

			public void Dispose()
			{
				json.Dispose();
				json = null;
			}

			public static bool IsWordBreak(char c)
			{
				if (char.IsWhiteSpace(c))
				{
					return true;
				}
				return "{}[],:\"".IndexOf(c) != -1;
			}

			public static object Parse(string jsonString)
			{
				Parser parser = new Parser(jsonString);
				object result;
				global::System.Exception ex2;
				try
				{
					result = parser.ParseByToken(parser.NextToken);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (parser != null)
					{
						result = null;
						goto IL_0071;
					}
					result = null;
					goto IL_0080;
				}
				ex2 = null;
				goto IL_0071;
				IL_0080:
				if (ex2 == null)
				{
					return result;
				}
				throw ex2;
				IL_0071:
				((global::System.IDisposable)parser).Dispose();
				goto IL_0080;
			}

			private global::System.Collections.Generic.Dictionary<string, object> ParseObject()
			{
				global::System.Collections.Generic.Dictionary<string, object> dictionary = new global::System.Collections.Generic.Dictionary<string, object>();
				int num = json.Read();
				while (true)
				{
					TOKEN nextToken = NextToken;
					if (nextToken == TOKEN.COMMA)
					{
						continue;
					}
					string text;
					switch (nextToken)
					{
					default:
						text = ParseString();
						if (text == null)
						{
							dictionary = null;
							break;
						}
						if (NextToken == TOKEN.COLON)
						{
							goto IL_00e5;
						}
						dictionary = null;
						break;
					case TOKEN.NONE:
						dictionary = null;
						break;
					case TOKEN.CURLY_CLOSE:
						break;
					}
					break;
					IL_00e5:
					int num2 = json.Read();
					dictionary[text] = ParseByToken(NextToken);
				}
				return dictionary;
			}

			private global::System.Collections.Generic.List<object> ParseArray()
			{
				global::System.Collections.Generic.List<object> list = new global::System.Collections.Generic.List<object>();
				int num = json.Read();
				while (true)
				{
					TOKEN nextToken = NextToken;
					if (nextToken == TOKEN.COMMA)
					{
						continue;
					}
					switch (nextToken)
					{
					default:
						goto IL_0084;
					case TOKEN.NONE:
						list = null;
						break;
					case TOKEN.SQUARED_CLOSE:
						break;
					}
					break;
					IL_0084:
					list.Add(ParseByToken(nextToken));
				}
				return list;
			}

			private object ParseValue()
			{
				return ParseByToken(NextToken);
			}

			private object ParseByToken(TOKEN token)
			{
				if ((uint)(token + -1) > 9u)
				{
					return null;
				}
				return (token + -1) switch
				{
					TOKEN.CURLY_OPEN => null, 
					TOKEN.SQUARED_OPEN => null, 
					TOKEN.SQUARED_CLOSE => null, 
					TOKEN.COLON => null, 
					TOKEN.TRUE => false, 
					TOKEN.NUMBER => true, 
					TOKEN.STRING => ParseNumber(), 
					TOKEN.COMMA => ParseString(), 
					TOKEN.CURLY_CLOSE => ParseArray(), 
					_ => ParseObject(), 
				};
			}

			private string ParseString()
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int num = json.Read();
				if (json.Peek() != -1)
				{
					do
					{
						char c = NextChar;
						if (c != '\\')
						{
							if (c == '"')
							{
								return stringBuilder.ToString();
							}
						}
						else
						{
							if (json.Peek() == -1)
							{
								return stringBuilder.ToString();
							}
							c = NextChar;
							if ((uint)c <= 92u)
							{
								if ((uint)(c + -34) > 58u || (((1L << c + -34) & 1L) | (long)((((ulong)(1L << c + -34) >> 13) & 1L) << 13) | (long)((((ulong)(1L << c + -34) >> 58) & 1L) << 58)) == 0L)
								{
									continue;
								}
							}
							else if ((uint)c <= 102u)
							{
								if (c != 'b')
								{
									if (c != 'f')
									{
										continue;
									}
									c = '\f';
								}
								else
								{
									c = '\b';
								}
							}
							else
							{
								if ((uint)(c + -110) > 7u)
								{
									continue;
								}
								switch (c + -110)
								{
								case 7:
								{
									char[] array = new char[4];
									long num2 = 0L;
									while (true)
									{
										array[(nint)num2] = NextChar;
										if (num2 + 1L == 4L)
										{
											break;
										}
										num2++;
									}
									c = (char)(global::System.Convert.ToInt32(new string(array), 16) & 0xFFFF);
									break;
								}
								case 6:
									c = '\t';
									break;
								case 4:
									c = '\r';
									break;
								default:
									c = '\n';
									break;
								case 1:
								case 2:
								case 3:
								case 5:
									continue;
								}
							}
						}
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(c);
					}
					while (json.Peek() != -1);
					return stringBuilder.ToString();
				}
				return stringBuilder.ToString();
			}

			private object ParseNumber()
			{
				string nextWord = NextWord;
				if (nextWord.IndexOf('.') != -1)
				{
					bool flag = double.TryParse(nextWord, out var result);
					return result;
				}
				bool flag2 = long.TryParse(nextWord, out var result2);
				return result2;
			}

			private void EatWhitespace()
			{
				while (char.IsWhiteSpace(PeekChar))
				{
					int num = json.Read();
					if (json.Peek() == -1)
					{
						break;
					}
				}
			}
		}

		private sealed class Serializer
		{
			private global::System.Text.StringBuilder builder;

			private Serializer()
			{
				builder = new global::System.Text.StringBuilder();
			}

			public static string Serialize(object obj)
			{
				Serializer serializer = new Serializer();
				serializer.SerializeValue(obj);
				return serializer.builder.ToString();
			}

			private void SerializeValue(object value)
			{
				global::System.Text.StringBuilder stringBuilder;
				string value2;
				if (value != null)
				{
					string str;
					if (!(value is string))
					{
						if (value is bool)
						{
							stringBuilder = builder;
							value2 = (((bool)value) ? "true" : "false");
							goto IL_019a;
						}
						if (value is global::System.Collections.IList anArray)
						{
							SerializeArray(anArray);
							return;
						}
						if (value is global::System.Collections.IDictionary obj)
						{
							SerializeObject(obj);
							return;
						}
						if (!(value is char))
						{
							SerializeOther(value);
							return;
						}
						str = new string((char)value, 1);
					}
					else
					{
						str = value as string;
					}
					SerializeString(str);
					return;
				}
				stringBuilder = builder;
				value2 = "null";
				IL_019a:
				stringBuilder.Append(value2);
			}

			private void SerializeObject(global::System.Collections.IDictionary obj)
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append('{');
				global::System.Collections.IEnumerator enumerator = obj.Keys.GetEnumerator();
				try
				{
					bool flag = true;
					while (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						if (!flag)
						{
							global::System.Text.StringBuilder stringBuilder2 = builder.Append(',');
						}
						SerializeString(current.ToString());
						global::System.Text.StringBuilder stringBuilder3 = builder.Append(':');
						SerializeValue(obj[current]);
						flag = false;
					}
				}
				finally
				{
					global::System.IDisposable disposable = enumerator as global::System.IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				builder.Append('}');
			}

			private void SerializeArray(global::System.Collections.IList anArray)
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append('[');
				global::System.Collections.IEnumerator enumerator = anArray.GetEnumerator();
				try
				{
					bool flag = true;
					while (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						if (!flag)
						{
							global::System.Text.StringBuilder stringBuilder2 = builder.Append(',');
						}
						SerializeValue(current);
						flag = false;
					}
				}
				finally
				{
					global::System.IDisposable disposable = enumerator as global::System.IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				builder.Append(']');
			}

			private void SerializeString(string str)
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append('"');
				char[] array = str.ToCharArray();
				if (array.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						char c = array[(nint)num];
						global::System.Text.StringBuilder stringBuilder2;
						string value;
						global::System.Text.StringBuilder stringBuilder3;
						if ((uint)(c + -8) <= 5u)
						{
							switch (c + -8)
							{
							case 5:
								break;
							case 4:
								stringBuilder2 = builder;
								value = "\\f";
								stringBuilder3 = stringBuilder2.Append(value);
								goto IL_028a;
							case 2:
								stringBuilder2 = builder;
								value = "\\n";
								stringBuilder3 = stringBuilder2.Append(value);
								goto IL_028a;
							case 1:
								stringBuilder2 = builder;
								value = "\\t";
								stringBuilder3 = stringBuilder2.Append(value);
								goto IL_028a;
							default:
								stringBuilder2 = builder;
								value = "\\b";
								stringBuilder3 = stringBuilder2.Append(value);
								goto IL_028a;
							case 3:
								goto IL_01c8;
							}
							stringBuilder2 = builder;
							value = "\\r";
						}
						else if (c != '\\')
						{
							if (c != '"')
							{
								goto IL_01c8;
							}
							stringBuilder2 = builder;
							value = "\\\"";
						}
						else
						{
							stringBuilder2 = builder;
							value = "\\\\";
						}
						stringBuilder3 = stringBuilder2.Append(value);
						goto IL_028a;
						IL_01c8:
						int num2 = global::System.Convert.ToInt32(c);
						global::System.Text.StringBuilder stringBuilder4 = builder;
						if ((uint)(num2 + -32) > 94u)
						{
							global::System.Text.StringBuilder stringBuilder5 = stringBuilder4.Append("\\u");
							stringBuilder2 = builder;
							value = num2.ToString("x4");
							stringBuilder3 = stringBuilder2.Append(value);
						}
						else
						{
							global::System.Text.StringBuilder stringBuilder6 = stringBuilder4.Append(c);
						}
						IL_028a:
						if (num + 1L >= array.Length)
						{
							break;
						}
						num++;
					}
				}
				global::System.Text.StringBuilder stringBuilder7 = builder.Append('"');
			}

			private void SerializeOther(object value)
			{
				if (!(value is float))
				{
					if (!(value is int) && !(value is uint) && !(value is long) && !(value is sbyte) && !(value is byte) && !(value is short) && !(value is ushort) && !(value is ulong))
					{
						if (!(value is double) && !(value is decimal))
						{
							SerializeString(value.ToString());
						}
						else
						{
							global::System.Text.StringBuilder stringBuilder = builder.Append(global::System.Convert.ToDouble(value).ToString("R", global::System.Globalization.CultureInfo.InvariantCulture));
						}
					}
					else
					{
						global::System.Text.StringBuilder stringBuilder2 = builder.Append(value);
					}
				}
				else
				{
					global::System.Text.StringBuilder stringBuilder = builder.Append(((float)value).ToString("R", global::System.Globalization.CultureInfo.InvariantCulture));
				}
			}
		}

		public static object Deserialize(string json)
		{
			if (json != null)
			{
				return Parser.Parse(json);
			}
			return null;
		}

		public static string Serialize(object obj)
		{
			return Serializer.Serialize(obj);
		}
	}
}
