using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterMusicDanceMembersFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterMusicDanceMembers>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMusicDanceMembersFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "musicId", 1 },
				{ "defaultMusicType", 2 },
				{ "characterId1", 3 },
				{ "characterId2", 4 },
				{ "characterId3", 5 },
				{ "characterId4", 6 },
				{ "characterId5", 7 },
				{ "unit1", 8 },
				{ "unit2", 9 },
				{ "unit3", 10 },
				{ "unit4", 11 },
				{ "unit5", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultMusicType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit5")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterMusicDanceMembers value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.defaultMusicType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId3);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId4);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId5);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit4, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit5, formatterResolver);
		}

		public global::Sekai.MasterMusicDanceMembers Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterMusicDanceMembers masterMusicDanceMembers;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMusicDanceMembers = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int musicId;
				string defaultMusicType;
				int characterId;
				int characterId2;
				int characterId3;
				int characterId4;
				int characterId5;
				string unit;
				string unit2;
				string unit3;
				string unit4;
				string unit5;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					musicId = 0;
					defaultMusicType = null;
					characterId = 0;
					characterId2 = 0;
					characterId3 = 0;
					characterId4 = 0;
					characterId5 = 0;
					unit = null;
					unit2 = null;
					unit3 = null;
					unit4 = null;
					unit5 = null;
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
								unit5 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								unit4 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								unit3 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								unit2 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								characterId5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								characterId4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								characterId3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								characterId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								defaultMusicType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					musicId = 0;
					defaultMusicType = null;
					characterId = 0;
					characterId2 = 0;
					characterId3 = 0;
					characterId4 = 0;
					characterId5 = 0;
					unit = null;
					unit2 = null;
					unit3 = null;
					unit4 = null;
					unit5 = null;
				}
				readSize = num7 - offset;
				masterMusicDanceMembers = new global::Sekai.MasterMusicDanceMembers();
				masterMusicDanceMembers.id = id;
				masterMusicDanceMembers.musicId = musicId;
				masterMusicDanceMembers.defaultMusicType = defaultMusicType;
				masterMusicDanceMembers.characterId1 = characterId;
				masterMusicDanceMembers.characterId2 = characterId2;
				masterMusicDanceMembers.characterId3 = characterId3;
				masterMusicDanceMembers.characterId4 = characterId4;
				masterMusicDanceMembers.characterId5 = characterId5;
				masterMusicDanceMembers.unit1 = unit;
				masterMusicDanceMembers.unit2 = unit2;
				masterMusicDanceMembers.unit3 = unit3;
				masterMusicDanceMembers.unit4 = unit4;
				masterMusicDanceMembers.unit5 = unit5;
			}
			return masterMusicDanceMembers;
		}
	}
}
