using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserCustomMusicScoreDraftFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserCustomMusicScoreDraft>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCustomMusicScoreDraftFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userCustomMusicScoreInfo", 0 },
				{ "slotNo", 1 },
				{ "memo", 2 },
				{ "baseMusicDifficultyId", 3 },
				{ "lastSavedAt", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreInfo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("slotNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("memo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("baseMusicDifficultyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastSavedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserCustomMusicScoreDraft value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserCustomMusicScoreInfo>().Serialize(ref bytes, num, value.userCustomMusicScoreInfo, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.slotNo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.memo, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.baseMusicDifficultyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.lastSavedAt);
		}

		public global::Sekai.ApiData.UserCustomMusicScoreDraft Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserCustomMusicScoreDraft userCustomMusicScoreDraft;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCustomMusicScoreDraft = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.UserCustomMusicScoreInfo userCustomMusicScoreInfo;
				int slotNo;
				string memo;
				int baseMusicDifficultyId;
				long lastSavedAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userCustomMusicScoreInfo = null;
					slotNo = 0;
					memo = null;
					baseMusicDifficultyId = 0;
					lastSavedAt = 0L;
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
								lastSavedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								baseMusicDifficultyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								memo = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								slotNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								userCustomMusicScoreInfo = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserCustomMusicScoreInfo>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userCustomMusicScoreInfo = null;
					slotNo = 0;
					memo = null;
					baseMusicDifficultyId = 0;
					lastSavedAt = 0L;
				}
				readSize = num7 - offset;
				userCustomMusicScoreDraft = new global::Sekai.ApiData.UserCustomMusicScoreDraft();
				userCustomMusicScoreDraft.userCustomMusicScoreInfo = userCustomMusicScoreInfo;
				userCustomMusicScoreDraft.slotNo = slotNo;
				userCustomMusicScoreDraft.memo = memo;
				userCustomMusicScoreDraft.baseMusicDifficultyId = baseMusicDifficultyId;
				userCustomMusicScoreDraft.lastSavedAt = lastSavedAt;
			}
			return userCustomMusicScoreDraft;
		}
	}
}
