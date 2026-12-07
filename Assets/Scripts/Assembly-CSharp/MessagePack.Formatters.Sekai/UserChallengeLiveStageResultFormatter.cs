using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserChallengeLiveStageResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserChallengeLiveStageResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserChallengeLiveStageResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "addPoint", 0 },
				{ "beforeRank", 1 },
				{ "afterRank", 2 },
				{ "beforePoint", 3 },
				{ "afterPoint", 4 },
				{ "challengeStageRewards", 5 },
				{ "characterExpResult", 6 },
				{ "characterRankUpRewards", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("addPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeStageRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterExpResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRankUpRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserChallengeLiveStageResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.addPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforePoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.challengeStageRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Serialize(ref bytes, num, value.characterExpResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.characterRankUpRewards, formatterResolver);
		}

		public global::Sekai.UserChallengeLiveStageResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserChallengeLiveStageResult userChallengeLiveStageResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userChallengeLiveStageResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int addPoint;
				int beforeRank;
				int afterRank;
				int beforePoint;
				int afterPoint;
				global::Sekai.UserResource[] challengeStageRewards;
				global::Sekai.UpdateExpResult characterExpResult;
				global::Sekai.UserResource[] characterRankUpRewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					addPoint = 0;
					beforeRank = 0;
					afterRank = 0;
					beforePoint = 0;
					afterPoint = 0;
					challengeStageRewards = null;
					characterExpResult = null;
					characterRankUpRewards = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								characterRankUpRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								characterExpResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								challengeStageRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								afterPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								beforePoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								afterRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								beforeRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								addPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					addPoint = 0;
					beforeRank = 0;
					afterRank = 0;
					beforePoint = 0;
					afterPoint = 0;
					challengeStageRewards = null;
					characterExpResult = null;
					characterRankUpRewards = null;
				}
				readSize = num7 - offset;
				userChallengeLiveStageResult = new global::Sekai.UserChallengeLiveStageResult();
				userChallengeLiveStageResult.addPoint = addPoint;
				userChallengeLiveStageResult.beforeRank = beforeRank;
				userChallengeLiveStageResult.afterRank = afterRank;
				userChallengeLiveStageResult.beforePoint = beforePoint;
				userChallengeLiveStageResult.afterPoint = afterPoint;
				userChallengeLiveStageResult.challengeStageRewards = challengeStageRewards;
				userChallengeLiveStageResult.characterExpResult = characterExpResult;
				userChallengeLiveStageResult.characterRankUpRewards = characterRankUpRewards;
			}
			return userChallengeLiveStageResult;
		}
	}
}
