using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class Matrix4x4Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Matrix4x4>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Matrix4x4 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 16) + offset;
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m00);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m10);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m20);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m30);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m01);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m11);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m21);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m31);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m02);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m12);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m22);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m32);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m03);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m13);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m23);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.m33);
		}

		public global::UnityEngine.Matrix4x4 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float m;
				float m2;
				float m3;
				float m4;
				float m5;
				float m6;
				float m7;
				float m8;
				float m9;
				float m10;
				float m11;
				float m12;
				float m13;
				float m14;
				float m15;
				float m16;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					m = 0f;
					m2 = 0f;
					m3 = 0f;
					m4 = 0f;
					m5 = 0f;
					m6 = 0f;
					m7 = 0f;
					m8 = 0f;
					m9 = 0f;
					m10 = 0f;
					m11 = 0f;
					m12 = 0f;
					m13 = 0f;
					m14 = 0f;
					m15 = 0f;
					m16 = 0f;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 15u)
						{
							switch (num3)
							{
							case 15:
								m16 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 14:
								m15 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 13:
								m14 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 12:
								m13 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 11:
								m12 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 10:
								m11 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 9:
								m10 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 8:
								m9 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 7:
								m8 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 6:
								m7 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 5:
								m6 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 4:
								m5 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 3:
								m4 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 2:
								m3 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 1:
								m2 = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							default:
								m = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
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
					m = 0f;
					m2 = 0f;
					m3 = 0f;
					m4 = 0f;
					m5 = 0f;
					m6 = 0f;
					m7 = 0f;
					m8 = 0f;
					m9 = 0f;
					m10 = 0f;
					m11 = 0f;
					m12 = 0f;
					m13 = 0f;
					m14 = 0f;
					m15 = 0f;
					m16 = 0f;
				}
				readSize = num6 - offset;
				return new global::UnityEngine.Matrix4x4
				{
					m00 = m,
					m10 = m2,
					m20 = m3,
					m30 = m4,
					m01 = m5,
					m11 = m6,
					m21 = m7,
					m31 = m8,
					m02 = m9,
					m12 = m10,
					m22 = m11,
					m32 = m12,
					m03 = m13,
					m13 = m14,
					m23 = m15,
					m33 = m16
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
