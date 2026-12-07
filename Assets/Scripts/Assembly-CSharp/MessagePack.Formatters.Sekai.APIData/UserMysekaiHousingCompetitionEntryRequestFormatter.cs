using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionEntryRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionEntryRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "isBackNumber", 0 },
				{ "mysekaiOwnerUserSubmittedAt", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isBackNumber"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserSubmittedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isBackNumber);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.mysekaiOwnerUserSubmittedAt, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest userMysekaiHousingCompetitionEntryRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionEntryRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long? mysekaiOwnerUserSubmittedAt;
				bool isBackNumber;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiOwnerUserSubmittedAt = null;
					isBackNumber = false;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
									goto IL_01d5;
								}
								isBackNumber = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
							}
							else
							{
								mysekaiOwnerUserSubmittedAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_01d5:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
						continue;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					mysekaiOwnerUserSubmittedAt = null;
					isBackNumber = false;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiHousingCompetitionEntryRequest = new global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest();
				userMysekaiHousingCompetitionEntryRequest.mysekaiOwnerUserSubmittedAt = mysekaiOwnerUserSubmittedAt;
				userMysekaiHousingCompetitionEntryRequest.isBackNumber = isBackNumber;
			}
			return userMysekaiHousingCompetitionEntryRequest;
		}
	}
}
