using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiCustomFixtureRecordJacketLayoutFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiCustomFixtureRecordJacketLayoutFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "position", 0 },
				{ "rotation", 1 },
				{ "mysekaiCustomFixtureId", 2 },
				{ "mysekaiUniqueId", 3 },
				{ "mysekaiMusicRecordId", 4 },
				{ "musicAssetVariantId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiUniqueId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecordId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAssetVariantId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Serialize(ref bytes, num, value.position, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rotation);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCustomFixtureId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiUniqueId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiMusicRecordId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.musicAssetVariantId, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiCustomFixtureRecordJacketLayout = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiMusicRecordId;
				int? musicAssetVariantId;
				string mysekaiUniqueId;
				int mysekaiCustomFixtureId;
				int rotation;
				global::Sekai.ApiData.UserMysekaiFixturePosition position;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiMusicRecordId = 0;
					musicAssetVariantId = null;
					mysekaiUniqueId = null;
					mysekaiCustomFixtureId = 0;
					rotation = 0;
					position = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								musicAssetVariantId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								mysekaiMusicRecordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								mysekaiUniqueId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiCustomFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								rotation = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								position = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					mysekaiMusicRecordId = 0;
					musicAssetVariantId = null;
					mysekaiUniqueId = null;
					mysekaiCustomFixtureId = 0;
					rotation = 0;
					position = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiCustomFixtureRecordJacketLayout = new global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout();
				userMysekaiCustomFixtureRecordJacketLayout.position = position;
				userMysekaiCustomFixtureRecordJacketLayout.rotation = rotation;
				userMysekaiCustomFixtureRecordJacketLayout.mysekaiCustomFixtureId = mysekaiCustomFixtureId;
				userMysekaiCustomFixtureRecordJacketLayout.mysekaiUniqueId = mysekaiUniqueId;
				userMysekaiCustomFixtureRecordJacketLayout.musicAssetVariantId = musicAssetVariantId;
				userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId = mysekaiMusicRecordId;
			}
			return userMysekaiCustomFixtureRecordJacketLayout;
		}
	}
}
