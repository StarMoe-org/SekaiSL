using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MysekaiSiteHarvestFixtureTargetFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiSiteHarvestFixtureTargetFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "positionX", 0 },
				{ "positionZ", 1 },
				{ "mysekaiSiteHarvestFixtureId", 2 },
				{ "hp", 3 },
				{ "isLastAttack", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionX"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionZ"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isLastAttack")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionX);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionZ);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHarvestFixtureId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.hp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isLastAttack);
		}

		public global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget mysekaiSiteHarvestFixtureTarget;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiSiteHarvestFixtureTarget = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int positionX;
				int positionZ;
				int mysekaiSiteHarvestFixtureId;
				int hp;
				bool isLastAttack;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					positionX = 0;
					positionZ = 0;
					mysekaiSiteHarvestFixtureId = 0;
					hp = 0;
					isLastAttack = false;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								isLastAttack = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 3:
								hp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								mysekaiSiteHarvestFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								positionZ = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								positionX = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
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
					positionX = 0;
					positionZ = 0;
					mysekaiSiteHarvestFixtureId = 0;
					hp = 0;
					isLastAttack = false;
				}
				readSize = num6 - offset;
				mysekaiSiteHarvestFixtureTarget = new global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget();
				mysekaiSiteHarvestFixtureTarget.positionX = positionX;
				mysekaiSiteHarvestFixtureTarget.positionZ = positionZ;
				mysekaiSiteHarvestFixtureTarget.mysekaiSiteHarvestFixtureId = mysekaiSiteHarvestFixtureId;
				mysekaiSiteHarvestFixtureTarget.hp = hp;
				mysekaiSiteHarvestFixtureTarget.isLastAttack = isLastAttack;
			}
			return mysekaiSiteHarvestFixtureTarget;
		}
	}
}
