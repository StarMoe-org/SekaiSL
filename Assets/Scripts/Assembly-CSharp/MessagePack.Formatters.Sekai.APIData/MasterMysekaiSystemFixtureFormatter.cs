using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiSystemFixtureFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiSystemFixture>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiSystemFixtureFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiFixtureId", 1 },
				{ "mysekaiSystemFixtureType", 2 },
				{ "externalId", 3 },
				{ "resourceBoxId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtureType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("externalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiSystemFixture value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiSystemFixtureType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.externalId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiSystemFixture Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterMysekaiSystemFixture;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiSystemFixture = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiFixtureId;
				string mysekaiSystemFixtureType;
				int externalId;
				int resourceBoxId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiFixtureId = 0;
					mysekaiSystemFixtureType = null;
					externalId = 0;
					resourceBoxId = 0;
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
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								externalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiSystemFixtureType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					mysekaiFixtureId = 0;
					mysekaiSystemFixtureType = null;
					externalId = 0;
					resourceBoxId = 0;
				}
				readSize = num7 - offset;
				masterMysekaiSystemFixture = new global::Sekai.ApiData.MasterMysekaiSystemFixture();
				masterMysekaiSystemFixture.id = id;
				masterMysekaiSystemFixture.mysekaiFixtureId = mysekaiFixtureId;
				masterMysekaiSystemFixture.mysekaiSystemFixtureType = mysekaiSystemFixtureType;
				masterMysekaiSystemFixture.externalId = externalId;
				masterMysekaiSystemFixture.resourceBoxId = resourceBoxId;
				masterMysekaiSystemFixture.OnAfterDeserialize();
			}
			return masterMysekaiSystemFixture;
		}
	}
}
