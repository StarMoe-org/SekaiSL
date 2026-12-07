using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterChallengeLiveStageExFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterChallengeLiveStageEx>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterChallengeLiveStageExFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "characterId", 1 },
				{ "fromRank", 2 },
				{ "toRank", 3 },
				{ "name", 4 },
				{ "nextStageChallengePoint", 5 },
				{ "completeStageResourceBoxId", 6 },
				{ "completeStageCharacterExp", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fromRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("toRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("nextStageChallengePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("completeStageResourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("completeStageCharacterExp")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterChallengeLiveStageEx value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fromRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.toRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.nextStageChallengePoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.completeStageResourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.completeStageCharacterExp);
		}

		public global::Sekai.MasterChallengeLiveStageEx Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterChallengeLiveStageEx masterChallengeLiveStageEx;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterChallengeLiveStageEx = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int characterId;
				int fromRank;
				int toRank;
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
					fromRank = 0;
					toRank = 0;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								completeStageCharacterExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								completeStageResourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								nextStageChallengePoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								toRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								fromRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					fromRank = 0;
					toRank = 0;
					name = null;
					nextStageChallengePoint = 0;
					completeStageResourceBoxId = 0;
					completeStageCharacterExp = 0;
				}
				readSize = num7 - offset;
				masterChallengeLiveStageEx = new global::Sekai.MasterChallengeLiveStageEx();
				masterChallengeLiveStageEx.id = id;
				masterChallengeLiveStageEx.characterId = characterId;
				masterChallengeLiveStageEx.fromRank = fromRank;
				masterChallengeLiveStageEx.toRank = toRank;
				masterChallengeLiveStageEx.name = name;
				masterChallengeLiveStageEx.nextStageChallengePoint = nextStageChallengePoint;
				masterChallengeLiveStageEx.completeStageResourceBoxId = completeStageResourceBoxId;
				masterChallengeLiveStageEx.completeStageCharacterExp = completeStageCharacterExp;
			}
			return masterChallengeLiveStageEx;
		}
	}
}
