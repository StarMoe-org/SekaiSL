using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiTutorialPostResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiTutorialPostResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiTutorialPostResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiTutorialSectionId", 0 },
				{ "mysekaiPhenomenaId", 1 },
				{ "mysekaiTutorialMysekaiStaminaLimitGroupId", 2 },
				{ "userMysekaiTutorialMysekaiStaminaLimits", 3 },
				{ "updatedResources", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialSectionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiStaminaLimitGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiTutorialMysekaiStaminaLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiTutorialPostResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiTutorialSectionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiPhenomenaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiTutorialMysekaiStaminaLimitGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>>().Serialize(ref bytes, num, value.userMysekaiTutorialMysekaiStaminaLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiTutorialPostResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiTutorialPostResponse userMysekaiTutorialPostResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiTutorialPostResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiTutorialSectionId;
				int mysekaiPhenomenaId;
				int mysekaiTutorialMysekaiStaminaLimitGroupId;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> userMysekaiTutorialMysekaiStaminaLimits;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiTutorialSectionId = 0;
					mysekaiPhenomenaId = 0;
					mysekaiTutorialMysekaiStaminaLimitGroupId = 0;
					userMysekaiTutorialMysekaiStaminaLimits = null;
					updatedResources = null;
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
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userMysekaiTutorialMysekaiStaminaLimits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userMysekaiTutorialMysekaiStaminaLimits = null;
					updatedResources = null;
				}
				readSize = num7 - offset;
				userMysekaiTutorialPostResponse = new global::Sekai.ApiData.UserMysekaiTutorialPostResponse();
				userMysekaiTutorialPostResponse.mysekaiTutorialSectionId = mysekaiTutorialSectionId;
				userMysekaiTutorialPostResponse.mysekaiPhenomenaId = mysekaiPhenomenaId;
				userMysekaiTutorialPostResponse.mysekaiTutorialMysekaiStaminaLimitGroupId = mysekaiTutorialMysekaiStaminaLimitGroupId;
				userMysekaiTutorialPostResponse.userMysekaiTutorialMysekaiStaminaLimits = userMysekaiTutorialMysekaiStaminaLimits;
				userMysekaiTutorialPostResponse.updatedResources = updatedResources;
			}
			return userMysekaiTutorialPostResponse;
		}
	}
}
