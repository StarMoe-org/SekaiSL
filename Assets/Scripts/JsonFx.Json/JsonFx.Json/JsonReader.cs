using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace JsonFx.Json
{
	public class JsonReader
	{
		private readonly JsonReaderSettings Settings = new JsonReaderSettings();

		private readonly string Source;

		private readonly int SourceLength;

		private int index;

		public JsonReader(string input)
			: this(input, new JsonReaderSettings())
		{
		}

		public JsonReader(string input, JsonReaderSettings settings)
		{
			Settings = settings;
			Source = input;
			SourceLength = Source.Length;
		}

		public object Deserialize(int start, global::System.Type type)
		{
			index = start;
			return Read(type, typeIsHint: false);
		}

		private object Read(global::System.Type expectedType, bool typeIsHint)
		{
			global::System.Type typeFromHandle = typeof(object);
			JsonToken jsonToken = Tokenize(allowUnquotedString: false);
			if ((uint)(jsonToken + -1) > 11u)
			{
				return null;
			}
			switch (jsonToken + -1)
			{
			case JsonToken.ArrayStart:
				return null;
			case JsonToken.ArrayEnd:
				return ReadObject(typeIsHint ? null : (((object)typeFromHandle != expectedType) ? expectedType : null));
			case JsonToken.String:
				return ReadArray(typeIsHint ? null : (((object)typeFromHandle != expectedType) ? expectedType : null));
			case JsonToken.Number:
				return ReadString(typeIsHint ? null : (((object)typeFromHandle != expectedType) ? expectedType : null));
			case JsonToken.NegativeInfinity:
				return ReadNumber(typeIsHint ? null : (((object)typeFromHandle != expectedType) ? expectedType : null));
			case JsonToken.PositiveInfinity:
			{
				int num6 = index;
				index = "-Infinity".Length + num6;
				return double.NegativeInfinity;
			}
			case JsonToken.NaN:
			{
				int num5 = index;
				index = "Infinity".Length + num5;
				return double.PositiveInfinity;
			}
			case JsonToken.True:
			{
				int num4 = index;
				index = "NaN".Length + num4;
				return double.NaN;
			}
			case JsonToken.False:
			{
				int num3 = index;
				index = "true".Length + num3;
				return true;
			}
			case JsonToken.Null:
			{
				int num2 = index;
				index = "false".Length + num2;
				return false;
			}
			case JsonToken.Undefined:
			{
				string text = "null";
				int num = index;
				index = text.Length + num;
				return null;
			}
			default:
			{
				string text = "undefined";
				int num = index;
				index = text.Length + num;
				return null;
			}
			}
		}

		private object ReadObject(global::System.Type objectType)
		{
			int num3;
			string message2;
			if (Source[index] == '{')
			{
				object obj;
				global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> dictionary;
				global::System.Type type;
				global::System.Type type3;
				string format;
				if (objectType is not null)
				{
					obj = Settings.Coercion.InstantiateObject(objectType, out var memberMap);
					if (memberMap != null)
					{
						dictionary = memberMap;
						type = null;
					}
					else
					{
						global::System.Type type2 = objectType.GetInterface("System.Collections.Generic.IDictionary`2");
						if (type2 is null)
						{
							dictionary = memberMap;
							type = null;
						}
						else
						{
							global::System.Type[] genericArguments = type2.GetGenericArguments();
							if (genericArguments.Length != 2)
							{
								dictionary = memberMap;
								type = null;
							}
							else
							{
								if ((object)genericArguments[0] != typeof(string))
								{
									type3 = objectType;
									format = "Types which implement Generic IDictionary<TKey, TValue> need to have string keys to be deserialized. ({0})";
									throw new JsonDeserializationException(string.Format(format, type3), index);
								}
								if ((object)genericArguments[1] == typeof(object))
								{
									dictionary = memberMap;
									type = null;
								}
								else
								{
									type = genericArguments[1];
									dictionary = memberMap;
								}
							}
						}
					}
				}
				else
				{
					global::System.Collections.Generic.Dictionary<string, object> dictionary2 = new global::System.Collections.Generic.Dictionary<string, object>();
					dictionary = null;
					obj = dictionary2;
					type = null;
				}
				type3 = objectType;
				JsonToken jsonToken;
				while (true)
				{
					int sourceLength = SourceLength;
					int num = index;
					index = num + 1;
					int num2;
					string message;
					TypeCoercionUtility coercion;
					global::System.Collections.IDictionary dictionary4;
					string typeInfo;
					if (num + 1 >= sourceLength)
					{
						num2 = num + 1;
						message = "Unterminated JSON object.";
					}
					else
					{
						jsonToken = Tokenize(Settings.AllowUnquotedObjectKeys);
						string text;
						if (jsonToken != JsonToken.String)
						{
							if (jsonToken != JsonToken.UnquotedName)
							{
								break;
							}
							text = ReadUnquotedKey();
						}
						else
						{
							object obj2 = ReadString(null);
							if (obj2 == null)
							{
								text = null;
							}
							else
							{
								if (!(obj2 is string))
								{
									throw new global::System.InvalidCastException();
								}
								text = obj2 as string;
							}
						}
						global::System.Type type4;
						global::System.Reflection.MemberInfo memberInfo2;
						if (type is null && dictionary != null)
						{
							type4 = TypeCoercionUtility.GetMemberInfo(dictionary, text, out var memberInfo);
							memberInfo2 = memberInfo;
						}
						else
						{
							type4 = type;
							memberInfo2 = null;
						}
						JsonToken jsonToken2 = Tokenize(allowUnquotedString: false);
						num2 = index;
						if (jsonToken2 == JsonToken.NameDelim)
						{
							int sourceLength2 = SourceLength;
							index = num2 + 1;
							if (num2 + 1 < sourceLength2)
							{
								object obj3 = Read(type4, typeIsHint: false);
								if (obj is global::System.Collections.IDictionary)
								{
									if (type3 is null && Settings.IsTypeHintName(text))
									{
										coercion = Settings.Coercion;
										if (coercion == null)
										{
											throw new global::System.NullReferenceException();
										}
										if (obj != null)
										{
											dictionary4 = obj as global::System.Collections.IDictionary;
											if (dictionary4 == null)
											{
												throw new global::System.InvalidCastException();
											}
											if (obj3 == null)
											{
												typeInfo = null;
												goto IL_05c8;
											}
										}
										else
										{
											if (obj3 == null)
											{
												dictionary4 = null;
												typeInfo = null;
												goto IL_05c8;
											}
											dictionary4 = null;
										}
										typeInfo = obj3 as string;
										goto IL_05c8;
									}
									if (obj == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (!(obj is global::System.Collections.IDictionary))
									{
										throw new global::System.InvalidCastException();
									}
									if (!(obj is global::System.Collections.IDictionary dictionary6))
									{
										throw new global::System.InvalidCastException();
									}
									dictionary6[text] = obj3;
								}
								else
								{
									if (type3.GetInterface("System.Collections.Generic.IDictionary`2") is not null)
									{
										format = "Types which implement Generic IDictionary<TKey, TValue> also need to implement IDictionary to be deserialized. ({0})";
										throw new JsonDeserializationException(string.Format(format, type3), index);
									}
									Settings.Coercion.SetMemberValue(obj, type4, memberInfo2, obj3);
								}
								goto IL_06c8;
							}
							num2++;
							message = "Unterminated JSON object.";
						}
						else
						{
							message = "Expected JSON object property name delimiter.";
						}
					}
					throw new JsonDeserializationException(message, num2);
					IL_06c8:
					JsonToken jsonToken3 = Tokenize(allowUnquotedString: false);
					if (jsonToken3 == JsonToken.ValueDelim)
					{
						continue;
					}
					num2 = index;
					if (jsonToken3 == JsonToken.ObjectEnd)
					{
						index = num2 + 1;
						return obj;
					}
					message = "Unterminated JSON object.";
					throw new JsonDeserializationException(message, num2);
					IL_05c8:
					obj = coercion.ProcessTypeHint(dictionary4, typeInfo, out var objectType2, out var memberMap2);
					dictionary = memberMap2;
					type3 = objectType2;
					goto IL_06c8;
				}
				if (jsonToken == JsonToken.ObjectEnd)
				{
					index++;
					return obj;
				}
				num3 = index;
				message2 = "Expected JSON object property name.";
			}
			else
			{
				num3 = index;
				message2 = "Expected JSON object.";
			}
			throw new JsonDeserializationException(message2, num3);
		}

		private global::System.Collections.IEnumerable ReadArray(global::System.Type arrayType)
		{
			if (Source[index] == '[')
			{
				global::System.Type type;
				if (arrayType is not null)
				{
					if (arrayType.HasElementType)
					{
						type = arrayType.GetElementType();
					}
					else if (!arrayType.IsGenericType)
					{
						type = null;
					}
					else
					{
						global::System.Type[] genericArguments = arrayType.GetGenericArguments();
						type = ((genericArguments.Length == 1) ? genericArguments[0] : null);
					}
				}
				else
				{
					type = null;
				}
				global::System.Collections.ArrayList arrayList = new global::System.Collections.ArrayList();
				bool flag = arrayType is not null;
				int num3;
				while (true)
				{
					int sourceLength = SourceLength;
					int num = index;
					index = num + 1;
					if (num + 1 < sourceLength)
					{
						if (Tokenize(allowUnquotedString: false) != JsonToken.ArrayEnd)
						{
							object obj = Read(type, arrayType is null);
							int num2 = arrayList.Add(obj);
							if (obj == null)
							{
								type = ((type is not null) ? ((!type.IsValueType) ? type : null) : null);
							}
							else if (type is not null && !type.IsAssignableFrom(obj.GetType()))
							{
								if (obj.GetType().IsAssignableFrom(type))
								{
									type = obj.GetType();
									goto IL_0320;
								}
								type = null;
							}
							else if (!flag)
							{
								type = obj.GetType();
							}
							flag = true;
							goto IL_0320;
						}
						num3 = index;
						goto IL_0387;
					}
					num3 = num + 1;
					break;
					IL_0320:
					JsonToken jsonToken = Tokenize(allowUnquotedString: false);
					if (jsonToken == JsonToken.ValueDelim)
					{
						continue;
					}
					num3 = index;
					if (jsonToken != JsonToken.ArrayEnd)
					{
						break;
					}
					IL_0387:
					index = num3 + 1;
					if (type is not null)
					{
						if ((object)type == typeof(object))
						{
							return arrayList.ToArray();
						}
						return arrayList.ToArray(type);
					}
					return arrayList.ToArray();
				}
				throw new JsonDeserializationException("Unterminated JSON array.", num3);
			}
			throw new JsonDeserializationException("Expected JSON array.", index);
		}

		private string ReadUnquotedKey()
		{
			int num = index;
			index = num + 1;
			while (Tokenize(allowUnquotedString: true) == JsonToken.UnquotedName)
			{
				index++;
			}
			return Source.Substring(num, index - num);
		}

		private object ReadString(global::System.Type expectedType)
		{
			int num;
			string message;
			if (Source[index] != '"' && Source[index] != '\'')
			{
				num = index;
				message = "Expected JSON string.";
			}
			else
			{
				char c = Source[index];
				int sourceLength = SourceLength;
				int num2 = index;
				index = num2 + 1;
				if (num2 + 1 >= sourceLength)
				{
					throw new JsonDeserializationException("Unterminated JSON string.", num2 + 1);
				}
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int num3 = num2 + 1;
				int num5;
				while (true)
				{
					char c2 = Source[index];
					string source = Source;
					int num4 = index;
					char value;
					global::System.Text.StringBuilder stringBuilder5;
					if (c2 != c)
					{
						if (source[num4] != '\\')
						{
							int sourceLength2 = SourceLength;
							num5 = index;
							index = num5 + 1;
							if (num5 + 1 >= sourceLength2)
							{
								break;
							}
							continue;
						}
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(Source, num3, index - num3);
						int sourceLength3 = SourceLength;
						int num6 = index;
						index = num6 + 1;
						if (num6 + 1 >= sourceLength3)
						{
							throw new JsonDeserializationException("Unterminated JSON string.", num6 + 1);
						}
						char c3 = Source[num6 + 1];
						if ((uint)c3 > 98u)
						{
							if ((uint)(c3 + -110) <= 7u)
							{
								switch (c3 + -110)
								{
								case 7:
									break;
								case 6:
									value = '\t';
									stringBuilder5 = stringBuilder.Append(value);
									goto IL_05a2;
								case 4:
									value = '\r';
									stringBuilder5 = stringBuilder.Append(value);
									goto IL_05a2;
								default:
									value = '\n';
									stringBuilder5 = stringBuilder.Append(value);
									goto IL_05a2;
								case 1:
								case 2:
								case 3:
								case 5:
									value = Source[index];
									stringBuilder5 = stringBuilder.Append(value);
									goto IL_05a2;
								}
								int sourceLength4 = SourceLength;
								int num7 = index;
								if (num7 + 4 < sourceLength4 && int.TryParse(Source.Substring(num7 + 1, 4), global::System.Globalization.NumberStyles.AllowHexSpecifier, global::System.Globalization.NumberFormatInfo.InvariantInfo, out var result))
								{
									global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(char.ConvertFromUtf32(result));
									index += 4;
									goto IL_05a2;
								}
							}
							else if (c3 == 'f')
							{
								value = '\f';
								stringBuilder5 = stringBuilder.Append(value);
								goto IL_05a2;
							}
						}
						else
						{
							if (c3 == '0')
							{
								goto IL_05a2;
							}
							if (c3 == 'b')
							{
								value = '\b';
								stringBuilder5 = stringBuilder.Append(value);
								goto IL_05a2;
							}
						}
						value = Source[index];
					}
					else
					{
						global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(source, num3, num4 - num3);
						index++;
						if (expectedType is not null)
						{
							if ((object)typeof(string) == expectedType)
							{
								return stringBuilder.ToString();
							}
							return Settings.Coercion.CoerceType(expectedType, stringBuilder.ToString());
						}
						return stringBuilder.ToString();
					}
					stringBuilder5 = stringBuilder.Append(value);
					IL_05a2:
					int sourceLength5 = SourceLength;
					int num8 = index;
					index = num8 + 1;
					if (num8 + 1 < sourceLength5)
					{
						num3 = num8 + 1;
						continue;
					}
					throw new JsonDeserializationException("Unterminated JSON string.", num8 + 1);
				}
				num = num5 + 1;
				message = "Unterminated JSON string.";
			}
			throw new JsonDeserializationException(message, num);
		}

		private object ReadNumber(global::System.Type expectedType)
		{
			int num = index;
			int num3;
			if (Source[num] == '-')
			{
				int sourceLength = SourceLength;
				int num2 = index;
				index = num2 + 1;
				if (num2 + 1 >= sourceLength)
				{
					num3 = num2 + 1;
				}
				else
				{
					if (char.IsDigit(Source[num2 + 1]))
					{
						goto IL_0104;
					}
					num3 = index;
				}
				throw new JsonDeserializationException("Illegal JSON number.", num3);
			}
			IL_0104:
			int sourceLength2 = SourceLength;
			int num4 = index;
			if (num4 < sourceLength2)
			{
				while (true)
				{
					bool flag = char.IsDigit(Source[num4]);
					num4 = index;
					if (flag)
					{
						sourceLength2 = SourceLength;
						index = num4 + 1;
						if (num4 + 1 < sourceLength2)
						{
							num4++;
							continue;
						}
						num4++;
						break;
					}
					sourceLength2 = SourceLength;
					break;
				}
			}
			int num6;
			bool flag3;
			if (num4 < sourceLength2)
			{
				if (Source[num4] == '.')
				{
					int sourceLength3 = SourceLength;
					int num5 = index;
					index = num5 + 1;
					if (num5 + 1 >= sourceLength3)
					{
						num3 = num5 + 1;
					}
					else
					{
						bool flag2 = char.IsDigit(Source[num5 + 1]);
						num3 = index;
						if (flag2)
						{
							if (num3 < SourceLength)
							{
								while (true)
								{
									if (!char.IsDigit(Source[num3]))
									{
										num6 = -1;
										flag3 = true;
										break;
									}
									int sourceLength4 = SourceLength;
									int num7 = index;
									index = num7 + 1;
									if (num7 + 1 < sourceLength4)
									{
										num3 = num7 + 1;
										continue;
									}
									num6 = -1;
									flag3 = true;
									break;
								}
							}
							else
							{
								num6 = -1;
								flag3 = true;
							}
							goto IL_0459;
						}
					}
					throw new JsonDeserializationException("Illegal JSON number.", num3);
				}
				num6 = 0;
				flag3 = false;
			}
			else
			{
				num6 = 0;
				flag3 = false;
			}
			IL_0459:
			int sourceLength5 = SourceLength;
			int num9 = index;
			bool flag4;
			if (num9 < sourceLength5)
			{
				if (Source[num9] != 'e' && Source[index] != 'E')
				{
					flag4 = false;
				}
				else
				{
					int sourceLength6 = SourceLength;
					int num10 = index;
					index = num10 + 1;
					if (num10 + 1 >= sourceLength6)
					{
						num3 = num10 + 1;
						throw new JsonDeserializationException("Illegal JSON number.", num3);
					}
					string source;
					int num11;
					int num8;
					if (Source[num10 + 1] != '-' && Source[index] != '+')
					{
						source = Source;
						num11 = index;
					}
					else
					{
						int sourceLength7 = SourceLength;
						int num12 = index;
						index = num12 + 1;
						if (num12 + 1 >= sourceLength7)
						{
							num8 = num12 + 1;
							throw new JsonDeserializationException("Illegal JSON number.", num8);
						}
						source = Source;
						num11 = num12 + 1;
					}
					if (!char.IsDigit(source[num11]))
					{
						num8 = index;
						throw new JsonDeserializationException("Illegal JSON number.", num8);
					}
					int sourceLength8 = SourceLength;
					int num13 = index;
					if (num13 < sourceLength8)
					{
						while (char.IsDigit(Source[num13]))
						{
							int sourceLength9 = SourceLength;
							int num14 = index;
							index = num14 + 1;
							if (num14 + 1 >= sourceLength9)
							{
								break;
							}
							num13 = num14 + 1;
						}
					}
					bool flag5 = int.TryParse(Source.Substring(num10 + 1, index - (num10 + 1)), global::System.Globalization.NumberStyles.Integer, global::System.Globalization.NumberFormatInfo.InvariantInfo, out var _);
					flag4 = true;
				}
			}
			else
			{
				flag4 = false;
			}
			string s = Source.Substring(num, index - num);
			if (num6 - num + num9 <= 18 && !flag3 && !flag4)
			{
				decimal num15 = decimal.Parse(s, global::System.Globalization.NumberStyles.Integer, global::System.Globalization.NumberFormatInfo.InvariantInfo);
				if (expectedType is null)
				{
					decimal num16 = 0m;
					if (num15 >= -2147483648m)
					{
						decimal num17 = 0m;
						if (num15 <= 2147483647m)
						{
							return (int)num15;
						}
					}
					decimal num18 = 0m;
					if (num15 >= -9223372036854775808m)
					{
						decimal num19 = 0m;
						if (!(num15 <= 9223372036854775807m))
						{
							return num15;
						}
						return (long)num15;
					}
					return num15;
				}
				return Settings.Coercion.CoerceType(expectedType, num15);
			}
			global::System.Type typeFromHandle = typeof(decimal);
			global::System.Globalization.NumberFormatInfo invariantInfo = global::System.Globalization.NumberFormatInfo.InvariantInfo;
			if ((object)typeFromHandle != expectedType)
			{
				double num20 = double.Parse(s, global::System.Globalization.NumberStyles.Float, invariantInfo);
				if (expectedType is not null)
				{
					return Settings.Coercion.CoerceType(expectedType, num20);
				}
				return num20;
			}
			return decimal.Parse(s, global::System.Globalization.NumberStyles.Float, invariantInfo);
		}

		public static T Deserialize<T>(string value)
		{
			object obj = Deserialize(value, 0, typeof(T));
			T val;
			if (obj != null)
			{
				val = (T)((obj is T) ? obj : null);
				if (val == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = default;
			}
			return val;
		}

		public static object Deserialize(string value, int start, global::System.Type type)
		{
			JsonReader jsonReader = new JsonReader(value);
			jsonReader.index = start;
			return jsonReader.Read(type, typeIsHint: false);
		}

		private JsonToken Tokenize()
		{
			return Tokenize(allowUnquotedString: false);
		}

		private JsonToken Tokenize(bool allowUnquotedString)
		{
			int sourceLength = SourceLength;
			int num = index;
			int sourceLength6;
			int num7;
			if (num < sourceLength)
			{
				while (char.IsWhiteSpace(Source[num]))
				{
					int sourceLength2 = SourceLength;
					int num2 = index;
					index = num2 + 1;
					if (num2 + 1 < sourceLength2)
					{
						num = num2 + 1;
						continue;
					}
					return JsonToken.End;
				}
				if (Source[index] != "/*"[0])
				{
					goto IL_060f;
				}
				int sourceLength3 = SourceLength;
				int num3 = index;
				string message;
				if (num3 + 1 < sourceLength3)
				{
					string source = Source;
					index = num3 + 1;
					if (source[num3 + 1] == "/*"[1])
					{
						int sourceLength4 = SourceLength;
						int num4 = index;
						index = num4 + 1;
						if (num4 + 2 < sourceLength4)
						{
							int num5 = num4 + 1;
							while (Source[num5] != "*/"[0] || Source[index + 1] != "*/"[1])
							{
								int sourceLength5 = SourceLength;
								int num6 = index;
								index = num6 + 1;
								if (num6 + 2 >= sourceLength5)
								{
									num3 = num4 + -1;
									message = "Unterminated comment block.";
									throw new JsonDeserializationException(message, num3);
								}
								num5 = num6 + 1;
							}
							sourceLength6 = SourceLength;
							num7 = index + 2;
							goto IL_05b2;
						}
						num3 = num4 + -1;
						message = "Unterminated comment block.";
					}
					else
					{
						char c = Source[index];
						char c2 = "//"[1];
						num3 = index;
						if (c == c2)
						{
							index = num3 + 1;
							int num8 = num3 + 1;
							while ((uint)"\r\n".IndexOf(Source[num8]) >> 31 << 31 != 0)
							{
								int sourceLength7 = SourceLength;
								int num9 = index;
								index = num9 + 1;
								if (num9 + 1 < sourceLength7)
								{
									num8 = num9 + 1;
									continue;
								}
								return JsonToken.End;
							}
							goto IL_053d;
						}
						message = "Illegal JSON sequence.";
					}
				}
				else
				{
					message = "Illegal JSON sequence.";
				}
				throw new JsonDeserializationException(message, num3);
			}
			return JsonToken.End;
			IL_060f:
			if (Source[index] == '+')
			{
				int sourceLength8 = SourceLength;
				int num10 = index;
				index = num10 + 1;
				if (num10 + 1 >= sourceLength8)
				{
					return JsonToken.End;
				}
			}
			char c3 = Source[index];
			if ((uint)c3 > 44u)
			{
				if (c3 > '\\')
				{
					if (c3 == ']')
					{
						return JsonToken.ArrayEnd;
					}
					if (c3 == '{')
					{
						return JsonToken.ObjectStart;
					}
					if (c3 == '}')
					{
						return JsonToken.ObjectEnd;
					}
				}
				else
				{
					if (c3 == ':')
					{
						return JsonToken.NameDelim;
					}
					if (c3 == '[')
					{
						return JsonToken.ArrayStart;
					}
				}
			}
			else
			{
				if (c3 == '"')
				{
					return JsonToken.String;
				}
				if (c3 == '\'')
				{
					return JsonToken.String;
				}
				if (c3 == ',')
				{
					return JsonToken.ValueDelim;
				}
			}
			if (!char.IsDigit(Source[index]))
			{
				if (Source[index] == '-')
				{
					int sourceLength9 = SourceLength;
					int num11 = index;
					if (num11 + 1 < sourceLength9 && char.IsDigit(Source[num11 + 1]))
					{
						return JsonToken.Number;
					}
				}
				if (MatchLiteral("false"))
				{
					return JsonToken.False;
				}
				if (MatchLiteral("true"))
				{
					return JsonToken.True;
				}
				if (MatchLiteral("null"))
				{
					return JsonToken.Null;
				}
				if (MatchLiteral("NaN"))
				{
					return JsonToken.NaN;
				}
				if (MatchLiteral("Infinity"))
				{
					return JsonToken.PositiveInfinity;
				}
				if (MatchLiteral("-Infinity"))
				{
					return JsonToken.NegativeInfinity;
				}
				bool flag = MatchLiteral("undefined");
				if (flag)
				{
					return flag ? JsonToken.Undefined : JsonToken.UnquotedName;
				}
				if (allowUnquotedString)
				{
					return flag ? JsonToken.Undefined : JsonToken.UnquotedName;
				}
				throw new JsonDeserializationException("Illegal JSON sequence.", index);
			}
			return JsonToken.Number;
			IL_05b2:
			index = num7;
			if (!(num7 < sourceLength6))
			{
				return JsonToken.End;
			}
			IL_053d:
			if (!char.IsWhiteSpace(Source[index]))
			{
				goto IL_060f;
			}
			sourceLength6 = SourceLength;
			num7 = index + 1;
			goto IL_05b2;
		}

		private bool MatchLiteral(string literal)
		{
			int length = literal.Length;
			if (length >= 1)
			{
				int num = index;
				int num2 = 0;
				while (true)
				{
					if (num + num2 >= SourceLength)
					{
						return true;
					}
					if (literal[num2] != Source[num + num2])
					{
						break;
					}
					if (length != num2 + 1)
					{
						num2++;
						continue;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}
}
