using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class AnotherUserMusicDifficultyClearCountFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.AnotherUserMusicDifficultyClearCount>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public AnotherUserMusicDifficultyClearCountFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "musicDifficultyType", 0 },
				{ "liveClear", 1 },
				{ "fullCombo", 2 },
				{ "allPerfect", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveClear"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fullCombo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("allPerfect")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.AnotherUserMusicDifficultyClearCount value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicDifficultyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.liveClear);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fullCombo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.allPerfect);
		}

		public global::Sekai.AnotherUserMusicDifficultyClearCount Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				anotherUserMusicDifficultyClearCount = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string musicDifficultyType;
				int liveClear;
				int fullCombo;
				int allPerfect;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					musicDifficultyType = null;
					liveClear = 0;
					fullCombo = 0;
					allPerfect = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								allPerfect = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								fullCombo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								liveClear = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								musicDifficultyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					musicDifficultyType = null;
					liveClear = 0;
					fullCombo = 0;
					allPerfect = 0;
				}
				readSize = num7 - offset;
				anotherUserMusicDifficultyClearCount = new global::Sekai.AnotherUserMusicDifficultyClearCount();
				anotherUserMusicDifficultyClearCount.musicDifficultyType = musicDifficultyType;
				anotherUserMusicDifficultyClearCount.liveClear = liveClear;
				anotherUserMusicDifficultyClearCount.fullCombo = fullCombo;
				anotherUserMusicDifficultyClearCount.allPerfect = allPerfect;
			}
			return anotherUserMusicDifficultyClearCount;
		}
	}
}
