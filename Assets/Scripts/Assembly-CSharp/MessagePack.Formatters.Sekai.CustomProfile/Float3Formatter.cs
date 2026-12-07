using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class Float3Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.Float3>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public Float3Formatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "x", 0 },
				{ "y", 1 },
				{ "z", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("x"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("y"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("z")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.Float3 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.x);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.y);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.z);
		}

		public global::Sekai.CustomProfile.Float3 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.Float3 @float;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				@float = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float x;
				float y;
				float z;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					x = 0f;
					y = 0f;
					z = 0f;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01f6;
									}
									x = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								}
								else
								{
									y = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								z = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
							}
						}
						IL_01f6:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					x = 0f;
					y = 0f;
					z = 0f;
				}
				readSize = num6 - offset;
				@float = new global::Sekai.CustomProfile.Float3();
				@float.x = x;
				@float.y = y;
				@float.z = z;
			}
			return @float;
		}
	}
}
