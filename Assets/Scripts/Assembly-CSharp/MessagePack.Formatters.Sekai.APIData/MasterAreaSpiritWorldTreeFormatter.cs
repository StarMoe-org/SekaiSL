using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterAreaSpiritWorldTreeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterAreaSpiritWorldTree>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterAreaSpiritWorldTreeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "areaId", 1 },
				{ "seq", 2 },
				{ "worldTreeType", 3 },
				{ "displayAssetbundleName", 4 },
				{ "releaseConditionId1", 5 },
				{ "releaseConditionId2", 6 },
				{ "areaSpiritWorldTreeReactionLotteries", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldTreeType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaSpiritWorldTreeReactionLotteries")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterAreaSpiritWorldTree value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.areaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.worldTreeType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.displayAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery>>().Serialize(ref bytes, num, value.areaSpiritWorldTreeReactionLotteries, formatterResolver);
		}

		public global::Sekai.ApiData.MasterAreaSpiritWorldTree Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterAreaSpiritWorldTree masterAreaSpiritWorldTree;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterAreaSpiritWorldTree = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int areaId;
				int seq;
				string worldTreeType;
				string displayAssetbundleName;
				int releaseConditionId;
				int releaseConditionId2;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery> areaSpiritWorldTreeReactionLotteries;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					areaId = 0;
					seq = 0;
					worldTreeType = null;
					displayAssetbundleName = null;
					releaseConditionId = 0;
					releaseConditionId2 = 0;
					areaSpiritWorldTreeReactionLotteries = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								areaSpiritWorldTreeReactionLotteries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								releaseConditionId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								displayAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								worldTreeType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								areaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					areaId = 0;
					seq = 0;
					worldTreeType = null;
					displayAssetbundleName = null;
					releaseConditionId = 0;
					releaseConditionId2 = 0;
					areaSpiritWorldTreeReactionLotteries = null;
				}
				readSize = num7 - offset;
				masterAreaSpiritWorldTree = new global::Sekai.ApiData.MasterAreaSpiritWorldTree();
				masterAreaSpiritWorldTree.id = id;
				masterAreaSpiritWorldTree.areaId = areaId;
				masterAreaSpiritWorldTree.seq = seq;
				masterAreaSpiritWorldTree.worldTreeType = worldTreeType;
				masterAreaSpiritWorldTree.displayAssetbundleName = displayAssetbundleName;
				masterAreaSpiritWorldTree.releaseConditionId1 = releaseConditionId;
				masterAreaSpiritWorldTree.releaseConditionId2 = releaseConditionId2;
				masterAreaSpiritWorldTree.areaSpiritWorldTreeReactionLotteries = areaSpiritWorldTreeReactionLotteries;
			}
			return masterAreaSpiritWorldTree;
		}
	}
}
