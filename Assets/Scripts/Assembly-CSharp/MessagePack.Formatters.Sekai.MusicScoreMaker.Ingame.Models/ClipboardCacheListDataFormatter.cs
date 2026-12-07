using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace MessagePack.Formatters.Sekai.MusicScoreMaker.Ingame.Models
{
	public sealed class ClipboardCacheListDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 1);
			return num + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>>().Serialize(ref bytes, num + offset, value.Caches, formatterResolver);
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData clipboardCacheListData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				clipboardCacheListData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> caches;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					caches = null;
					int num5;
					while (true)
					{
						if (num3 != 0)
						{
							num5 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4));
						}
						else
						{
							caches = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>>().Deserialize(bytes, num4, formatterResolver, out readSize);
							num5 = readSize;
						}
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
					caches = null;
				}
				readSize = num6 - offset;
				clipboardCacheListData = new global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData();
				clipboardCacheListData.Caches = caches;
			}
			return clipboardCacheListData;
		}
	}
}
