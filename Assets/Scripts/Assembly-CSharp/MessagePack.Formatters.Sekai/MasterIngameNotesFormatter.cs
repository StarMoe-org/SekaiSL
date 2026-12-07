using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterIngameNotesFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterIngameNotes>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterIngameNotesFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "ingameNoteType", 1 },
				{ "scoreCoefficient", 2 },
				{ "damageBad", 3 },
				{ "damageMiss", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreCoefficient"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("damageBad"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("damageMiss")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterIngameNotes value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ingameNoteType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.scoreCoefficient);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.damageBad);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.damageMiss);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterIngameNotes Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterIngameNotes masterIngameNotes;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterIngameNotes = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string ingameNoteType;
				float scoreCoefficient;
				int damageBad;
				int damageMiss;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					ingameNoteType = null;
					scoreCoefficient = 0f;
					damageBad = 0;
					damageMiss = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								damageMiss = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								damageBad = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								scoreCoefficient = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 1:
								ingameNoteType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					ingameNoteType = null;
					scoreCoefficient = 0f;
					damageBad = 0;
					damageMiss = 0;
				}
				readSize = num7 - offset;
				masterIngameNotes = new global::Sekai.MasterIngameNotes();
				masterIngameNotes.id = id;
				masterIngameNotes.ingameNoteType = ingameNoteType;
				masterIngameNotes.scoreCoefficient = scoreCoefficient;
				masterIngameNotes.damageBad = damageBad;
				masterIngameNotes.damageMiss = damageMiss;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterIngameNotes).OnAfterDeserialize();
			}
			return masterIngameNotes;
		}
	}
}
