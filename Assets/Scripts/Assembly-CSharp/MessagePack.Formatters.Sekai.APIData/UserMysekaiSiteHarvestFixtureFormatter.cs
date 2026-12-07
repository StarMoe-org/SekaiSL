using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiSiteHarvestFixtureFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiSiteHarvestFixtureFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteHarvestFixtureId", 0 },
				{ "positionX", 1 },
				{ "positionZ", 2 },
				{ "hp", 3 },
				{ "userMysekaiSiteHarvestFixtureStatus", 4 },
				{ "mysekaiSiteHarvestSpawnLimitedRelationGroupId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionX"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionZ"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHarvestFixtureStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestSpawnLimitedRelationGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiSiteHarvestFixture value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHarvestFixtureId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionX);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionZ);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.hp);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiSiteHarvestFixtureStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHarvestSpawnLimitedRelationGroupId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserMysekaiSiteHarvestFixture Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiSiteHarvestFixture = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteHarvestFixtureId;
				int positionX;
				int positionZ;
				int hp;
				string userMysekaiSiteHarvestFixtureStatus;
				int mysekaiSiteHarvestSpawnLimitedRelationGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteHarvestFixtureId = 0;
					positionX = 0;
					positionZ = 0;
					hp = 0;
					userMysekaiSiteHarvestFixtureStatus = null;
					mysekaiSiteHarvestSpawnLimitedRelationGroupId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								mysekaiSiteHarvestSpawnLimitedRelationGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								userMysekaiSiteHarvestFixtureStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								hp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								positionZ = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								positionX = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								mysekaiSiteHarvestFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiSiteHarvestFixtureId = 0;
					positionX = 0;
					positionZ = 0;
					hp = 0;
					userMysekaiSiteHarvestFixtureStatus = null;
					mysekaiSiteHarvestSpawnLimitedRelationGroupId = 0;
				}
				readSize = num7 - offset;
				userMysekaiSiteHarvestFixture = new global::Sekai.ApiData.UserMysekaiSiteHarvestFixture();
				userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId = mysekaiSiteHarvestFixtureId;
				userMysekaiSiteHarvestFixture.positionX = positionX;
				userMysekaiSiteHarvestFixture.positionZ = positionZ;
				userMysekaiSiteHarvestFixture.hp = hp;
				userMysekaiSiteHarvestFixture.userMysekaiSiteHarvestFixtureStatus = userMysekaiSiteHarvestFixtureStatus;
				userMysekaiSiteHarvestFixture.mysekaiSiteHarvestSpawnLimitedRelationGroupId = mysekaiSiteHarvestSpawnLimitedRelationGroupId;
				userMysekaiSiteHarvestFixture.OnAfterDeserialize();
			}
			return userMysekaiSiteHarvestFixture;
		}
	}
}
