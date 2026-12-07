using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterBondsHonorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterBondsHonor>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterBondsHonorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "bondsGroupId", 2 },
				{ "gameCharacterUnitId1", 3 },
				{ "gameCharacterUnitId2", 4 },
				{ "honorRarity", 5 },
				{ "levels", 6 },
				{ "name", 7 },
				{ "description", 8 },
				{ "configurableUnitVirtualSinger", 9 },
				{ "pronunciation", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorRarity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("levels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("configurableUnitVirtualSinger"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("pronunciation")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterBondsHonor value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bondsGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.honorRarity, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel>>().Serialize(ref bytes, num, value.levels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.configurableUnitVirtualSinger);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.pronunciation, formatterResolver);
		}

		public global::Sekai.MasterBondsHonor Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterBondsHonor masterBondsHonor;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterBondsHonor = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int seq;
				int bondsGroupId;
				int gameCharacterUnitId;
				int gameCharacterUnitId2;
				string honorRarity;
				global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel> levels;
				string name;
				string description;
				bool configurableUnitVirtualSinger;
				string pronunciation;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					seq = 0;
					bondsGroupId = 0;
					gameCharacterUnitId = 0;
					gameCharacterUnitId2 = 0;
					honorRarity = null;
					levels = null;
					name = null;
					description = null;
					configurableUnitVirtualSinger = false;
					pronunciation = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								pronunciation = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								configurableUnitVirtualSinger = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								levels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								honorRarity = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								gameCharacterUnitId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								bondsGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					seq = 0;
					bondsGroupId = 0;
					gameCharacterUnitId = 0;
					gameCharacterUnitId2 = 0;
					honorRarity = null;
					levels = null;
					name = null;
					description = null;
					configurableUnitVirtualSinger = false;
					pronunciation = null;
				}
				readSize = num7 - offset;
				masterBondsHonor = new global::Sekai.MasterBondsHonor();
				masterBondsHonor.id = id;
				masterBondsHonor.seq = seq;
				masterBondsHonor.bondsGroupId = bondsGroupId;
				masterBondsHonor.gameCharacterUnitId1 = gameCharacterUnitId;
				masterBondsHonor.gameCharacterUnitId2 = gameCharacterUnitId2;
				masterBondsHonor.honorRarity = honorRarity;
				masterBondsHonor.levels = levels;
				masterBondsHonor.name = name;
				masterBondsHonor.description = description;
				masterBondsHonor.configurableUnitVirtualSinger = configurableUnitVirtualSinger;
				masterBondsHonor.pronunciation = pronunciation;
			}
			return masterBondsHonor;
		}
	}
}
