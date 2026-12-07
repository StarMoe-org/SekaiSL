using System.Runtime.CompilerServices;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace MessagePack.Formatters.Sekai.MusicScoreMaker.Ingame.Models
{
	public sealed class MusicScoreNoteBaseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 13) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.ticks);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.laneStart);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.laneEnd);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteCategory>().Serialize(ref bytes, num, value.category, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteType>().Serialize(ref bytes, num, value.type, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.speedRatio);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteLineType>().Serialize(ref bytes, num, value.noteLineType, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType>().Serialize(ref bytes, num, value.noteBaseType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.previousConnectionId);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.nextConnectionId);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteDirection>().Serialize(ref bytes, num, value.direction, formatterResolver);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSkip);
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicScoreNoteBase = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.Live.NoteCategory category;
				global::Sekai.Live.NoteType type;
				float speedRatio;
				int id;
				global::Sekai.Live.NoteLineType noteLineType;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType;
				global::Sekai.Live.NoteDirection direction;
				long ticks;
				int laneStart;
				int laneEnd;
				int previousConnectionId;
				int nextConnectionId;
				bool isSkip;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					category = global::Sekai.Live.NoteCategory.Normal;
					type = global::Sekai.Live.NoteType.Default;
					speedRatio = 0f;
					id = 0;
					noteLineType = global::Sekai.Live.NoteLineType.Linear;
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Base;
					direction = global::Sekai.Live.NoteDirection.Default;
					ticks = 0L;
					laneStart = 0;
					laneEnd = 0;
					previousConnectionId = 0;
					nextConnectionId = 0;
					isSkip = false;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 12u)
						{
							switch (num3)
							{
							case 12:
								isSkip = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 11:
								direction = formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteDirection>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 10:
								nextConnectionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 9:
								previousConnectionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 8:
								noteBaseType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 7:
								noteLineType = formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteLineType>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 6:
								speedRatio = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 5:
								type = formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteType>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 4:
								category = formatterResolver.GetFormatterWithVerify<global::Sekai.Live.NoteCategory>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 3:
								laneEnd = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 2:
								laneStart = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								ticks = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					category = global::Sekai.Live.NoteCategory.Normal;
					type = global::Sekai.Live.NoteType.Default;
					speedRatio = 0f;
					id = 0;
					noteLineType = global::Sekai.Live.NoteLineType.Linear;
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Base;
					direction = global::Sekai.Live.NoteDirection.Default;
					ticks = 0L;
					laneStart = 0;
					laneEnd = 0;
					previousConnectionId = 0;
					nextConnectionId = 0;
					isSkip = false;
				}
				readSize = num6 - offset;
				musicScoreNoteBase = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase();
				musicScoreNoteBase.category = category;
				musicScoreNoteBase.type = type;
				musicScoreNoteBase.speedRatio = speedRatio;
				musicScoreNoteBase.id = id;
				musicScoreNoteBase.noteLineType = noteLineType;
				musicScoreNoteBase.noteBaseType = noteBaseType;
				musicScoreNoteBase.direction = direction;
				musicScoreNoteBase.ticks = ticks;
				musicScoreNoteBase.laneStart = laneStart;
				musicScoreNoteBase.laneEnd = laneEnd;
				musicScoreNoteBase.previousConnectionId = previousConnectionId;
				musicScoreNoteBase.nextConnectionId = nextConnectionId;
				musicScoreNoteBase.isSkip = isSkip;
			}
			return musicScoreNoteBase;
		}
	}
}
