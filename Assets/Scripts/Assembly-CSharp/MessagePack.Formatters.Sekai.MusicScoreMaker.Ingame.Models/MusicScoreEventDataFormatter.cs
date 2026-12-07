using System.Runtime.CompilerServices;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace MessagePack.Formatters.Sekai.MusicScoreMaker.Ingame.Models
{
	public sealed class MusicScoreEventDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType>().Serialize(ref bytes, num, value.eventType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.ticks);
			return num - offset + formatterResolver.GetFormatterWithVerify<object>().Serialize(ref bytes, num, value.changeValue, formatterResolver);
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicScoreEventData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType;
				long ticks;
				object changeValue;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = 0;
					eventType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM;
					ticks = 0L;
					changeValue = null;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								changeValue = formatterResolver.GetFormatterWithVerify<object>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 2:
								ticks = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4, out readSize);
								break;
							case 1:
								eventType = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					id = 0;
					eventType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM;
					ticks = 0L;
					changeValue = null;
				}
				readSize = num6 - offset;
				musicScoreEventData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData();
				musicScoreEventData.id = id;
				musicScoreEventData.eventType = eventType;
				musicScoreEventData.ticks = ticks;
				musicScoreEventData.changeValue = changeValue;
			}
			return musicScoreEventData;
		}
	}
}
