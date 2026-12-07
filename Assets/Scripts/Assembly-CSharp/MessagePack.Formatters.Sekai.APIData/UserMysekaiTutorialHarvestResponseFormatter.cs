using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiTutorialHarvestResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiTutorialHarvestResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "playerRankRewards", 1 },
				{ "userMysekaiTutorialMysekaiStaminaLimit", 2 },
				{ "isInBreakTime", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiTutorialMysekaiStaminaLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isInBreakTime")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>().Serialize(ref bytes, num, value.userMysekaiTutorialMysekaiStaminaLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isInBreakTime);
		}

		public global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse userMysekaiTutorialHarvestResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiTutorialHarvestResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				global::System.Collections.Generic.List<global::Sekai.UserResource> playerRankRewards;
				global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit userMysekaiTutorialMysekaiStaminaLimit;
				bool isInBreakTime;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					playerRankRewards = null;
					userMysekaiTutorialMysekaiStaminaLimit = null;
					isInBreakTime = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								isInBreakTime = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								userMysekaiTutorialMysekaiStaminaLimit = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								playerRankRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					playerRankRewards = null;
					userMysekaiTutorialMysekaiStaminaLimit = null;
					isInBreakTime = false;
				}
				readSize = num7 - offset;
				userMysekaiTutorialHarvestResponse = new global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse();
				userMysekaiTutorialHarvestResponse.updatedResources = updatedResources;
				userMysekaiTutorialHarvestResponse.playerRankRewards = playerRankRewards;
				userMysekaiTutorialHarvestResponse.userMysekaiTutorialMysekaiStaminaLimit = userMysekaiTutorialMysekaiStaminaLimit;
				userMysekaiTutorialHarvestResponse.isInBreakTime = isInBreakTime;
			}
			return userMysekaiTutorialHarvestResponse;
		}
	}
}
