using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiFixtureLayoutFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiFixtureLayout>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiFixtureLayoutFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "position", 0 },
				{ "rotation", 1 },
				{ "mysekaiFixtureId", 2 },
				{ "textureId", 3 },
				{ "mysekaiUniqueId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("textureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiUniqueId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiFixtureLayout value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Serialize(ref bytes, num, value.position, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rotation);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.textureId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiUniqueId, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiFixtureLayout Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiFixtureLayout = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.UserMysekaiFixturePosition position;
				int rotation;
				int mysekaiFixtureId;
				int textureId;
				string mysekaiUniqueId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					position = null;
					rotation = 0;
					mysekaiFixtureId = 0;
					textureId = 0;
					mysekaiUniqueId = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								mysekaiUniqueId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								textureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								rotation = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								position = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					position = null;
					rotation = 0;
					mysekaiFixtureId = 0;
					textureId = 0;
					mysekaiUniqueId = null;
				}
				readSize = num7 - offset;
				userMysekaiFixtureLayout = new global::Sekai.ApiData.UserMysekaiFixtureLayout();
				userMysekaiFixtureLayout.position = position;
				userMysekaiFixtureLayout.rotation = rotation;
				userMysekaiFixtureLayout.mysekaiFixtureId = mysekaiFixtureId;
				userMysekaiFixtureLayout.textureId = textureId;
				userMysekaiFixtureLayout.mysekaiUniqueId = mysekaiUniqueId;
			}
			return userMysekaiFixtureLayout;
		}
	}
}
