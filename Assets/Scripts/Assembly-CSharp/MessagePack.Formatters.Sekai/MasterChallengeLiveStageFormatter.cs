using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterChallengeLiveStageFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterChallengeLiveStage>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterChallengeLiveStageFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "characterId", 1 },
				{ "rank", 2 },
				{ "name", 3 },
				{ "nextStageChallengePoint", 4 },
				{ "completeStageResourceBoxId", 5 },
				{ "completeStageCharacterExp", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("nextStageChallengePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("completeStageResourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("completeStageCharacterExp")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterChallengeLiveStage value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.nextStageChallengePoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.completeStageResourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.completeStageCharacterExp);
		}

		public global::Sekai.MasterChallengeLiveStage Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterChallengeLiveStage masterChallengeLiveStage;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterChallengeLiveStage = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int characterId;
				int rank;
				string name;
				int nextStageChallengePoint;
				int completeStageResourceBoxId;
				int completeStageCharacterExp;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					characterId = 0;
					rank = 0;
					name = null;
					nextStageChallengePoint = 0;
					completeStageResourceBoxId = 0;
					completeStageCharacterExp = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								completeStageCharacterExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								completeStageResourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								nextStageChallengePoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								rank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					characterId = 0;
					rank = 0;
					name = null;
					nextStageChallengePoint = 0;
					completeStageResourceBoxId = 0;
					completeStageCharacterExp = 0;
				}
				readSize = num7 - offset;
				masterChallengeLiveStage = new global::Sekai.MasterChallengeLiveStage();
				masterChallengeLiveStage.id = id;
				masterChallengeLiveStage.characterId = characterId;
				masterChallengeLiveStage.rank = rank;
				masterChallengeLiveStage.name = name;
				masterChallengeLiveStage.nextStageChallengePoint = nextStageChallengePoint;
				masterChallengeLiveStage.completeStageResourceBoxId = completeStageResourceBoxId;
				masterChallengeLiveStage.completeStageCharacterExp = completeStageCharacterExp;
			}
			return masterChallengeLiveStage;
		}
	}
}
