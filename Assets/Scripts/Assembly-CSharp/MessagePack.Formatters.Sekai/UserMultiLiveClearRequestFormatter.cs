using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserMultiLiveClearRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserMultiLiveClearRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMultiLiveClearRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "score1", 0 },
				{ "score2", 1 },
				{ "score3", 2 },
				{ "score4", 3 },
				{ "score5", 4 },
				{ "totalScore", 5 },
				{ "superFeverFlg", 6 },
				{ "disconnectUserIds", 7 },
				{ "musicCategoryName", 8 },
				{ "isMirrored", 9 },
				{ "ingameCutinCharacterArchiveVoiceGroupIds", 10 },
				{ "privateRoomSettings", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalScore"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("superFeverFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("disconnectUserIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategoryName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isMirrored"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacterArchiveVoiceGroupIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateRoomSettings")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserMultiLiveClearRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Serialize(ref bytes, num, value.score1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Serialize(ref bytes, num, value.score2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Serialize(ref bytes, num, value.score3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Serialize(ref bytes, num, value.score4, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Serialize(ref bytes, num, value.score5, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalScore);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.superFeverFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<long>>().Serialize(ref bytes, num, value.disconnectUserIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicCategoryName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMirrored);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.ingameCutinCharacterArchiveVoiceGroupIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserPrivateRoomSettings>().Serialize(ref bytes, num, value.privateRoomSettings, formatterResolver);
		}

		public global::Sekai.UserMultiLiveClearRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserMultiLiveClearRequest userMultiLiveClearRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMultiLiveClearRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserMultiLiveClearScoreRequest score;
				global::Sekai.UserMultiLiveClearScoreRequest score2;
				global::Sekai.UserMultiLiveClearScoreRequest score3;
				global::Sekai.UserMultiLiveClearScoreRequest score4;
				global::Sekai.UserMultiLiveClearScoreRequest score5;
				int totalScore;
				bool superFeverFlg;
				global::System.Collections.Generic.List<long> disconnectUserIds;
				string musicCategoryName;
				bool isMirrored;
				global::System.Collections.Generic.List<int> ingameCutinCharacterArchiveVoiceGroupIds;
				global::Sekai.UserPrivateRoomSettings privateRoomSettings;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					score = null;
					score2 = null;
					score3 = null;
					score4 = null;
					score5 = null;
					totalScore = 0;
					superFeverFlg = false;
					disconnectUserIds = null;
					musicCategoryName = null;
					isMirrored = false;
					ingameCutinCharacterArchiveVoiceGroupIds = null;
					privateRoomSettings = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 11u)
						{
							switch (value)
							{
							case 11:
								privateRoomSettings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPrivateRoomSettings>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								ingameCutinCharacterArchiveVoiceGroupIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								isMirrored = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								musicCategoryName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								disconnectUserIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<long>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								superFeverFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 5:
								totalScore = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								score5 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								score4 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								score3 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								score2 = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								score = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLiveClearScoreRequest>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					score = null;
					score2 = null;
					score3 = null;
					score4 = null;
					score5 = null;
					totalScore = 0;
					superFeverFlg = false;
					disconnectUserIds = null;
					musicCategoryName = null;
					isMirrored = false;
					ingameCutinCharacterArchiveVoiceGroupIds = null;
					privateRoomSettings = null;
				}
				readSize = num7 - offset;
				userMultiLiveClearRequest = new global::Sekai.UserMultiLiveClearRequest();
				userMultiLiveClearRequest.score1 = score;
				userMultiLiveClearRequest.score2 = score2;
				userMultiLiveClearRequest.score3 = score3;
				userMultiLiveClearRequest.score4 = score4;
				userMultiLiveClearRequest.score5 = score5;
				userMultiLiveClearRequest.totalScore = totalScore;
				userMultiLiveClearRequest.superFeverFlg = superFeverFlg;
				userMultiLiveClearRequest.disconnectUserIds = disconnectUserIds;
				userMultiLiveClearRequest.musicCategoryName = musicCategoryName;
				userMultiLiveClearRequest.isMirrored = isMirrored;
				userMultiLiveClearRequest.ingameCutinCharacterArchiveVoiceGroupIds = ingameCutinCharacterArchiveVoiceGroupIds;
				userMultiLiveClearRequest.privateRoomSettings = privateRoomSettings;
			}
			return userMultiLiveClearRequest;
		}
	}
}
