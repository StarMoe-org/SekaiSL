using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserChallengeLiveSoloStageFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserChallengeLiveSoloStage>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserChallengeLiveSoloStageFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "characterId", 0 },
				{ "challengeLiveStageType", 1 },
				{ "rank", 2 },
				{ "challengeLiveStageId", 3 },
				{ "challengeLiveStageStatus", 4 },
				{ "point", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStageType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStageId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStageStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("point")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserChallengeLiveSoloStage value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.challengeLiveStageType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rank);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.challengeLiveStageId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.challengeLiveStageStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.point);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserChallengeLiveSoloStage Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserChallengeLiveSoloStage userChallengeLiveSoloStage;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userChallengeLiveSoloStage = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int characterId;
				string challengeLiveStageType;
				int rank;
				int challengeLiveStageId;
				string challengeLiveStageStatus;
				int point;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					characterId = 0;
					challengeLiveStageType = null;
					rank = 0;
					challengeLiveStageId = 0;
					challengeLiveStageStatus = null;
					point = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								point = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								challengeLiveStageStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								challengeLiveStageId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								rank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								challengeLiveStageType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					characterId = 0;
					challengeLiveStageType = null;
					rank = 0;
					challengeLiveStageId = 0;
					challengeLiveStageStatus = null;
					point = 0;
				}
				readSize = num7 - offset;
				userChallengeLiveSoloStage = new global::Sekai.UserChallengeLiveSoloStage();
				userChallengeLiveSoloStage.characterId = characterId;
				userChallengeLiveSoloStage.challengeLiveStageType = challengeLiveStageType;
				userChallengeLiveSoloStage.rank = rank;
				userChallengeLiveSoloStage.challengeLiveStageId = challengeLiveStageId;
				userChallengeLiveSoloStage.challengeLiveStageStatus = challengeLiveStageStatus;
				userChallengeLiveSoloStage.point = point;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userChallengeLiveSoloStage).OnAfterDeserialize();
			}
			return userChallengeLiveSoloStage;
		}
	}
}
