using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MVOnlyDeckCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MVOnlyDeckCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MVOnlyDeckCacheDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "IsMusicVideoUseOnlyDeck", 0 },
				{ "MVOnlyDeckCharacterDatas", 1 },
				{ "MVOnlyDeckCostumeDatas", 2 },
				{ "MVOnlyDeckFixCostume", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsMusicVideoUseOnlyDeck"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVOnlyDeckCharacterDatas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVOnlyDeckCostumeDatas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVOnlyDeckFixCostume")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MVOnlyDeckCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsMusicVideoUseOnlyDeck);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MVOnlyDeckCharacterLocalData[]>().Serialize(ref bytes, num, value.MVOnlyDeckCharacterDatas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MVOnlyDeckCostumeLocalData[]>().Serialize(ref bytes, num, value.MVOnlyDeckCostumeDatas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MVOnlyDeckFixCostumeLocalData>().Serialize(ref bytes, num, value.MVOnlyDeckFixCostume, formatterResolver);
		}

		public global::Sekai.MVOnlyDeckCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MVOnlyDeckCacheData mVOnlyDeckCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mVOnlyDeckCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isMusicVideoUseOnlyDeck;
				global::Sekai.MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas;
				global::Sekai.MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas;
				global::Sekai.MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isMusicVideoUseOnlyDeck = false;
					mVOnlyDeckCharacterDatas = null;
					mVOnlyDeckCostumeDatas = null;
					mVOnlyDeckFixCostume = null;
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
								mVOnlyDeckFixCostume = formatterResolver.GetFormatterWithVerify<global::Sekai.MVOnlyDeckFixCostumeLocalData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mVOnlyDeckCostumeDatas = formatterResolver.GetFormatterWithVerify<global::Sekai.MVOnlyDeckCostumeLocalData[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mVOnlyDeckCharacterDatas = formatterResolver.GetFormatterWithVerify<global::Sekai.MVOnlyDeckCharacterLocalData[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								isMusicVideoUseOnlyDeck = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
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
					isMusicVideoUseOnlyDeck = false;
					mVOnlyDeckCharacterDatas = null;
					mVOnlyDeckCostumeDatas = null;
					mVOnlyDeckFixCostume = null;
				}
				readSize = num7 - offset;
				mVOnlyDeckCacheData = new global::Sekai.MVOnlyDeckCacheData();
				mVOnlyDeckCacheData.IsMusicVideoUseOnlyDeck = isMusicVideoUseOnlyDeck;
				mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas = mVOnlyDeckCharacterDatas;
				mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas = mVOnlyDeckCostumeDatas;
				mVOnlyDeckCacheData.MVOnlyDeckFixCostume = mVOnlyDeckFixCostume;
			}
			return mVOnlyDeckCacheData;
		}
	}
}
