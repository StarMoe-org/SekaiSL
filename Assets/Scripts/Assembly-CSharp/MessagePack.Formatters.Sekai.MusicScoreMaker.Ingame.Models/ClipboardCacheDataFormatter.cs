using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace MessagePack.Formatters.Sekai.MusicScoreMaker.Ingame.Models
{
	public sealed class ClipboardCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.Id, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>>().Serialize(ref bytes, num, value.CopiedNoteList, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>>().Serialize(ref bytes, num, value.CopiedEventDataList, formatterResolver);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.CreatedAt, formatterResolver);
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData clipboardCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				clipboardCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string id;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> copiedEventDataList;
				string createdAt;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = null;
					copiedNoteList = null;
					copiedEventDataList = null;
					createdAt = null;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								createdAt = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 2:
								copiedEventDataList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 1:
								copiedNoteList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							default:
								id = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					id = null;
					copiedNoteList = null;
					copiedEventDataList = null;
					createdAt = null;
				}
				readSize = num6 - offset;
				clipboardCacheData = new global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData();
				clipboardCacheData.Id = id;
				clipboardCacheData.CopiedNoteList = copiedNoteList;
				clipboardCacheData.CopiedEventDataList = copiedEventDataList;
				clipboardCacheData.CreatedAt = createdAt;
			}
			return clipboardCacheData;
		}
	}
}
