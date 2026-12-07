using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingEditLayoutResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingEditLayoutResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "deletedMysekaiCharacterTalkIds", 0 },
				{ "lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories", 1 },
				{ "lotteryOtherMysekaiCharacterTalkWithReadHistories", 2 },
				{ "updatedResources", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deletedMysekaiCharacterTalkIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lotteryOtherMysekaiCharacterTalkWithReadHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.deletedMysekaiCharacterTalkIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>>().Serialize(ref bytes, num, value.lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>>().Serialize(ref bytes, num, value.lotteryOtherMysekaiCharacterTalkWithReadHistories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse userMysekaiHousingEditLayoutResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingEditLayoutResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<int> deletedMysekaiCharacterTalkIds;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> lotteryOtherMysekaiCharacterTalkWithReadHistories;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					deletedMysekaiCharacterTalkIds = null;
					lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories = null;
					lotteryOtherMysekaiCharacterTalkWithReadHistories = null;
					updatedResources = null;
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
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								lotteryOtherMysekaiCharacterTalkWithReadHistories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								deletedMysekaiCharacterTalkIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					deletedMysekaiCharacterTalkIds = null;
					lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories = null;
					lotteryOtherMysekaiCharacterTalkWithReadHistories = null;
					updatedResources = null;
				}
				readSize = num7 - offset;
				userMysekaiHousingEditLayoutResponse = new global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse();
				userMysekaiHousingEditLayoutResponse.deletedMysekaiCharacterTalkIds = deletedMysekaiCharacterTalkIds;
				userMysekaiHousingEditLayoutResponse.lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories = lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories;
				userMysekaiHousingEditLayoutResponse.lotteryOtherMysekaiCharacterTalkWithReadHistories = lotteryOtherMysekaiCharacterTalkWithReadHistories;
				userMysekaiHousingEditLayoutResponse.updatedResources = updatedResources;
			}
			return userMysekaiHousingEditLayoutResponse;
		}
	}
}
