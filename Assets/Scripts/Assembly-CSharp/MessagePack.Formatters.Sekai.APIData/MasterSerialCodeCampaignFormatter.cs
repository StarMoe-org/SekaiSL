using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterSerialCodeCampaignFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterSerialCodeCampaign>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSerialCodeCampaignFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "serialCodeCampaignType", 1 },
				{ "externalId", 2 },
				{ "useCountLimit", 3 },
				{ "startAt", 4 },
				{ "closedAt", 5 },
				{ "distributionEndAt", 6 },
				{ "serialCodeCampaignRewards", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaignType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("externalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("useCountLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("closedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("distributionEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaignRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterSerialCodeCampaign value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.serialCodeCampaignType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.externalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.useCountLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.closedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.distributionEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSerialCodeCampaignReward>>().Serialize(ref bytes, num, value.serialCodeCampaignRewards, formatterResolver);
		}

		public global::Sekai.ApiData.MasterSerialCodeCampaign Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterSerialCodeCampaign masterSerialCodeCampaign;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSerialCodeCampaign = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string serialCodeCampaignType;
				int externalId;
				int useCountLimit;
				long startAt;
				long closedAt;
				long distributionEndAt;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSerialCodeCampaignReward> serialCodeCampaignRewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					serialCodeCampaignType = null;
					externalId = 0;
					useCountLimit = 0;
					startAt = 0L;
					closedAt = 0L;
					distributionEndAt = 0L;
					serialCodeCampaignRewards = null;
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
								serialCodeCampaignRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSerialCodeCampaignReward>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								distributionEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								closedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								useCountLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								externalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								serialCodeCampaignType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					serialCodeCampaignType = null;
					externalId = 0;
					useCountLimit = 0;
					startAt = 0L;
					closedAt = 0L;
					distributionEndAt = 0L;
					serialCodeCampaignRewards = null;
				}
				readSize = num7 - offset;
				masterSerialCodeCampaign = new global::Sekai.ApiData.MasterSerialCodeCampaign();
				masterSerialCodeCampaign.id = id;
				masterSerialCodeCampaign.serialCodeCampaignType = serialCodeCampaignType;
				masterSerialCodeCampaign.externalId = externalId;
				masterSerialCodeCampaign.useCountLimit = useCountLimit;
				masterSerialCodeCampaign.startAt = startAt;
				masterSerialCodeCampaign.closedAt = closedAt;
				masterSerialCodeCampaign.distributionEndAt = distributionEndAt;
				masterSerialCodeCampaign.serialCodeCampaignRewards = serialCodeCampaignRewards;
			}
			return masterSerialCodeCampaign;
		}
	}
}
