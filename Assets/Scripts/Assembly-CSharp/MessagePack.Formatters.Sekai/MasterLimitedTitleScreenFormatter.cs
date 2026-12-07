using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterLimitedTitleScreenFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterLimitedTitleScreen>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterLimitedTitleScreenFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "priority", 1 },
				{ "downloadStartAt", 2 },
				{ "downloadEndAt", 3 },
				{ "displayStartAt", 4 },
				{ "displayEndAt", 5 },
				{ "bgAssetbundleName", 6 },
				{ "logoAssetbundleName", 7 },
				{ "bgmAssetbundleName", 8 },
				{ "startEffectAssetbundleName", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("downloadStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("downloadEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bgAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("logoAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bgmAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startEffectAssetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterLimitedTitleScreen value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.downloadStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.downloadEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.displayStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.displayEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.bgAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.logoAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.bgmAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.startEffectAssetbundleName, formatterResolver);
		}

		public global::Sekai.MasterLimitedTitleScreen Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterLimitedTitleScreen masterLimitedTitleScreen;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterLimitedTitleScreen = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int priority;
				long downloadStartAt;
				long downloadEndAt;
				long displayStartAt;
				long displayEndAt;
				string bgAssetbundleName;
				string logoAssetbundleName;
				string bgmAssetbundleName;
				string startEffectAssetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					priority = 0;
					downloadStartAt = 0L;
					downloadEndAt = 0L;
					displayStartAt = 0L;
					displayEndAt = 0L;
					bgAssetbundleName = null;
					logoAssetbundleName = null;
					bgmAssetbundleName = null;
					startEffectAssetbundleName = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								startEffectAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								bgmAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								logoAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								bgAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								displayEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								displayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								downloadEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								downloadStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					priority = 0;
					downloadStartAt = 0L;
					downloadEndAt = 0L;
					displayStartAt = 0L;
					displayEndAt = 0L;
					bgAssetbundleName = null;
					logoAssetbundleName = null;
					bgmAssetbundleName = null;
					startEffectAssetbundleName = null;
				}
				readSize = num7 - offset;
				masterLimitedTitleScreen = new global::Sekai.MasterLimitedTitleScreen();
				masterLimitedTitleScreen.id = id;
				masterLimitedTitleScreen.priority = priority;
				masterLimitedTitleScreen.downloadStartAt = downloadStartAt;
				masterLimitedTitleScreen.downloadEndAt = downloadEndAt;
				masterLimitedTitleScreen.displayStartAt = displayStartAt;
				masterLimitedTitleScreen.displayEndAt = displayEndAt;
				masterLimitedTitleScreen.bgAssetbundleName = bgAssetbundleName;
				masterLimitedTitleScreen.logoAssetbundleName = logoAssetbundleName;
				masterLimitedTitleScreen.bgmAssetbundleName = bgmAssetbundleName;
				masterLimitedTitleScreen.startEffectAssetbundleName = startEffectAssetbundleName;
			}
			return masterLimitedTitleScreen;
		}
	}
}
