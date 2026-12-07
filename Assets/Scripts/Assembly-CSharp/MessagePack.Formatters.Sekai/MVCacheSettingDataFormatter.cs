using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MVCacheSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MVCacheSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MVCacheSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MVCacheSettingToggleIndexBy3D", 0 },
				{ "MVCacheSettingToggleIndexBy2D", 1 },
				{ "MVCacheSettingToggleIndexByOriginal", 2 },
				{ "Cache3DMVIds", 3 },
				{ "Cache2DMVIds", 4 },
				{ "Cache2DMVEntries", 5 },
				{ "CacheOriginalMVIds", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVCacheSettingToggleIndexBy3D"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVCacheSettingToggleIndexBy2D"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVCacheSettingToggleIndexByOriginal"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Cache3DMVIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Cache2DMVIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Cache2DMVEntries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CacheOriginalMVIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MVCacheSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MVCacheSettingToggleIndexBy3D);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MVCacheSettingToggleIndexBy2D);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MVCacheSettingToggleIndexByOriginal);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.Cache3DMVIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.Cache2DMVIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>>().Serialize(ref bytes, num, value.Cache2DMVEntries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.CacheOriginalMVIds, formatterResolver);
		}

		public global::Sekai.MVCacheSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MVCacheSettingData mVCacheSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mVCacheSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mVCacheSettingToggleIndexBy3D;
				int mVCacheSettingToggleIndexBy2D;
				int mVCacheSettingToggleIndexByOriginal;
				global::System.Collections.Generic.List<int> cache3DMVIds;
				global::System.Collections.Generic.List<int> cache2DMVIds;
				global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> cache2DMVEntries;
				global::System.Collections.Generic.List<int> cacheOriginalMVIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mVCacheSettingToggleIndexBy3D = 0;
					mVCacheSettingToggleIndexBy2D = 0;
					mVCacheSettingToggleIndexByOriginal = 0;
					cache3DMVIds = null;
					cache2DMVIds = null;
					cache2DMVEntries = null;
					cacheOriginalMVIds = null;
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
								cacheOriginalMVIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								cache2DMVEntries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								cache2DMVIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								cache3DMVIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mVCacheSettingToggleIndexByOriginal = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mVCacheSettingToggleIndexBy2D = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								mVCacheSettingToggleIndexBy3D = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mVCacheSettingToggleIndexBy3D = 0;
					mVCacheSettingToggleIndexBy2D = 0;
					mVCacheSettingToggleIndexByOriginal = 0;
					cache3DMVIds = null;
					cache2DMVIds = null;
					cache2DMVEntries = null;
					cacheOriginalMVIds = null;
				}
				readSize = num7 - offset;
				mVCacheSettingData = new global::Sekai.MVCacheSettingData();
				mVCacheSettingData.MVCacheSettingToggleIndexBy3D = mVCacheSettingToggleIndexBy3D;
				mVCacheSettingData.MVCacheSettingToggleIndexBy2D = mVCacheSettingToggleIndexBy2D;
				mVCacheSettingData.MVCacheSettingToggleIndexByOriginal = mVCacheSettingToggleIndexByOriginal;
				mVCacheSettingData.Cache3DMVIds = cache3DMVIds;
				mVCacheSettingData.Cache2DMVIds = cache2DMVIds;
				mVCacheSettingData.Cache2DMVEntries = cache2DMVEntries;
				mVCacheSettingData.CacheOriginalMVIds = cacheOriginalMVIds;
			}
			return mVCacheSettingData;
		}
	}
}
