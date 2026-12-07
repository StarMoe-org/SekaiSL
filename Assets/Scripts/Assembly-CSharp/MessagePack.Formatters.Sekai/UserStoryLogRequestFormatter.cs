using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserStoryLogRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserStoryLogRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserStoryLogRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "noSkip", 0 },
				{ "useSkip", 1 },
				{ "autoFinish", 2 },
				{ "useAuto", 3 },
				{ "fastForward", 4 },
				{ "voice", 5 },
				{ "numPages", 6 },
				{ "continuousPlayStart", 7 },
				{ "playMusicVideo", 8 },
				{ "musicVocalId", 9 },
				{ "musicCategoryName", 10 },
				{ "musicVideoNoSkip", 11 },
				{ "userStoryMusicPlays", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("noSkip"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("useSkip"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("autoFinish"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("useAuto"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fastForward"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("voice"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("numPages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("continuousPlayStart"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playMusicVideo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategoryName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVideoNoSkip"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryMusicPlays")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserStoryLogRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.noSkip);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.useSkip);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.autoFinish);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.useAuto);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fastForward);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.voice);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.numPages);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.continuousPlayStart);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.playMusicVideo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicVocalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicCategoryName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.musicVideoNoSkip);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserStoryMusicPlay[]>().Serialize(ref bytes, num, value.userStoryMusicPlays, formatterResolver);
		}

		public global::Sekai.UserStoryLogRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserStoryLogRequest userStoryLogRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userStoryLogRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int numPages;
				int musicVocalId;
				bool noSkip;
				bool useSkip;
				bool autoFinish;
				bool useAuto;
				bool fastForward;
				bool voice;
				bool continuousPlayStart;
				bool playMusicVideo;
				string musicCategoryName;
				bool musicVideoNoSkip;
				global::Sekai.UserStoryMusicPlay[] userStoryMusicPlays;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					numPages = 0;
					musicVocalId = 0;
					noSkip = false;
					useSkip = false;
					autoFinish = false;
					useAuto = false;
					fastForward = false;
					voice = false;
					continuousPlayStart = false;
					playMusicVideo = false;
					musicCategoryName = null;
					musicVideoNoSkip = false;
					userStoryMusicPlays = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								userStoryMusicPlays = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStoryMusicPlay[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								musicVideoNoSkip = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 10:
								musicCategoryName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								musicVocalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								playMusicVideo = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								continuousPlayStart = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 6:
								numPages = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								voice = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 4:
								fastForward = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								useAuto = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								autoFinish = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								useSkip = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								noSkip = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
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
					numPages = 0;
					musicVocalId = 0;
					noSkip = false;
					useSkip = false;
					autoFinish = false;
					useAuto = false;
					fastForward = false;
					voice = false;
					continuousPlayStart = false;
					playMusicVideo = false;
					musicCategoryName = null;
					musicVideoNoSkip = false;
					userStoryMusicPlays = null;
				}
				readSize = num7 - offset;
				userStoryLogRequest = new global::Sekai.UserStoryLogRequest();
				userStoryLogRequest.numPages = numPages;
				userStoryLogRequest.musicVocalId = musicVocalId;
				userStoryLogRequest.noSkip = noSkip;
				userStoryLogRequest.useSkip = useSkip;
				userStoryLogRequest.autoFinish = autoFinish;
				userStoryLogRequest.useAuto = useAuto;
				userStoryLogRequest.fastForward = fastForward;
				userStoryLogRequest.voice = voice;
				userStoryLogRequest.continuousPlayStart = continuousPlayStart;
				userStoryLogRequest.playMusicVideo = playMusicVideo;
				userStoryLogRequest.musicCategoryName = musicCategoryName;
				userStoryLogRequest.musicVideoNoSkip = musicVideoNoSkip;
				userStoryLogRequest.userStoryMusicPlays = userStoryMusicPlays;
			}
			return userStoryLogRequest;
		}
	}
}
