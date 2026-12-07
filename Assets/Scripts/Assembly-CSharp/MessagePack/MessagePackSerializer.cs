using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using MessagePack.Formatters;
using MessagePack.Internal;
using MessagePack.Resolvers;

namespace MessagePack
{
	public static class MessagePackSerializer
	{
		private static IFormatterResolver defaultResolver;

		public static IFormatterResolver DefaultResolver
		{
			get
			{
				IFormatterResolver formatterResolver = defaultResolver;
				if (formatterResolver == null)
				{
					defaultResolver = global::MessagePack.Resolvers.StandardResolver.Instance;
					formatterResolver = defaultResolver;
				}
				return formatterResolver;
			}
		}

		public static bool IsInitialized => defaultResolver != null;

		public static void SetDefaultResolver(IFormatterResolver resolver)
		{
			defaultResolver = resolver;
		}

		public static byte[] Serialize<T>(T obj)
		{
			return Serialize(obj, defaultResolver);
		}

		public static byte[] Serialize<T>(T obj, IFormatterResolver resolver)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? DefaultResolver : resolver);
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
			byte[] bytes = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
			return MessagePackBinary.FastCloneWithResize(newSize: formatterWithVerify.Serialize(ref bytes, 0, obj, formatterResolver), array: bytes);
		}

		public static int Serialize<T>(ref byte[] bytes, T obj)
		{
			return Serialize(ref bytes, 0, obj, defaultResolver);
		}

		public static global::System.ArraySegment<byte> SerializeUnsafe<T>(T obj)
		{
			return SerializeUnsafe(obj, defaultResolver);
		}

		public static global::System.ArraySegment<byte> SerializeUnsafe<T>(T obj, IFormatterResolver resolver)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? DefaultResolver : resolver);
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
			byte[] bytes = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
			int count = formatterWithVerify.Serialize(ref bytes, 0, obj, formatterResolver);
			global::System.ArraySegment<byte> arraySegment = default;
			return new global::System.ArraySegment<byte>(bytes, 0, count);
		}

		public static void Serialize<T>(global::System.IO.Stream stream, T obj)
		{
			Serialize(stream, obj, defaultResolver);
		}

		public static void Serialize<T>(global::System.IO.Stream stream, T obj, IFormatterResolver resolver)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? DefaultResolver : resolver);
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
			byte[] bytes = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
			stream.Write(count: formatterWithVerify.Serialize(ref bytes, 0, obj, formatterResolver), buffer: bytes, offset: 0);
		}

		public static int Serialize<T>(ref byte[] bytes, int offset, T value, IFormatterResolver resolver)
		{
			return resolver.GetFormatterWithVerify<T>().Serialize(ref bytes, offset, value, resolver);
		}

		public static T Deserialize<T>(byte[] bytes)
		{
			return Deserialize<T>(bytes, defaultResolver);
		}

		public static T Deserialize<T>(byte[] bytes, IFormatterResolver resolver)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? DefaultResolver : resolver);
			int readSize;
			return formatterResolver.GetFormatterWithVerify<T>().Deserialize(bytes, 0, formatterResolver, out readSize);
		}

		public static T Deserialize<T>(global::System.ArraySegment<byte> bytes)
		{
			return Deserialize<T>(bytes, defaultResolver);
		}

		public static T Deserialize<T>(global::System.ArraySegment<byte> bytes, IFormatterResolver resolver)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? DefaultResolver : resolver);
			int readSize;
			return formatterResolver.GetFormatterWithVerify<T>().Deserialize(bytes.Array, bytes.Offset, formatterResolver, out readSize);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream)
		{
			return Deserialize<T>(stream, defaultResolver);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream, IFormatterResolver resolver)
		{
			return Deserialize<T>(stream, resolver, readStrict: false);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream, bool readStrict)
		{
			return Deserialize<T>(stream, defaultResolver, readStrict);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream, IFormatterResolver resolver, bool readStrict)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? DefaultResolver : resolver);
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
			int readSize;
			int readSize2;
			if (readStrict)
			{
				return formatterWithVerify.Deserialize(MessagePackBinary.ReadMessageBlockFromStreamUnsafe(stream, readOnlySingleMessage: false, out readSize), 0, formatterResolver, out readSize2);
			}
			byte[] buffer = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
			int num = FillFromStream(stream, ref buffer);
			int readSize3;
			return formatterWithVerify.Deserialize(buffer, 0, formatterResolver, out readSize3);
		}

		public static T Deserialize<T>(byte[] bytes, int offset, IFormatterResolver resolver, out int readSize)
		{
			return resolver.GetFormatterWithVerify<T>().Deserialize(bytes, offset, resolver, out readSize);
		}

		private static int FillFromStream(global::System.IO.Stream input, ref byte[] buffer)
		{
			byte[] array = buffer;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = input.Read(array, num, array.Length - num);
				if (num3 <= 0)
				{
					break;
				}
				array = buffer;
				if (num3 + num == array.Length)
				{
					MessagePackBinary.FastResize(ref buffer, (((num3 & 0x7FFFFFFF) + (int)(num2 & 0x7FFFFFFFL)) & 0x7FFFFFFF) << 1);
					array = buffer;
				}
				num2 = (uint)(num3 + num);
				num = num3 + num;
			}
			return num;
		}

		public static string ToJson<T>(T obj)
		{
			return ToJson(Serialize(obj));
		}

		public static string ToJson<T>(T obj, IFormatterResolver resolver)
		{
			return ToJson(Serialize(obj, resolver));
		}

		public static string ToJson(byte[] bytes)
		{
			if (bytes != null)
			{
				if (bytes.Length == 0)
				{
					return "";
				}
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int num = ToJsonCore(bytes, 0, stringBuilder);
				return stringBuilder.ToString();
			}
			return "";
		}

		public static byte[] FromJson(string str)
		{
			using global::System.IO.StringReader reader = new global::System.IO.StringReader(str);
			return FromJson(reader);
		}

		public static byte[] FromJson(global::System.IO.TextReader reader)
		{
			byte[] array;
			int offset;
			using (TinyJsonReader jr = new TinyJsonReader(reader, disposeInnerReader: false))
			{
				array = null;
				offset = 0;
				uint num = FromJsonCore(jr, ref array, ref offset);
			}
			MessagePackBinary.FastResize(ref array, offset);
			return array;
		}

		internal static global::System.ArraySegment<byte> FromJsonUnsafe(global::System.IO.TextReader reader)
		{
			byte[] binary = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
			int offset;
			using (TinyJsonReader jr = new TinyJsonReader(reader, disposeInnerReader: false))
			{
				offset = 0;
				uint num = FromJsonCore(jr, ref binary, ref offset);
			}
			global::System.ArraySegment<byte> arraySegment = default;
			return new global::System.ArraySegment<byte>(binary, 0, offset);
		}

		private static uint FromJsonCore(TinyJsonReader jr, ref byte[] binary, ref int offset)
		{
			int num;
			if (!jr.Read())
			{
				num = 0;
			}
			else
			{
				num = 0;
				do
				{
					TinyJsonToken tokenType = jr.TokenType;
					if ((uint)(tokenType + -1) > 8u)
					{
						continue;
					}
					int num6;
					int num7;
					int num8;
					bool value;
					switch (tokenType + -1)
					{
					case TinyJsonToken.False:
						num6 = offset;
						num7 = MessagePackBinary.WriteNil(ref binary, num6);
						goto IL_0319;
					case TinyJsonToken.True:
						num8 = offset;
						value = false;
						num6 = num8;
						goto IL_014f;
					case TinyJsonToken.String:
						num8 = offset;
						value = true;
						num6 = num8;
						goto IL_014f;
					case TinyJsonToken.Number:
						num6 = offset;
						num7 = MessagePackBinary.WriteString(ref binary, num6, jr.StringValue);
						goto IL_0319;
					case TinyJsonToken.EndArray:
					{
						ValueType valueType = jr.ValueType;
						if ((uint)((int)valueType + -3) > 3u)
						{
							goto IL_03ea;
						}
						switch ((int)valueType + -3)
						{
						case 3:
						{
							num6 = offset;
							global::MessagePack.Formatters.DecimalFormatter instance = global::MessagePack.Formatters.DecimalFormatter.Instance;
							if (instance == null)
							{
								throw new global::System.NullReferenceException();
							}
							num7 = instance.Serialize(ref binary, offset, jr.DecimalValue, null);
							break;
						}
						case 2:
							num6 = offset;
							num7 = MessagePackBinary.WriteUInt64(ref binary, num6, jr.ULongValue);
							break;
						case 1:
							num6 = offset;
							num7 = MessagePackBinary.WriteInt64(ref binary, num6, jr.LongValue);
							break;
						default:
							num6 = offset;
							num7 = MessagePackBinary.WriteDouble(ref binary, num6, jr.DoubleValue);
							break;
						}
						goto IL_0319;
					}
					case TinyJsonToken.EndObject:
					{
						int num4 = offset;
						offset = num4 + 5;
						int num5 = MessagePackBinary.WriteArrayHeaderForceArray32Block(ref binary, num4, FromJsonCore(jr, ref binary, ref offset));
						goto IL_03ea;
					}
					default:
					{
						int num2 = offset;
						offset = num2 + 5;
						int num3 = MessagePackBinary.WriteMapHeaderForceMap32Block(ref binary, num2, FromJsonCore(jr, ref binary, ref offset) >> 1);
						goto IL_03ea;
					}
					case TinyJsonToken.StartObject:
					case TinyJsonToken.StartArray:
						break;
						IL_03ea:
						num++;
						continue;
						IL_014f:
						num7 = MessagePackBinary.WriteBoolean(ref binary, num8, value);
						goto IL_0319;
						IL_0319:
						offset = num7 + num6;
						goto IL_03ea;
					}
					break;
				}
				while (jr.Read());
			}
			return (uint)num;
		}

		private static int ToJsonCore(byte[] bytes, int offset, global::System.Text.StringBuilder builder)
		{
			MessagePackType messagePackType = MessagePackBinary.GetMessagePackType(bytes, offset);
			int result;
			string value;
			global::System.Text.StringBuilder stringBuilder;
			if (!((uint)((int)messagePackType + -1) > 8u))
			{
				uint num7;
				int readSize18;
				global::System.Text.StringBuilder stringBuilder13;
				string value2;
				uint num;
				int readSize17;
				global::System.Text.StringBuilder stringBuilder10;
				global::System.Text.StringBuilder stringBuilder11;
				string text;
				int readSize16;
				int readSize2;
				int readSize6;
				int readSize7;
				int readSize8;
				int readSize9;
				int readSize10;
				int readSize11;
				switch ((int)messagePackType + -1)
				{
				case 8:
					break;
				case 7:
					num7 = MessagePackBinary.ReadMapHeaderRaw(bytes, offset, out readSize18);
					stringBuilder13 = builder.Append("{");
					if (num7 == 0)
					{
						result = readSize18;
						value2 = "}";
					}
					else
					{
						int num8 = readSize18 + offset;
						long num9 = 0L;
						int num10 = 1;
						int num11 = readSize18;
						int num12;
						int num13;
						while (true)
						{
							if (MessagePackBinary.GetMessagePackType(bytes, num8) + (byte)251 <= MessagePackType.Integer)
							{
								num12 = ToJsonCore(bytes, num8, builder);
							}
							else
							{
								global::System.Text.StringBuilder stringBuilder14 = builder.Append("\"");
								num12 = ToJsonCore(bytes, num8, builder);
								global::System.Text.StringBuilder stringBuilder15 = builder.Append("\"");
							}
							global::System.Text.StringBuilder stringBuilder16 = builder.Append(":");
							num13 = ToJsonCore(bytes, num12 + num8, builder);
							if (num9 != (uint)((int)num7 + -1))
							{
								global::System.Text.StringBuilder stringBuilder17 = builder.Append(",");
							}
							if (num10 >= num7)
							{
								break;
							}
							num8 = num13 + (num12 + num8);
							num9 = num10;
							num10++;
							num11 = num12 + num11 + num13;
						}
						result = num12 + num11 + num13;
						value2 = "}";
					}
					stringBuilder11 = builder.Append(value2);
					return result;
				case 6:
					num = MessagePackBinary.ReadArrayHeaderRaw(bytes, offset, out readSize17);
					stringBuilder10 = builder.Append("[");
					if (num == 0)
					{
						result = readSize17;
						stringBuilder11 = builder.Append("]");
					}
					else
					{
						int num2 = readSize17 + offset;
						long num3 = 0L;
						int num4 = 1;
						int num5 = readSize17;
						int num6;
						while (true)
						{
							num6 = ToJsonCore(bytes, num2, builder);
							if (num3 != (uint)((int)num + -1))
							{
								global::System.Text.StringBuilder stringBuilder12 = builder.Append(",");
							}
							if (num4 >= num)
							{
								break;
							}
							num2 = num6 + num2;
							num3 = num4;
							num4++;
							num5 = num6 + num5;
						}
						result = num6 + num5;
						stringBuilder11 = builder.Append("]");
					}
					return result;
				case 5:
				{
					value = "\"" + global::System.Convert.ToBase64String(MessagePackBinary.ReadBytes(bytes, offset, out var readSize5)) + "\"";
					result = readSize5;
					goto IL_0a65;
				}
				case 4:
				{
					WriteJsonString(MessagePackBinary.ReadString(bytes, offset, out var readSize12), builder);
					result = readSize12;
					return result;
				}
				case 3:
				{
					byte b2 = bytes[offset];
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
					if (b2 == 202)
					{
						value = MessagePackBinary.ReadSingle(bytes, offset, out var readSize3).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
						result = readSize3;
					}
					else
					{
						value = MessagePackBinary.ReadDouble(bytes, offset, out var readSize4).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
						result = readSize4;
					}
					goto IL_0a65;
				}
				case 2:
					text = ((!MessagePackBinary.ReadBoolean(bytes, offset, out readSize16)) ? "false" : "true");
					result = readSize16;
					value = text;
					stringBuilder = builder.Append(value);
					return result;
				default:
				{
					byte b = bytes[offset];
					if ((uint)b >= 224u)
					{
						goto IL_0a22;
					}
					if ((byte)((uint)b >> (7 & 7)) << 7 == 0)
					{
						goto IL_09e5;
					}
					if ((uint)(b + -204) > 7u)
					{
						result = 0;
						return result;
					}
					switch (b + -204)
					{
					case 7:
						break;
					case 6:
						goto IL_08b4;
					case 5:
						goto IL_08f1;
					case 3:
						goto IL_092e;
					case 2:
						goto IL_096b;
					case 1:
						goto IL_09a8;
					default:
						goto IL_09e5;
					case 4:
						goto IL_0a22;
					}
					value = MessagePackBinary.ReadInt64(bytes, offset, out var readSize).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize;
					goto IL_0a65;
				}
				case 1:
					goto IL_0a82;
					IL_0a22:
					value = MessagePackBinary.ReadSByte(bytes, offset, out readSize2).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize2;
					goto IL_0a65;
					IL_09e5:
					value = MessagePackBinary.ReadByte(bytes, offset, out readSize6).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize6;
					goto IL_0a65;
					IL_09a8:
					value = MessagePackBinary.ReadUInt16(bytes, offset, out readSize7).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize7;
					goto IL_0a65;
					IL_096b:
					value = MessagePackBinary.ReadUInt32(bytes, offset, out readSize8).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize8;
					goto IL_0a65;
					IL_092e:
					value = MessagePackBinary.ReadUInt64(bytes, offset, out readSize9).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize9;
					goto IL_0a65;
					IL_08f1:
					value = MessagePackBinary.ReadInt16(bytes, offset, out readSize10).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize10;
					goto IL_0a65;
					IL_08b4:
					value = MessagePackBinary.ReadInt32(bytes, offset, out readSize11).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
					result = readSize11;
					goto IL_0a65;
					IL_0a65:
					stringBuilder = builder.Append(value);
					return result;
				}
				ExtensionHeader extensionHeader = MessagePackBinary.ReadExtensionFormatHeader(bytes, offset, out var _);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if ((byte)(sbyte)(~(byte)extensionHeader.TypeCode) != 0)
				{
					ExtensionResult extensionResult = MessagePackBinary.ReadExtensionFormat(bytes, offset, out var readSize14);
					global::System.Text.StringBuilder stringBuilder2 = builder.Append("[");
					global::System.Text.StringBuilder stringBuilder3 = builder.Append(extensionResult.TypeCode);
					global::System.Text.StringBuilder stringBuilder4 = builder.Append(",");
					global::System.Text.StringBuilder stringBuilder5 = builder.Append("\"");
					global::System.Text.StringBuilder stringBuilder6 = builder.Append(global::System.Convert.ToBase64String(extensionResult.Data));
					global::System.Text.StringBuilder stringBuilder7 = builder.Append("\"");
					result = readSize14;
					stringBuilder = builder.Append("]");
					return result;
				}
				global::System.DateTime dateTime = MessagePackBinary.ReadDateTime(bytes, offset, out var readSize15);
				global::System.Text.StringBuilder stringBuilder8 = builder.Append("\"");
				global::System.Text.StringBuilder stringBuilder9 = builder.Append(dateTime.ToString("o", global::System.Globalization.CultureInfo.InvariantCulture));
				result = readSize15;
				value = "\"";
				stringBuilder = builder.Append(value);
				return result;
			}
			IL_0a82:
			result = 1;
			value = "null";
			stringBuilder = builder.Append(value);
			return result;
		}

		private static void WriteJsonString(string value, global::System.Text.StringBuilder builder)
		{
			global::System.Text.StringBuilder stringBuilder = builder.Append('"');
			int length = value.Length;
			if (length >= 1)
			{
				int num = 0;
				while (true)
				{
					char c = value[num];
					string value2;
					global::System.Text.StringBuilder stringBuilder2;
					global::System.Text.StringBuilder stringBuilder3;
					if ((uint)(c + -8) <= 5u)
					{
						switch (c + -8)
						{
						case 5:
							break;
						case 4:
							value2 = "\\f";
							stringBuilder2 = builder.Append(value2);
							goto IL_01b0;
						case 2:
							value2 = "\\n";
							stringBuilder2 = builder.Append(value2);
							goto IL_01b0;
						case 1:
							value2 = "\\t";
							stringBuilder2 = builder.Append(value2);
							goto IL_01b0;
						default:
							value2 = "\\b";
							stringBuilder2 = builder.Append(value2);
							goto IL_01b0;
						case 3:
							stringBuilder3 = builder.Append(c);
							goto IL_01b0;
						}
						value2 = "\\r";
					}
					else if (c != '\\')
					{
						if (c != '"')
						{
							stringBuilder3 = builder.Append(c);
							goto IL_01b0;
						}
						value2 = "\\\"";
					}
					else
					{
						value2 = "\\\\";
					}
					stringBuilder2 = builder.Append(value2);
					IL_01b0:
					if (length == num + 1)
					{
						break;
					}
					num++;
				}
				builder.Append('"');
			}
			else
			{
				builder.Append('"');
			}
		}
	}
}
