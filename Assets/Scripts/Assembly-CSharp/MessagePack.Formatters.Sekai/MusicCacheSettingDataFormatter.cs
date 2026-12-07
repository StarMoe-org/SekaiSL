using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicCacheSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicCacheSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MusicCacheSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "CacheNumType", 0 },
				{ "CachedMusicIds", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CacheNumType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CachedMusicIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicCacheSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicCacheNumType>().Serialize(ref bytes, num, value.CacheNumType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.CachedMusicIds, formatterResolver);
		}

		public global::Sekai.MusicCacheSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicCacheSettingData musicCacheSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicCacheSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.MusicCacheNumType cacheNumType;
				int[] cachedMusicIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					cacheNumType = global::Sekai.MusicCacheNumType.None;
					cachedMusicIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01dd;
								}
								cacheNumType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicCacheNumType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								cachedMusicIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01dd:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					cacheNumType = global::Sekai.MusicCacheNumType.None;
					cachedMusicIds = null;
				}
				readSize = num7 - offset;
				musicCacheSettingData = new global::Sekai.MusicCacheSettingData();
				musicCacheSettingData.CacheNumType = cacheNumType;
				musicCacheSettingData.CachedMusicIds = cachedMusicIds;
			}
			return musicCacheSettingData;
		}
	}
}
