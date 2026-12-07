using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserSerialCodeProcessResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserSerialCodeProcessResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserSerialCodeProcessResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "alreadyProcessedCount", 1 },
				{ "processedCount", 2 },
				{ "serialCodeCampaignRewardIds", 3 },
				{ "newObtainedCostume3dIdsByCard", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("alreadyProcessedCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("processedCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaignRewardIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("newObtainedCostume3dIdsByCard")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserSerialCodeProcessResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.alreadyProcessedCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.processedCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.serialCodeCampaignRewardIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.newObtainedCostume3dIdsByCard, formatterResolver);
		}

		public global::Sekai.ApiData.UserSerialCodeProcessResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserSerialCodeProcessResponse userSerialCodeProcessResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userSerialCodeProcessResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				int alreadyProcessedCount;
				int processedCount;
				global::System.Collections.Generic.List<int> serialCodeCampaignRewardIds;
				global::System.Collections.Generic.List<int> newObtainedCostume3dIdsByCard;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					alreadyProcessedCount = 0;
					processedCount = 0;
					serialCodeCampaignRewardIds = null;
					newObtainedCostume3dIdsByCard = null;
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
								newObtainedCostume3dIdsByCard = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								serialCodeCampaignRewardIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								processedCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								alreadyProcessedCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					updatedResources = null;
					alreadyProcessedCount = 0;
					processedCount = 0;
					serialCodeCampaignRewardIds = null;
					newObtainedCostume3dIdsByCard = null;
				}
				readSize = num7 - offset;
				userSerialCodeProcessResponse = new global::Sekai.ApiData.UserSerialCodeProcessResponse();
				userSerialCodeProcessResponse.updatedResources = updatedResources;
				userSerialCodeProcessResponse.alreadyProcessedCount = alreadyProcessedCount;
				userSerialCodeProcessResponse.processedCount = processedCount;
				userSerialCodeProcessResponse.serialCodeCampaignRewardIds = serialCodeCampaignRewardIds;
				userSerialCodeProcessResponse.newObtainedCostume3dIdsByCard = newObtainedCostume3dIdsByCard;
			}
			return userSerialCodeProcessResponse;
		}
	}
}
