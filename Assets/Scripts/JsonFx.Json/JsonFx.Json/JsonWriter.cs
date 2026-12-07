using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

namespace JsonFx.Json
{
	public class JsonWriter : global::System.IDisposable
	{
		private readonly global::System.IO.TextWriter Writer;

		private JsonWriterSettings settings;

		private int depth;

		public JsonWriter(global::System.Text.StringBuilder output)
			: this(output, new JsonWriterSettings())
		{
		}

		public JsonWriter(global::System.Text.StringBuilder output, JsonWriterSettings settings)
		{
			string paramName;
			if (output != null)
			{
				if (settings != null)
				{
					Writer = new global::System.IO.StringWriter(output, global::System.Globalization.CultureInfo.InvariantCulture);
					this.settings = settings;
					JsonWriterSettings jsonWriterSettings = this.settings;
					Writer.NewLine = jsonWriterSettings.NewLine;
					return;
				}
				paramName = "settings";
			}
			else
			{
				paramName = "output";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		public static string Serialize(object value)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			JsonWriter jsonWriter = new JsonWriter(stringBuilder);
			global::System.Exception ex2;
			try
			{
				jsonWriter.Write(value, isProperty: false);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (jsonWriter == null)
				{
					goto IL_0073;
				}
				goto IL_0064;
			}
			ex2 = null;
			goto IL_0064;
			IL_0073:
			if (ex2 == null)
			{
				return stringBuilder.ToString();
			}
			throw ex2;
			IL_0064:
			((global::System.IDisposable)jsonWriter).Dispose();
			goto IL_0073;
		}

		public void Write(object value)
		{
			Write(value, isProperty: false);
		}

		protected virtual void Write(object value, bool isProperty)
		{
			if (isProperty && settings.PrettyPrint)
			{
				Writer.Write(' ');
			}
			global::System.Type type;
			if (value != null)
			{
				if (value is IJsonSerializable)
				{
					try
					{
						if (isProperty)
						{
							int num = depth;
							JsonWriterSettings jsonWriterSettings = settings;
							depth = num + 1;
							if (num + 1 > jsonWriterSettings.MaxDepth)
							{
								throw new JsonSerializationException($"The maxiumum depth of {settings.MaxDepth} was exceeded. Check for cycles in object graph.");
							}
							WriteLine();
						}
						if (!(value is IJsonSerializable))
						{
							throw new global::System.InvalidCastException();
						}
						if (!(value is IJsonSerializable jsonSerializable3))
						{
							throw new global::System.InvalidCastException();
						}
						jsonSerializable3.WriteJson(this);
						return;
					}
					finally
					{
						if (isProperty)
						{
							depth += -1;
						}
					}
				}
				if (value is global::System.Enum)
				{
					Write(value as global::System.Enum);
					return;
				}
				type = value.GetType();
				global::System.TypeCode typeCode = global::System.Type.GetTypeCode(type);
				if ((uint)typeCode > 18u)
				{
					goto IL_058e;
				}
				switch (typeCode)
				{
				case global::System.TypeCode.String:
					break;
				case global::System.TypeCode.DateTime:
					Write((global::System.DateTime)value);
					return;
				case global::System.TypeCode.Decimal:
					Write((decimal)value);
					return;
				case global::System.TypeCode.Double:
					Write((double)value);
					return;
				case global::System.TypeCode.Single:
					Write((float)value);
					return;
				case global::System.TypeCode.UInt64:
					Write((ulong)value);
					return;
				case global::System.TypeCode.Int64:
					Write((long)value);
					return;
				case global::System.TypeCode.UInt32:
					Write((uint)value);
					return;
				case global::System.TypeCode.Int32:
					Write((int)value);
					return;
				case global::System.TypeCode.UInt16:
					Write((ushort)value);
					return;
				case global::System.TypeCode.Int16:
					Write((short)value);
					return;
				case global::System.TypeCode.Byte:
					Write((byte)value);
					return;
				case global::System.TypeCode.SByte:
					Write((sbyte)value);
					return;
				case global::System.TypeCode.Char:
					Write((char)value);
					return;
				case global::System.TypeCode.Boolean:
					Write((bool)value);
					return;
				case global::System.TypeCode.Object:
				case (global::System.TypeCode)17:
					goto IL_058e;
				default:
					goto IL_0c21;
				}
				if (!(value is string))
				{
					throw new global::System.InvalidCastException();
				}
				Write(value as string);
				return;
			}
			IL_0c21:
			Writer.Write("null");
			return;
			IL_058e:
			if (!(value is global::System.Guid))
			{
				if (value is global::System.Uri)
				{
					Write(value as global::System.Uri);
				}
				else if (!(value is global::System.TimeSpan))
				{
					if (!(value is global::System.Version))
					{
						if (value is global::System.Collections.IDictionary)
						{
							try
							{
								if (isProperty)
								{
									int num2 = depth;
									JsonWriterSettings jsonWriterSettings2 = settings;
									depth = num2 + 1;
									if (num2 + 1 > jsonWriterSettings2.MaxDepth)
									{
										throw new JsonSerializationException($"The maxiumum depth of {settings.MaxDepth} was exceeded. Check for cycles in object graph.");
									}
									WriteLine();
								}
								if (!(value is global::System.Collections.IDictionary value2))
								{
									throw new global::System.InvalidCastException();
								}
								WriteObject(value2);
								return;
							}
							finally
							{
								if (isProperty)
								{
									depth += -1;
								}
							}
						}
						if (type.GetInterface("System.Collections.Generic.IDictionary`2") is not null)
						{
							try
							{
								if (isProperty)
								{
									int num3 = depth;
									JsonWriterSettings jsonWriterSettings3 = settings;
									depth = num3 + 1;
									if (num3 + 1 > jsonWriterSettings3.MaxDepth)
									{
										throw new JsonSerializationException($"The maxiumum depth of {settings.MaxDepth} was exceeded. Check for cycles in object graph.");
									}
									WriteLine();
								}
								if (!(value is global::System.Collections.IEnumerable value3))
								{
									throw new global::System.InvalidCastException();
								}
								WriteDictionary(value3);
								return;
							}
							finally
							{
								if (isProperty)
								{
									depth += -1;
								}
							}
						}
						if (!(value is global::System.Collections.IEnumerable))
						{
							try
							{
								if (isProperty)
								{
									int num4 = depth;
									JsonWriterSettings jsonWriterSettings4 = settings;
									depth = num4 + 1;
									if (num4 + 1 > jsonWriterSettings4.MaxDepth)
									{
										throw new JsonSerializationException($"The maxiumum depth of {settings.MaxDepth} was exceeded. Check for cycles in object graph.");
									}
									WriteLine();
								}
								WriteObject(value, type);
								return;
							}
							finally
							{
								if (isProperty)
								{
									depth += -1;
								}
							}
						}
						if (!(value is global::System.Xml.XmlNode))
						{
							try
							{
								if (isProperty)
								{
									int num5 = depth;
									JsonWriterSettings jsonWriterSettings5 = settings;
									depth = num5 + 1;
									if (num5 + 1 > jsonWriterSettings5.MaxDepth)
									{
										throw new JsonSerializationException($"The maxiumum depth of {settings.MaxDepth} was exceeded. Check for cycles in object graph.");
									}
									WriteLine();
								}
								if (!(value is global::System.Collections.IEnumerable value4))
								{
									throw new global::System.InvalidCastException();
								}
								WriteArray(value4);
								return;
							}
							finally
							{
								if (isProperty)
								{
									depth += -1;
								}
							}
						}
						Write(value as global::System.Xml.XmlNode);
					}
					else
					{
						Write(value as global::System.Version);
					}
				}
				else
				{
					Write((global::System.TimeSpan)value);
				}
			}
			else
			{
				Write((global::System.Guid)value);
			}
		}

		public virtual void Write(global::System.DateTime value)
		{
			if (settings.DateTimeSerializer != null)
			{
				settings.DateTimeSerializer(this, value);
				return;
			}
			global::System.DateTime dateTime = value;
			global::System.DateTimeKind kind = dateTime.Kind;
			int num;
			if (kind + -1 == global::System.DateTimeKind.Unspecified)
			{
				num = 4;
			}
			else
			{
				if (kind + -1 != global::System.DateTimeKind.Utc)
				{
					goto IL_01e0;
				}
				num = 5;
			}
			if (num != 0)
			{
				if (((kind + -1 == global::System.DateTimeKind.Unspecified) ? 4 : ((kind + -1 == global::System.DateTimeKind.Utc) ? 5 : 0)) != 5)
				{
					if (((kind + -1 == global::System.DateTimeKind.Unspecified) ? 4 : ((kind + -1 == global::System.DateTimeKind.Utc) ? 5 : 0)) != 4)
					{
						return;
					}
				}
				else
				{
					dateTime = dateTime.ToUniversalTime();
				}
				Write($"{dateTime:s}Z");
				return;
			}
			IL_01e0:
			Write($"{dateTime:s}");
		}

		public virtual void Write(global::System.Guid value)
		{
			Write(((global::System.Guid)value).ToString("D"));
		}

		public virtual void Write(global::System.Enum value)
		{
			global::System.Type type = value.GetType();
			string value2;
			if (type.IsDefined(typeof(global::System.FlagsAttribute), inherit: true) && !global::System.Enum.IsDefined(type, value))
			{
				global::System.Enum[] flagList = GetFlagList(type, value);
				string[] array = new string[flagList.Length];
				if (flagList.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						array[(nint)num] = JsonNameAttribute.GetJsonName(flagList[(nint)num]);
						if (string.IsNullOrEmpty(array[(nint)num]))
						{
							array[(nint)num] = flagList[(nint)num].ToString("f");
						}
						if (num + 1L >= flagList.Length)
						{
							break;
						}
						num++;
					}
					value2 = string.Join(", ", array);
				}
				else
				{
					value2 = string.Join(", ", array);
				}
			}
			else
			{
				value2 = JsonNameAttribute.GetJsonName(value);
				if (string.IsNullOrEmpty(value2))
				{
					value2 = value.ToString("f");
				}
			}
			Write(value2);
		}

		public virtual void Write(string value)
		{
			if (value != null)
			{
				global::System.IO.TextWriter writer = Writer;
				int length = value.Length;
				writer.Write('"');
				int num2;
				if (length >= 1)
				{
					int num = 0;
					num2 = 0;
					while (true)
					{
						if (!((uint)value[num] >= 32u && (uint)value[num] <= 126u && value[num] != '<' && value[num] != '\t' && value[num] != '"' && value[num] != '\\'))
						{
							Writer.Write(value.Substring(num2, num - num2));
							char c = value[num];
							if ((uint)(c + -8) <= 5u)
							{
								global::System.IO.TextWriter writer2;
								string value2;
								switch (c + -8)
								{
								case 5:
									writer2 = Writer;
									value2 = "\\r";
									goto IL_02df;
								case 4:
									writer2 = Writer;
									value2 = "\\f";
									goto IL_02df;
								case 2:
									writer2 = Writer;
									value2 = "\\n";
									goto IL_02df;
								case 1:
									writer2 = Writer;
									value2 = "\\t";
									goto IL_02df;
								default:
									writer2 = Writer;
									value2 = "\\b";
									goto IL_02df;
								case 3:
									break;
									IL_02df:
									writer2.Write(value2);
									num2 = num + 1;
									goto IL_03ce;
								}
							}
							else if (c == '\\' || c == '"')
							{
								Writer.Write('\\');
								Writer.Write(value[num]);
								num2 = num + 1;
								goto IL_03ce;
							}
							Writer.Write("\\u{0:X4}", char.ConvertToUtf32(value, num));
							num2 = num + 1;
						}
						IL_03ce:
						if (num + 1 == length)
						{
							break;
						}
						num++;
						continue;
					}
				}
				else
				{
					num2 = 0;
				}
				Writer.Write(value.Substring(num2, length - num2));
				Writer.Write('"');
			}
			else
			{
				Writer.Write("null");
			}
		}

		public virtual void Write(bool value)
		{
			Writer.Write((!value) ? "false" : "true");
		}

		public virtual void Write(byte value)
		{
			Writer.Write("{0:g}", value);
		}

		public virtual void Write(sbyte value)
		{
			Writer.Write("{0:g}", value);
		}

		public virtual void Write(short value)
		{
			Writer.Write("{0:g}", value);
		}

		public virtual void Write(ushort value)
		{
			Writer.Write("{0:g}", value);
		}

		public virtual void Write(int value)
		{
			Writer.Write("{0:g}", value);
		}

		public virtual void Write(uint value)
		{
			if (InvalidIeee754(value))
			{
				Write(((uint)value).ToString("g"));
			}
			else
			{
				Writer.Write("{0:g}", value);
			}
		}

		public virtual void Write(long value)
		{
			if (InvalidIeee754(value))
			{
				Write(((long)value).ToString("g"));
			}
			else
			{
				Writer.Write("{0:g}", value);
			}
		}

		public virtual void Write(ulong value)
		{
			if (InvalidIeee754(value))
			{
				Write(((ulong)value).ToString("g"));
			}
			else
			{
				Writer.Write("{0:g}", value);
			}
		}

		public virtual void Write(float value)
		{
			global::System.IO.TextWriter writer = Writer;
			if ((byte)(~(byte)(((uint)global::System.BitConverter.SingleToInt32Bits(value) >> 23) & 0xFF)) << 23 == 0)
			{
				writer.Write("null");
			}
			else
			{
				writer.Write("{0:r}", value);
			}
		}

		public virtual void Write(double value)
		{
			global::System.IO.TextWriter writer = Writer;
			if ((ulong)(uint)((int)(~(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 52) & 0x7FFL)) & 0x7FF) << 52 == 0L)
			{
				writer.Write("null");
			}
			else
			{
				writer.Write("{0:r}", value);
			}
		}

		public virtual void Write(decimal value)
		{
			if (InvalidIeee754(value))
			{
				Write(((decimal)value).ToString("g"));
			}
			else
			{
				Writer.Write("{0:g}", value);
			}
		}

		public virtual void Write(char value)
		{
			Write(new string(value, 1));
		}

		public virtual void Write(global::System.TimeSpan value)
		{
			Write(value.Ticks);
		}

		public virtual void Write(global::System.Uri value)
		{
			Write(value.ToString());
		}

		public virtual void Write(global::System.Version value)
		{
			Write(value.ToString());
		}

		public virtual void Write(global::System.Xml.XmlNode value)
		{
			Write(value.OuterXml);
		}

		protected internal virtual void WriteArray(global::System.Collections.IEnumerable value)
		{
			Writer.Write('[');
			int num = depth;
			JsonWriterSettings jsonWriterSettings = settings;
			depth = num + 1;
			if (num + 1 <= jsonWriterSettings.MaxDepth)
			{
				bool flag2;
				try
				{
					global::System.Collections.IEnumerator enumerator = value.GetEnumerator();
					bool flag = false;
					try
					{
						while (true)
						{
							flag2 = false;
							flag2 = flag;
							if (!enumerator.MoveNext())
							{
								break;
							}
							flag2 = flag;
							object current = enumerator.Current;
							if (!flag)
							{
								flag = true;
							}
							else
							{
								flag2 = flag;
								WriteArrayItemDelim();
							}
							flag2 = flag;
							WriteLine();
							flag2 = flag;
							WriteArrayItem(current);
						}
						flag2 = flag;
					}
					finally
					{
						if (enumerator is global::System.IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
				}
				finally
				{
					depth += -1;
				}
				if (flag2)
				{
					WriteLine();
				}
				Writer.Write(']');
				return;
			}
			throw new JsonSerializationException($"The maxiumum depth of {settings.MaxDepth} was exceeded. Check for cycles in object graph.");
		}

		protected virtual void WriteArrayItem(object item)
		{
			Write(item, isProperty: false);
		}

		protected virtual void WriteObject(global::System.Collections.IDictionary value)
		{
			WriteDictionary(value);
		}

		protected virtual void WriteDictionary(global::System.Collections.IEnumerable value)
		{
			object arg;
			string format;
			if (value.GetEnumerator() is global::System.Collections.IDictionaryEnumerator dictionaryEnumerator)
			{
				Writer.Write('{');
				int num = depth;
				JsonWriterSettings jsonWriterSettings = settings;
				depth = num + 1;
				if (num + 1 <= jsonWriterSettings.MaxDepth)
				{
					bool flag = false;
					try
					{
						while (dictionaryEnumerator.MoveNext())
						{
							if (flag)
							{
								flag = true;
								WriteObjectPropertyDelim();
							}
							flag = true;
							global::System.Collections.DictionaryEntry entry = dictionaryEnumerator.Entry;
							flag = true;
							string key = global::System.Convert.ToString(entry.Key);
							flag = true;
							global::System.Collections.DictionaryEntry entry2 = dictionaryEnumerator.Entry;
							flag = true;
							WriteObjectProperty(key, entry2.Value);
							flag = true;
						}
					}
					finally
					{
						depth += -1;
					}
					if (flag)
					{
						WriteLine();
					}
					Writer.Write('}');
					return;
				}
				arg = settings.MaxDepth;
				format = "The maxiumum depth of {0} was exceeded. Check for cycles in object graph.";
			}
			else
			{
				global::System.Type type = value.GetType();
				arg = type;
				format = "Types which implement Generic IDictionary<TKey, TValue> must have an IEnumerator which implements IDictionaryEnumerator. ({0})";
			}
			throw new JsonSerializationException(string.Format(format, arg));
		}

		private void WriteObjectProperty(string key, object value)
		{
			WriteLine();
			WriteObjectPropertyName(key);
			Writer.Write(':');
			WriteObjectPropertyValue(value);
		}

		protected virtual void WriteObjectPropertyName(string name)
		{
			Write(name);
		}

		protected virtual void WriteObjectPropertyValue(object value)
		{
			Write(value, isProperty: true);
		}

		protected virtual void WriteObject(object value, global::System.Type type)
		{
			Writer.Write('{');
			int num = depth;
			JsonWriterSettings jsonWriterSettings = settings;
			depth = num + 1;
			int maxDepth = jsonWriterSettings.MaxDepth;
			JsonWriterSettings jsonWriterSettings2 = settings;
			if (num + 1 <= maxDepth)
			{
				bool flag;
				try
				{
					if (string.IsNullOrEmpty(jsonWriterSettings2.TypeHintName))
					{
						flag = false;
					}
					else
					{
						WriteObjectProperty(settings.TypeHintName, type.FullName + ", " + type.Assembly.GetName().Name);
						flag = true;
					}
					int num2 = ((type.IsGenericType && type.Name.StartsWith("<>f__AnonymousType")) ? 1 : 0);
					global::System.Reflection.PropertyInfo[] properties = type.GetProperties();
					if (properties.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							global::System.Reflection.PropertyInfo propertyInfo = properties[(nint)num3];
							if (propertyInfo.CanRead)
							{
								bool canWrite = propertyInfo.CanWrite;
								if ((num2 != 0 || canWrite) && !IsIgnored(type, propertyInfo, value))
								{
									object value2 = propertyInfo.GetValue(value, null);
									if (!IsDefaultValue(propertyInfo, value2))
									{
										if (!flag)
										{
											flag = true;
										}
										else
										{
											WriteObjectPropertyDelim();
										}
										string text = JsonNameAttribute.GetJsonName(propertyInfo);
										if (string.IsNullOrEmpty(text))
										{
											text = propertyInfo.Name;
										}
										WriteObjectProperty(text, value2);
									}
								}
							}
							if (num4 + 1 >= properties.Length)
							{
								break;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
					global::System.Reflection.FieldInfo[] fields = type.GetFields();
					if (fields.Length >= 1)
					{
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num5];
							if (fieldInfo.IsPublic && !fieldInfo.IsStatic && !IsIgnored(type, fieldInfo, value))
							{
								object value3 = fieldInfo.GetValue(value);
								if (!IsDefaultValue(fieldInfo, value3))
								{
									if (!flag)
									{
										flag = true;
									}
									else
									{
										WriteObjectPropertyDelim();
										WriteLine();
									}
									string text2 = JsonNameAttribute.GetJsonName(fieldInfo);
									if (string.IsNullOrEmpty(text2))
									{
										text2 = fieldInfo.Name;
									}
									WriteObjectProperty(text2, value3);
								}
							}
							if (num6 + 1 >= fields.Length)
							{
								break;
							}
							num5 = (uint)(num6 + 1);
							num6++;
						}
					}
				}
				finally
				{
					depth += -1;
				}
				if (flag)
				{
					WriteLine();
				}
				Writer.Write('}');
				return;
			}
			throw new JsonSerializationException($"The maxiumum depth of {jsonWriterSettings2.MaxDepth} was exceeded. Check for cycles in object graph.");
		}

		protected virtual void WriteArrayItemDelim()
		{
			Writer.Write(',');
		}

		protected virtual void WriteObjectPropertyDelim()
		{
			Writer.Write(',');
		}

		protected virtual void WriteLine()
		{
			if (!settings.PrettyPrint)
			{
				return;
			}
			Writer.WriteLine();
			if (depth < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				JsonWriterSettings jsonWriterSettings = settings;
				Writer.Write(jsonWriterSettings.Tab);
				if (num + 1 >= depth)
				{
					break;
				}
				num++;
			}
		}

		private bool IsIgnored(global::System.Type objType, global::System.Reflection.MemberInfo member, object obj)
		{
			if (!JsonIgnoreAttribute.IsJsonIgnore(member))
			{
				string jsonSpecifiedProperty = JsonSpecifiedPropertyAttribute.GetJsonSpecifiedProperty(member);
				if (!string.IsNullOrEmpty(jsonSpecifiedProperty))
				{
					global::System.Reflection.PropertyInfo property = objType.GetProperty(jsonSpecifiedProperty);
					if (property is not null)
					{
						object value = property.GetValue(obj, null);
						if (value != null && value is bool && !global::System.Convert.ToBoolean(value))
						{
							return true;
						}
					}
				}
				if (settings.UseXmlSerializationAttributes)
				{
					if (JsonIgnoreAttribute.IsXmlIgnore(member))
					{
						return true;
					}
					global::System.Reflection.PropertyInfo property2 = objType.GetProperty(member.Name + "Specified");
					if (property2 is null)
					{
						return false;
					}
					object value2 = property2.GetValue(obj, null);
					if (value2 == null)
					{
						return false;
					}
					if (!(value2 is bool))
					{
						return false;
					}
					if (!global::System.Convert.ToBoolean(value2))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		private bool IsDefaultValue(global::System.Reflection.MemberInfo member, object value)
		{
			global::System.Attribute customAttribute = global::System.Attribute.GetCustomAttribute(member, typeof(global::System.ComponentModel.DefaultValueAttribute));
			if (customAttribute == null)
			{
				return false;
			}
			if (customAttribute is global::System.ComponentModel.DefaultValueAttribute)
			{
				global::System.ComponentModel.DefaultValueAttribute defaultValueAttribute = customAttribute as global::System.ComponentModel.DefaultValueAttribute;
				if (defaultValueAttribute.Value != null)
				{
					return defaultValueAttribute.Value.Equals(value);
				}
				return value == null;
			}
			return false;
		}

		private static global::System.Enum[] GetFlagList(global::System.Type enumType, object value)
		{
			ulong num = global::System.Convert.ToUInt64(value);
			global::System.Array values = global::System.Enum.GetValues(enumType);
			global::System.Collections.Generic.List<global::System.Enum> list = new global::System.Collections.Generic.List<global::System.Enum>(values.Length);
			if (num != 0L)
			{
				int length = values.Length;
				if (length + -1 >= 0)
				{
					int num2 = length + -1;
					while (true)
					{
						ulong num3 = global::System.Convert.ToUInt64(values.GetValue(num2));
						if ((num2 != 0 || num3 != 0L) && (num3 & num) == num3)
						{
							object value2 = values.GetValue(num2);
							list.Add((value2 == null || !(value2 is global::System.Enum)) ? null : (value2 as global::System.Enum));
							num -= num3;
						}
						if (num2 + -1 < 0)
						{
							break;
						}
						num2 += -1;
					}
					if (num == 0L)
					{
						return list.ToArray();
					}
				}
				object obj = global::System.Enum.ToObject(enumType, num);
				list.Add((obj == null) ? null : (obj as global::System.Enum));
			}
			else
			{
				object obj2 = global::System.Convert.ChangeType(value, enumType);
				if (obj2 != null)
				{
					bool flag = obj2 is global::System.Enum;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Enum obj3 = obj2 as global::System.Enum;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				list.Add(obj2 as global::System.Enum);
			}
			return list.ToArray();
		}

		protected virtual bool InvalidIeee754(decimal value)
		{
			try
			{
				return (decimal)(double)value != value;
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					return true;
				}
				throw ex;
			}
		}

		void global::System.IDisposable.Dispose()
		{
			Writer?.Dispose();
		}
	}
}
