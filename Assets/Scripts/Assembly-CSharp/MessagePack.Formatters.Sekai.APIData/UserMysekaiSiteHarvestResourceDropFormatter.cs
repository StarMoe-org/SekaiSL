using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiSiteHarvestResourceDropFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiSiteHarvestResourceDropFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "resourceType", 0 },
				{ "resourceId", 1 },
				{ "positionX", 2 },
				{ "positionZ", 3 },
				{ "hp", 4 },
				{ "seq", 5 },
				{ "mysekaiSiteHarvestResourceDropStatus", 6 },
				{ "quantity", 7 },
				{ "mysekaiSiteHarvestSpawnLimitedRelationGroupId", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionX"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("positionZ"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestResourceDropStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestSpawnLimitedRelationGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionX);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.positionZ);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.hp);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiSiteHarvestResourceDropStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.quantity);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHarvestSpawnLimitedRelationGroupId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop userMysekaiSiteHarvestResourceDrop;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiSiteHarvestResourceDrop = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string resourceType;
				int resourceId;
				int positionX;
				int positionZ;
				int hp;
				int seq;
				string mysekaiSiteHarvestResourceDropStatus;
				int quantity;
				int mysekaiSiteHarvestSpawnLimitedRelationGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					resourceType = null;
					resourceId = 0;
					positionX = 0;
					positionZ = 0;
					hp = 0;
					seq = 0;
					mysekaiSiteHarvestResourceDropStatus = null;
					quantity = 0;
					mysekaiSiteHarvestSpawnLimitedRelationGroupId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								mysekaiSiteHarvestSpawnLimitedRelationGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								mysekaiSiteHarvestResourceDropStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								hp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								positionZ = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								positionX = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								resourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								resourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					resourceType = null;
					resourceId = 0;
					positionX = 0;
					positionZ = 0;
					hp = 0;
					seq = 0;
					mysekaiSiteHarvestResourceDropStatus = null;
					quantity = 0;
					mysekaiSiteHarvestSpawnLimitedRelationGroupId = 0;
				}
				readSize = num7 - offset;
				userMysekaiSiteHarvestResourceDrop = new global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop();
				userMysekaiSiteHarvestResourceDrop.resourceType = resourceType;
				userMysekaiSiteHarvestResourceDrop.resourceId = resourceId;
				userMysekaiSiteHarvestResourceDrop.positionX = positionX;
				userMysekaiSiteHarvestResourceDrop.positionZ = positionZ;
				userMysekaiSiteHarvestResourceDrop.hp = hp;
				userMysekaiSiteHarvestResourceDrop.seq = seq;
				userMysekaiSiteHarvestResourceDrop.mysekaiSiteHarvestResourceDropStatus = mysekaiSiteHarvestResourceDropStatus;
				userMysekaiSiteHarvestResourceDrop.quantity = quantity;
				userMysekaiSiteHarvestResourceDrop.mysekaiSiteHarvestSpawnLimitedRelationGroupId = mysekaiSiteHarvestSpawnLimitedRelationGroupId;
				userMysekaiSiteHarvestResourceDrop.OnAfterDeserialize();
			}
			return userMysekaiSiteHarvestResourceDrop;
		}
	}
}
