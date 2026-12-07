using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterIngameJudgeFrameFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterIngameJudgeFrame>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterIngameJudgeFrameFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "ingameNoteType", 1 },
				{ "perfectBefore", 2 },
				{ "perfectAfter", 3 },
				{ "greatBefore", 4 },
				{ "greatAfter", 5 },
				{ "goodBefore", 6 },
				{ "goodAfter", 7 },
				{ "badBefore", 8 },
				{ "badAfter", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("perfectBefore"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("perfectAfter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("greatBefore"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("greatAfter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("goodBefore"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("goodAfter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("badBefore"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("badAfter")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterIngameJudgeFrame value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ingameNoteType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.perfectBefore);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.perfectAfter);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.greatBefore);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.greatAfter);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.goodBefore);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.goodAfter);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.badBefore);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.badAfter);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterIngameJudgeFrame Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterIngameJudgeFrame masterIngameJudgeFrame;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterIngameJudgeFrame = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string ingameNoteType;
				float perfectBefore;
				float perfectAfter;
				float greatBefore;
				float greatAfter;
				float goodBefore;
				float goodAfter;
				float badBefore;
				float badAfter;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					ingameNoteType = null;
					perfectBefore = 0f;
					perfectAfter = 0f;
					greatBefore = 0f;
					greatAfter = 0f;
					goodBefore = 0f;
					goodAfter = 0f;
					badBefore = 0f;
					badAfter = 0f;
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
								badAfter = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 8:
								badBefore = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 7:
								goodAfter = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 6:
								goodBefore = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 5:
								greatAfter = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 4:
								greatBefore = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 3:
								perfectAfter = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 2:
								perfectBefore = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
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
					perfectBefore = 0f;
					perfectAfter = 0f;
					greatBefore = 0f;
					greatAfter = 0f;
					goodBefore = 0f;
					goodAfter = 0f;
					badBefore = 0f;
					badAfter = 0f;
				}
				readSize = num7 - offset;
				masterIngameJudgeFrame = new global::Sekai.MasterIngameJudgeFrame();
				masterIngameJudgeFrame.id = id;
				masterIngameJudgeFrame.ingameNoteType = ingameNoteType;
				masterIngameJudgeFrame.perfectBefore = perfectBefore;
				masterIngameJudgeFrame.perfectAfter = perfectAfter;
				masterIngameJudgeFrame.greatBefore = greatBefore;
				masterIngameJudgeFrame.greatAfter = greatAfter;
				masterIngameJudgeFrame.goodBefore = goodBefore;
				masterIngameJudgeFrame.goodAfter = goodAfter;
				masterIngameJudgeFrame.badBefore = badBefore;
				masterIngameJudgeFrame.badAfter = badAfter;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterIngameJudgeFrame).OnAfterDeserialize();
			}
			return masterIngameJudgeFrame;
		}
	}
}
