using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterGachaBonusItemReceivableRewardGroupFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaBonusItemReceivableRewardGroupFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "groupId", 1 },
				{ "gachaBonusBorderPoint", 2 },
				{ "gachaBonusRewardType", 3 },
				{ "resourceBoxId", 4 },
				{ "cardSupplyGroupId", 5 },
				{ "gachaBonusRewardItemGroupId", 6 },
				{ "description", 7 },
				{ "assetbundleName", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusBorderPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusRewardType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplyGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusRewardItemGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaBonusBorderPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaBonusRewardType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardSupplyGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaBonusRewardItemGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
		}

		public global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup masterGachaBonusItemReceivableRewardGroup;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGachaBonusItemReceivableRewardGroup = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int groupId;
				int gachaBonusBorderPoint;
				string gachaBonusRewardType;
				int resourceBoxId;
				int cardSupplyGroupId;
				int gachaBonusRewardItemGroupId;
				string description;
				string assetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					groupId = 0;
					gachaBonusBorderPoint = 0;
					gachaBonusRewardType = null;
					resourceBoxId = 0;
					cardSupplyGroupId = 0;
					gachaBonusRewardItemGroupId = 0;
					description = null;
					assetbundleName = null;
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
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								gachaBonusRewardItemGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								cardSupplyGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								gachaBonusRewardType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								gachaBonusBorderPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								groupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					groupId = 0;
					gachaBonusBorderPoint = 0;
					gachaBonusRewardType = null;
					resourceBoxId = 0;
					cardSupplyGroupId = 0;
					gachaBonusRewardItemGroupId = 0;
					description = null;
					assetbundleName = null;
				}
				readSize = num7 - offset;
				masterGachaBonusItemReceivableRewardGroup = new global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup();
				masterGachaBonusItemReceivableRewardGroup.id = id;
				masterGachaBonusItemReceivableRewardGroup.groupId = groupId;
				masterGachaBonusItemReceivableRewardGroup.gachaBonusBorderPoint = gachaBonusBorderPoint;
				masterGachaBonusItemReceivableRewardGroup.gachaBonusRewardType = gachaBonusRewardType;
				masterGachaBonusItemReceivableRewardGroup.resourceBoxId = resourceBoxId;
				masterGachaBonusItemReceivableRewardGroup.cardSupplyGroupId = cardSupplyGroupId;
				masterGachaBonusItemReceivableRewardGroup.gachaBonusRewardItemGroupId = gachaBonusRewardItemGroupId;
				masterGachaBonusItemReceivableRewardGroup.description = description;
				masterGachaBonusItemReceivableRewardGroup.assetbundleName = assetbundleName;
			}
			return masterGachaBonusItemReceivableRewardGroup;
		}
	}
}
