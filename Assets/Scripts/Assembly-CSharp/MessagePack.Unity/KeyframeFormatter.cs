using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class KeyframeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Keyframe>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Keyframe value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			global::UnityEngine.Keyframe keyframe = value;
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, keyframe.time);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, keyframe.value);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, keyframe.inTangent);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, keyframe.outTangent);
		}

		public global::UnityEngine.Keyframe Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float time;
				float value;
				float inTangent;
				float outTangent;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					time = 0f;
					value = 0f;
					inTangent = 0f;
					outTangent = 0f;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								outTangent = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 2:
								inTangent = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 1:
								value = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							default:
								time = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num == num3 + 1)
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
					time = 0f;
					value = 0f;
					inTangent = 0f;
					outTangent = 0f;
				}
				readSize = num6 - offset;
				global::UnityEngine.Keyframe keyframe = default;
				keyframe = new global::UnityEngine.Keyframe(time, value, inTangent, outTangent);
				keyframe.time = time;
				keyframe.value = value;
				keyframe.inTangent = inTangent;
				keyframe.outTangent = outTangent;
				return keyframe;
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
