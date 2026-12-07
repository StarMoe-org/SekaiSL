using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using MessagePack.Formatters;
using MessagePack.Internal;
using MessagePack.LZ4;

namespace MessagePack
{
	public static class LZ4MessagePackSerializer
	{
		public const sbyte ExtensionTypeCode = 99;

		public const int NotCompressionSize = 64;

		public static byte[] Serialize<T>(T obj)
		{
			return Serialize(obj, null);
		}

		public static byte[] Serialize<T>(T obj, IFormatterResolver resolver)
		{
			global::System.ArraySegment<byte> arraySegment = SerializeCore(obj, (resolver == null) ? MessagePackSerializer.DefaultResolver : resolver);
			return MessagePackBinary.FastCloneWithResize(arraySegment.Array, arraySegment.Count);
		}

		public static void Serialize<T>(global::System.IO.Stream stream, T obj)
		{
			Serialize(stream, obj, null);
		}

		public static void Serialize<T>(global::System.IO.Stream stream, T obj, IFormatterResolver resolver)
		{
			global::System.ArraySegment<byte> arraySegment = SerializeCore(obj, (resolver == null) ? MessagePackSerializer.DefaultResolver : resolver);
			stream.Write(arraySegment.Array, 0, arraySegment.Count);
		}

		public static int SerializeToBlock<T>(ref byte[] bytes, int offset, T obj, IFormatterResolver resolver)
		{
			global::System.ArraySegment<byte> arraySegment = MessagePackSerializer.SerializeUnsafe(obj, resolver);
			if (arraySegment.Count > 63)
			{
				MessagePackBinary.EnsureCapacity(ref bytes, offset, global::MessagePack.LZ4.LZ4Codec.MaximumOutputLength(arraySegment.Count) + 11);
				byte[] array = bytes;
				int num = global::MessagePack.LZ4.LZ4Codec.Encode(arraySegment.Array, arraySegment.Offset, arraySegment.Count, array, offset + 11, array.Length - (offset + 11));
				int num2 = MessagePackBinary.WriteInt32ForceInt32Block(ref bytes, MessagePackBinary.WriteExtensionFormatHeaderForceExt32Block(ref bytes, offset, 99, num + 5) + offset, arraySegment.Count);
				return num + 11;
			}
			MessagePackBinary.EnsureCapacity(ref bytes, offset, arraySegment.Count);
			global::System.Buffer.BlockCopy(arraySegment.Array, arraySegment.Offset, bytes, offset, arraySegment.Count);
			return arraySegment.Count;
		}

		public static byte[] ToLZ4Binary(global::System.ArraySegment<byte> messagePackBinary)
		{
			global::System.ArraySegment<byte> arraySegment = ToLZ4BinaryCore(messagePackBinary);
			return MessagePackBinary.FastCloneWithResize(arraySegment.Array, arraySegment.Count);
		}

		private static global::System.ArraySegment<byte> SerializeCore<T>(T obj, IFormatterResolver resolver)
		{
			return ToLZ4BinaryCore(MessagePackSerializer.SerializeUnsafe(obj, resolver));
		}

		private static global::System.ArraySegment<byte> ToLZ4BinaryCore(global::System.ArraySegment<byte> serializedData)
		{
			global::System.ArraySegment<byte> arraySegment;
			if (serializedData.Count > 63)
			{
				byte[] array = global::MessagePack.Internal.LZ4MemoryPool.GetBuffer();
				int num = global::MessagePack.LZ4.LZ4Codec.MaximumOutputLength(serializedData.Count);
				byte[] bytes;
				if (array.Length + 11 >= num)
				{
					bytes = array;
				}
				else
				{
					array = new byte[num + 11];
					bytes = array;
				}
				int num2 = global::MessagePack.LZ4.LZ4Codec.Encode(serializedData.Array, serializedData.Offset, serializedData.Count, array, 11, array.Length + -11);
				int num3 = MessagePackBinary.WriteExtensionFormatHeaderForceExt32Block(ref bytes, 0, 99, num2 + 5);
				int num4 = MessagePackBinary.WriteInt32ForceInt32Block(ref bytes, 6, serializedData.Count);
				arraySegment = default;
				arraySegment = new global::System.ArraySegment<byte>(bytes, 0, num2 + 11);
			}
			else
			{
				arraySegment = serializedData;
			}
			return arraySegment;
		}

		public static T Deserialize<T>(byte[] bytes)
		{
			return Deserialize<T>(bytes, null);
		}

		public static T Deserialize<T>(byte[] bytes, IFormatterResolver resolver)
		{
			int count = bytes.Length;
			global::System.ArraySegment<byte> arraySegment = default;
			return DeserializeCore<T>(new global::System.ArraySegment<byte>(bytes, 0, count), resolver);
		}

		public static T Deserialize<T>(global::System.ArraySegment<byte> bytes)
		{
			return DeserializeCore<T>(bytes, null);
		}

		public static T Deserialize<T>(global::System.ArraySegment<byte> bytes, IFormatterResolver resolver)
		{
			return DeserializeCore<T>(bytes, resolver);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream)
		{
			return Deserialize<T>(stream, null);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream, IFormatterResolver resolver)
		{
			return Deserialize<T>(stream, resolver, readStrict: false);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream, bool readStrict)
		{
			return Deserialize<T>(stream, MessagePackSerializer.DefaultResolver, readStrict);
		}

		public static T Deserialize<T>(global::System.IO.Stream stream, IFormatterResolver resolver, bool readStrict)
		{
			byte[] buffer;
			int count;
			if (readStrict)
			{
				buffer = MessagePackBinary.ReadMessageBlockFromStreamUnsafe(stream, readOnlySingleMessage: false, out var readSize);
				count = readSize;
			}
			else
			{
				buffer = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
				count = FillFromStream(stream, ref buffer);
			}
			global::System.ArraySegment<byte> arraySegment = default;
			return DeserializeCore<T>(new global::System.ArraySegment<byte>(buffer, 0, count), resolver);
		}

		public static byte[] Decode(global::System.IO.Stream stream, bool readStrict = false)
		{
			byte[] buffer;
			int count;
			if (readStrict)
			{
				buffer = MessagePackBinary.ReadMessageBlockFromStreamUnsafe(stream, readOnlySingleMessage: false, out var readSize);
				count = readSize;
			}
			else
			{
				buffer = global::MessagePack.Internal.InternalMemoryPool.GetBuffer();
				count = FillFromStream(stream, ref buffer);
			}
			global::System.ArraySegment<byte> arraySegment = default;
			return Decode(new global::System.ArraySegment<byte>(buffer, 0, count));
		}

		public static byte[] Decode(byte[] bytes)
		{
			int count = bytes.Length;
			global::System.ArraySegment<byte> arraySegment = default;
			return Decode(new global::System.ArraySegment<byte>(bytes, 0, count));
		}

		public static byte[] Decode(global::System.ArraySegment<byte> bytes)
		{
			byte[] array;
			if (MessagePackBinary.GetMessagePackType(bytes.Array, bytes.Offset) == MessagePackType.Extension && (byte)MessagePackBinary.ReadExtensionFormatHeader(bytes.Array, bytes.Offset, out var readSize).TypeCode == 99)
			{
				int num = MessagePackBinary.ReadInt32(bytes.Array, readSize + bytes.Offset, out var readSize2);
				array = new byte[num];
				int num2 = global::MessagePack.LZ4.LZ4Codec.Decode(bytes.Array, readSize2 + (readSize + bytes.Offset), bytes.Count + bytes.Offset - (readSize2 + (readSize + bytes.Offset)), array, 0, num);
			}
			else if (bytes.Offset == 0)
			{
				int num3 = bytes.Array.Length;
				if (bytes.Count != num3)
				{
					array = new byte[bytes.Count];
					global::System.Buffer.BlockCopy(count: array.Length, src: bytes.Array, srcOffset: bytes.Offset, dst: array, dstOffset: 0);
				}
				else
				{
					array = bytes.Array;
				}
			}
			else
			{
				array = new byte[bytes.Count];
				global::System.Buffer.BlockCopy(count: array.Length, src: bytes.Array, srcOffset: bytes.Offset, dst: array, dstOffset: 0);
			}
			return array;
		}

		public static byte[] DecodeUnsafe(byte[] bytes)
		{
			int count = bytes.Length;
			global::System.ArraySegment<byte> arraySegment = default;
			return DecodeUnsafe(new global::System.ArraySegment<byte>(bytes, 0, count));
		}

		public static byte[] DecodeUnsafe(global::System.ArraySegment<byte> bytes)
		{
			byte[] array;
			if (MessagePackBinary.GetMessagePackType(bytes.Array, bytes.Offset) == MessagePackType.Extension && (byte)MessagePackBinary.ReadExtensionFormatHeader(bytes.Array, bytes.Offset, out var readSize).TypeCode == 99)
			{
				int num = MessagePackBinary.ReadInt32(bytes.Array, readSize + bytes.Offset, out var readSize2);
				array = global::MessagePack.Internal.LZ4MemoryPool.GetBuffer();
				if (num > array.Length)
				{
					array = new byte[num];
				}
				int num2 = global::MessagePack.LZ4.LZ4Codec.Decode(bytes.Array, readSize2 + (readSize + bytes.Offset), bytes.Count + bytes.Offset - (readSize2 + (readSize + bytes.Offset)), array, 0, num);
			}
			else if (bytes.Offset == 0)
			{
				int num3 = bytes.Array.Length;
				if (bytes.Count != num3)
				{
					array = new byte[bytes.Count];
					global::System.Buffer.BlockCopy(count: array.Length, src: bytes.Array, srcOffset: bytes.Offset, dst: array, dstOffset: 0);
				}
				else
				{
					array = bytes.Array;
				}
			}
			else
			{
				array = new byte[bytes.Count];
				global::System.Buffer.BlockCopy(count: array.Length, src: bytes.Array, srcOffset: bytes.Offset, dst: array, dstOffset: 0);
			}
			return array;
		}

		private static T DeserializeCore<T>(global::System.ArraySegment<byte> bytes, IFormatterResolver resolver)
		{
			IFormatterResolver formatterResolver = ((resolver == null) ? MessagePackSerializer.DefaultResolver : resolver);
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
			int readSize2;
			if (MessagePackBinary.GetMessagePackType(bytes.Array, bytes.Offset) == MessagePackType.Extension)
			{
				if ((byte)MessagePackBinary.ReadExtensionFormatHeader(bytes.Array, bytes.Offset, out var readSize).TypeCode != 99)
				{
					return formatterWithVerify.Deserialize(bytes.Array, bytes.Offset, formatterResolver, out readSize2);
				}
				int num = MessagePackBinary.ReadInt32(bytes.Array, readSize + bytes.Offset, out var readSize3);
				byte[] array = global::MessagePack.Internal.LZ4MemoryPool.GetBuffer();
				if (num > array.Length)
				{
					array = new byte[num];
				}
				int num2 = global::MessagePack.LZ4.LZ4Codec.Decode(bytes.Array, readSize3 + (readSize + bytes.Offset), bytes.Count + bytes.Offset - (readSize3 + (readSize + bytes.Offset)), array, 0, num);
				int readSize4;
				return formatterWithVerify.Deserialize(array, 0, formatterResolver, out readSize4);
			}
			return formatterWithVerify.Deserialize(bytes.Array, bytes.Offset, formatterResolver, out readSize2);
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
				byte[] array;
				if (MessagePackBinary.GetMessagePackType(bytes, 0) == MessagePackType.Extension)
				{
					if ((byte)MessagePackBinary.ReadExtensionFormatHeader(bytes, 0, out var readSize).TypeCode != 99)
					{
						array = bytes;
					}
					else
					{
						int num = MessagePackBinary.ReadInt32(bytes, readSize, out var readSize2);
						array = global::MessagePack.Internal.LZ4MemoryPool.GetBuffer();
						if (num > array.Length)
						{
							array = new byte[num];
						}
						int num2 = global::MessagePack.LZ4.LZ4Codec.Decode(bytes, readSize2 + readSize, bytes.Length - (readSize2 + readSize), array, 0, num);
					}
				}
				else
				{
					array = bytes;
				}
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int num3 = ToJsonCore(array, 0, stringBuilder);
				return stringBuilder.ToString();
			}
			return "";
		}

		public static byte[] FromJson(string str)
		{
			using global::System.IO.StringReader reader = new global::System.IO.StringReader(str);
			return ToLZ4Binary(MessagePackSerializer.FromJsonUnsafe(reader));
		}

		public static byte[] FromJson(global::System.IO.TextReader reader)
		{
			return ToLZ4Binary(MessagePackSerializer.FromJsonUnsafe(reader));
		}

		private static int ToJsonCore(byte[] bytes, int offset, global::System.Text.StringBuilder builder)
		{
			MessagePackType messagePackType = MessagePackBinary.GetMessagePackType(bytes, offset);
			int result;
			global::System.Text.StringBuilder stringBuilder7;
			if (!((uint)((int)messagePackType + -1) > 8u))
			{
				uint num;
				int readSize10;
				global::System.Text.StringBuilder stringBuilder13;
				string value3;
				uint num8;
				int readSize15;
				global::System.Text.StringBuilder stringBuilder21;
				global::System.Text.StringBuilder stringBuilder18;
				int readSize14;
				int readSize13;
				byte b;
				string value2;
				string value;
				int readSize5;
				byte b2;
				switch ((int)messagePackType + -1)
				{
				case 8:
					break;
				case 7:
					num = MessagePackBinary.ReadMapHeaderRaw(bytes, offset, out readSize10);
					stringBuilder13 = builder.Append("{");
					if (num == 0)
					{
						result = readSize10;
						value3 = "}";
					}
					else
					{
						int num2 = readSize10 + offset;
						long num3 = 0L;
						int num4 = 1;
						int num5 = readSize10;
						int num6;
						int num7;
						while (true)
						{
							if (MessagePackBinary.GetMessagePackType(bytes, num2) + (byte)251 <= MessagePackType.Integer)
							{
								num6 = ToJsonCore(bytes, num2, builder);
							}
							else
							{
								global::System.Text.StringBuilder stringBuilder14 = builder.Append("\"");
								num6 = ToJsonCore(bytes, num2, builder);
								global::System.Text.StringBuilder stringBuilder15 = builder.Append("\"");
							}
							global::System.Text.StringBuilder stringBuilder16 = builder.Append(":");
							num7 = ToJsonCore(bytes, num6 + num2, builder);
							if (num3 != (uint)((int)num + -1))
							{
								global::System.Text.StringBuilder stringBuilder17 = builder.Append(",");
							}
							if (num4 >= num)
							{
								break;
							}
							num2 = num7 + (num6 + num2);
							num3 = num4;
							num4++;
							num5 = num6 + num5 + num7;
						}
						result = num6 + num5 + num7;
						value3 = "}";
					}
					stringBuilder18 = builder.Append(value3);
					return result;
				case 6:
					num8 = MessagePackBinary.ReadArrayHeaderRaw(bytes, offset, out readSize15);
					stringBuilder21 = builder.Append("[");
					if (num8 == 0)
					{
						result = readSize15;
						stringBuilder18 = builder.Append("]");
					}
					else
					{
						int num9 = readSize15 + offset;
						long num10 = 0L;
						int num11 = 1;
						int num12 = readSize15;
						int num13;
						while (true)
						{
							num13 = ToJsonCore(bytes, num9, builder);
							if (num10 != (uint)((int)num8 + -1))
							{
								global::System.Text.StringBuilder stringBuilder22 = builder.Append(",");
							}
							if (num11 >= num8)
							{
								break;
							}
							num9 = num13 + num9;
							num10 = num11;
							num11++;
							num12 = num13 + num12;
						}
						result = num13 + num12;
						stringBuilder18 = builder.Append("]");
					}
					return result;
				case 5:
					value2 = "\"" + global::System.Convert.ToBase64String(MessagePackBinary.ReadBytes(bytes, offset, out readSize14)) + "\"";
					result = readSize14;
					stringBuilder7 = builder.Append(value2);
					return result;
				case 4:
					WriteJsonString(MessagePackBinary.ReadString(bytes, offset, out readSize13), builder);
					result = readSize13;
					return result;
				case 3:
					b = bytes[offset];
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
					if (b == 202)
					{
						value2 = MessagePackBinary.ReadSingle(bytes, offset, out var readSize8).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
						result = readSize8;
					}
					else
					{
						value2 = MessagePackBinary.ReadDouble(bytes, offset, out var readSize9).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
						result = readSize9;
					}
					stringBuilder7 = builder.Append(value2);
					return result;
				case 2:
					value = ((!MessagePackBinary.ReadBoolean(bytes, offset, out readSize5)) ? "false" : "true");
					result = readSize5;
					stringBuilder7 = builder.Append(value);
					return result;
				default:
					b2 = bytes[offset];
					if ((uint)b2 >= 224u)
					{
						goto IL_0a34;
					}
					if ((byte)((uint)b2 >> (7 & 7)) << 7 == 0)
					{
						goto IL_0a00;
					}
					if ((uint)(b2 + -204) > 7u)
					{
						result = 0;
					}
					else
					{
						global::System.Text.StringBuilder stringBuilder11;
						int readSize6;
						global::System.Text.StringBuilder stringBuilder20;
						int readSize12;
						global::System.Text.StringBuilder stringBuilder10;
						int readSize4;
						global::System.Text.StringBuilder stringBuilder23;
						int readSize16;
						global::System.Text.StringBuilder stringBuilder25;
						int readSize18;
						switch (b2 + -204)
						{
						case 7:
							break;
						case 6:
							stringBuilder11 = builder.Append(MessagePackBinary.ReadInt32(bytes, offset, out readSize6));
							result = readSize6;
							return result;
						case 5:
							stringBuilder20 = builder.Append(MessagePackBinary.ReadInt16(bytes, offset, out readSize12));
							result = readSize12;
							return result;
						case 3:
							stringBuilder10 = builder.Append(MessagePackBinary.ReadUInt64(bytes, offset, out readSize4));
							result = readSize4;
							return result;
						case 2:
							stringBuilder23 = builder.Append(MessagePackBinary.ReadUInt32(bytes, offset, out readSize16));
							result = readSize16;
							return result;
						case 1:
							stringBuilder25 = builder.Append(MessagePackBinary.ReadUInt16(bytes, offset, out readSize18));
							result = readSize18;
							return result;
						default:
							goto IL_0a00;
						case 4:
							goto IL_0a34;
						}
						global::System.Text.StringBuilder stringBuilder24 = builder.Append(MessagePackBinary.ReadInt64(bytes, offset, out var readSize17));
						result = readSize17;
					}
					return result;
				case 1:
					goto IL_0a68;
				}
				ExtensionHeader extensionHeader = MessagePackBinary.ReadExtensionFormatHeader(bytes, offset, out var _);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if ((byte)(sbyte)(~(byte)extensionHeader.TypeCode) != 0)
				{
					ExtensionResult extensionResult = MessagePackBinary.ReadExtensionFormat(bytes, offset, out var readSize2);
					global::System.Text.StringBuilder stringBuilder = builder.Append("[");
					global::System.Text.StringBuilder stringBuilder2 = builder.Append(extensionResult.TypeCode);
					global::System.Text.StringBuilder stringBuilder3 = builder.Append(",");
					global::System.Text.StringBuilder stringBuilder4 = builder.Append("\"");
					global::System.Text.StringBuilder stringBuilder5 = builder.Append(global::System.Convert.ToBase64String(extensionResult.Data));
					global::System.Text.StringBuilder stringBuilder6 = builder.Append("\"");
					result = readSize2;
					stringBuilder7 = builder.Append("]");
				}
				else
				{
					global::System.DateTime dateTime = MessagePackBinary.ReadDateTime(bytes, offset, out var readSize3);
					global::System.Text.StringBuilder stringBuilder8 = builder.Append("\"");
					global::System.Text.StringBuilder stringBuilder9 = builder.Append(dateTime.ToString("o", global::System.Globalization.CultureInfo.InvariantCulture));
					result = readSize3;
					stringBuilder7 = builder.Append("\"");
				}
				return result;
			}
			IL_0a68:
			result = 1;
			stringBuilder7 = builder.Append("null");
			return result;
			IL_0a00:
			global::System.Text.StringBuilder stringBuilder12 = builder.Append(MessagePackBinary.ReadByte(bytes, offset, out var readSize7));
			result = readSize7;
			return result;
			IL_0a34:
			global::System.Text.StringBuilder stringBuilder19 = builder.Append(MessagePackBinary.ReadSByte(bytes, offset, out var readSize11));
			result = readSize11;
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
