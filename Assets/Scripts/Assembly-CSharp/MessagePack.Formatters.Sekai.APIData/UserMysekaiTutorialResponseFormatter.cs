using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiTutorialResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiTutorialResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiTutorialResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiTutorialSectionId", 0 },
				{ "mysekaiPhenomenaId", 1 },
				{ "mysekaiTutorialMysekaiStaminaLimitGroupId", 2 },
				{ "spawnedMysekaiSiteIds", 3 },
				{ "obtainedResources", 4 },
				{ "obtainedMysekaiNormalMissionRewards", 5 },
				{ "releasedMysekaiPhenomenaIds", 6 },
				{ "isRefreshed", 7 },
				{ "updatedResources", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialSectionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiStaminaLimitGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("spawnedMysekaiSiteIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedMysekaiNormalMissionRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releasedMysekaiPhenomenaIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRefreshed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiTutorialResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiTutorialSectionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiPhenomenaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiTutorialMysekaiStaminaLimitGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.spawnedMysekaiSiteIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Serialize(ref bytes, num, value.obtainedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Serialize(ref bytes, num, value.obtainedMysekaiNormalMissionRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.releasedMysekaiPhenomenaIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isRefreshed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiTutorialResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiTutorialResponse userMysekaiTutorialResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiTutorialResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiTutorialSectionId;
				int mysekaiPhenomenaId;
				int mysekaiTutorialMysekaiStaminaLimitGroupId;
				global::System.Collections.Generic.List<int> spawnedMysekaiSiteIds;
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources;
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedMysekaiNormalMissionRewards;
				global::System.Collections.Generic.List<int> releasedMysekaiPhenomenaIds;
				bool isRefreshed;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiTutorialSectionId = 0;
					mysekaiPhenomenaId = 0;
					mysekaiTutorialMysekaiStaminaLimitGroupId = 0;
					spawnedMysekaiSiteIds = null;
					obtainedResources = null;
					obtainedMysekaiNormalMissionRewards = null;
					releasedMysekaiPhenomenaIds = null;
					isRefreshed = false;
					updatedResources = null;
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
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								isRefreshed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 6:
								releasedMysekaiPhenomenaIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								obtainedMysekaiNormalMissionRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								obtainedResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								spawnedMysekaiSiteIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiTutorialMysekaiStaminaLimitGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiPhenomenaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								mysekaiTutorialSectionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiTutorialSectionId = 0;
					mysekaiPhenomenaId = 0;
					mysekaiTutorialMysekaiStaminaLimitGroupId = 0;
					spawnedMysekaiSiteIds = null;
					obtainedResources = null;
					obtainedMysekaiNormalMissionRewards = null;
					releasedMysekaiPhenomenaIds = null;
					isRefreshed = false;
					updatedResources = null;
				}
				readSize = num7 - offset;
				userMysekaiTutorialResponse = new global::Sekai.ApiData.UserMysekaiTutorialResponse();
				userMysekaiTutorialResponse.mysekaiTutorialSectionId = mysekaiTutorialSectionId;
				userMysekaiTutorialResponse.mysekaiPhenomenaId = mysekaiPhenomenaId;
				userMysekaiTutorialResponse.mysekaiTutorialMysekaiStaminaLimitGroupId = mysekaiTutorialMysekaiStaminaLimitGroupId;
				userMysekaiTutorialResponse.spawnedMysekaiSiteIds = spawnedMysekaiSiteIds;
				userMysekaiTutorialResponse.obtainedResources = obtainedResources;
				userMysekaiTutorialResponse.obtainedMysekaiNormalMissionRewards = obtainedMysekaiNormalMissionRewards;
				userMysekaiTutorialResponse.releasedMysekaiPhenomenaIds = releasedMysekaiPhenomenaIds;
				userMysekaiTutorialResponse.isRefreshed = isRefreshed;
				userMysekaiTutorialResponse.updatedResources = updatedResources;
			}
			return userMysekaiTutorialResponse;
		}
	}
}
