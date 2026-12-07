using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiGamedataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiGamedata>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiGamedataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiRank", 0 },
				{ "totalExp", 1 },
				{ "userMysekaiPhotoSeq", 2 },
				{ "mysekaiConvertFixtureLevel", 3 },
				{ "mysekaiMaterialPossessionLevel", 4 },
				{ "mysekaiFixturePossessionLevel", 5 },
				{ "refreshedAt", 6 },
				{ "isMysekaiTutorialEnd", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotoSeq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialPossessionLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePossessionLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refreshedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isMysekaiTutorialEnd")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiGamedata value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.userMysekaiPhotoSeq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiConvertFixtureLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiMaterialPossessionLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixturePossessionLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.refreshedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMysekaiTutorialEnd);
		}

		public global::Sekai.ApiData.UserMysekaiGamedata Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiGamedata userMysekaiGamedata;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiGamedata = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiRank;
				int totalExp;
				int userMysekaiPhotoSeq;
				int mysekaiConvertFixtureLevel;
				int mysekaiMaterialPossessionLevel;
				int mysekaiFixturePossessionLevel;
				long refreshedAt;
				bool isMysekaiTutorialEnd;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiRank = 0;
					totalExp = 0;
					userMysekaiPhotoSeq = 0;
					mysekaiConvertFixtureLevel = 0;
					mysekaiMaterialPossessionLevel = 0;
					mysekaiFixturePossessionLevel = 0;
					refreshedAt = 0L;
					isMysekaiTutorialEnd = false;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								isMysekaiTutorialEnd = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 6:
								refreshedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 5:
								mysekaiFixturePossessionLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								mysekaiMaterialPossessionLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								mysekaiConvertFixtureLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								userMysekaiPhotoSeq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								totalExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								mysekaiRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					mysekaiRank = 0;
					totalExp = 0;
					userMysekaiPhotoSeq = 0;
					mysekaiConvertFixtureLevel = 0;
					mysekaiMaterialPossessionLevel = 0;
					mysekaiFixturePossessionLevel = 0;
					refreshedAt = 0L;
					isMysekaiTutorialEnd = false;
				}
				readSize = num6 - offset;
				userMysekaiGamedata = new global::Sekai.ApiData.UserMysekaiGamedata();
				userMysekaiGamedata.mysekaiRank = mysekaiRank;
				userMysekaiGamedata.totalExp = totalExp;
				userMysekaiGamedata.userMysekaiPhotoSeq = userMysekaiPhotoSeq;
				userMysekaiGamedata.mysekaiConvertFixtureLevel = mysekaiConvertFixtureLevel;
				userMysekaiGamedata.mysekaiMaterialPossessionLevel = mysekaiMaterialPossessionLevel;
				userMysekaiGamedata.mysekaiFixturePossessionLevel = mysekaiFixturePossessionLevel;
				userMysekaiGamedata.refreshedAt = refreshedAt;
				userMysekaiGamedata.isMysekaiTutorialEnd = isMysekaiTutorialEnd;
			}
			return userMysekaiGamedata;
		}
	}
}
