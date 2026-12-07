using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionBackNumberFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionBackNumberFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiOwnerUserId", 0 },
				{ "mysekaiOwnerUserName", 1 },
				{ "userMysekaiHousingCompetitionName", 2 },
				{ "userMysekaiHousingCompetitionWord", 3 },
				{ "thumbnailPath", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitionWord"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailPath")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.mysekaiOwnerUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiOwnerUserName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitionWord, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailPath, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber userMysekaiHousingCompetitionBackNumber;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionBackNumber = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long mysekaiOwnerUserId;
				string mysekaiOwnerUserName;
				string userMysekaiHousingCompetitionName;
				string userMysekaiHousingCompetitionWord;
				string thumbnailPath;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiOwnerUserId = 0L;
					mysekaiOwnerUserName = null;
					userMysekaiHousingCompetitionName = null;
					userMysekaiHousingCompetitionWord = null;
					thumbnailPath = null;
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
								thumbnailPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userMysekaiHousingCompetitionWord = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								userMysekaiHousingCompetitionName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiOwnerUserName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								mysekaiOwnerUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					mysekaiOwnerUserId = 0L;
					mysekaiOwnerUserName = null;
					userMysekaiHousingCompetitionName = null;
					userMysekaiHousingCompetitionWord = null;
					thumbnailPath = null;
				}
				readSize = num7 - offset;
				userMysekaiHousingCompetitionBackNumber = new global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber();
				userMysekaiHousingCompetitionBackNumber.mysekaiOwnerUserId = mysekaiOwnerUserId;
				userMysekaiHousingCompetitionBackNumber.mysekaiOwnerUserName = mysekaiOwnerUserName;
				userMysekaiHousingCompetitionBackNumber.userMysekaiHousingCompetitionName = userMysekaiHousingCompetitionName;
				userMysekaiHousingCompetitionBackNumber.userMysekaiHousingCompetitionWord = userMysekaiHousingCompetitionWord;
				userMysekaiHousingCompetitionBackNumber.thumbnailPath = thumbnailPath;
			}
			return userMysekaiHousingCompetitionBackNumber;
		}
	}
}
