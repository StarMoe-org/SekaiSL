using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class VolumeSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.VolumeSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public VolumeSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "Bgm", 0 },
				{ "Se", 1 },
				{ "Voice", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Bgm"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Se"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Voice")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.VolumeSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.Bgm);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.Se);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.Voice);
		}

		public global::Sekai.VolumeSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.VolumeSettingData volumeSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				volumeSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float bgm;
				float se;
				float voice;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					bgm = 0f;
					se = 0f;
					voice = 0f;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01f6;
									}
									bgm = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								}
								else
								{
									se = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								voice = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
							}
						}
						IL_01f6:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					bgm = 0f;
					se = 0f;
					voice = 0f;
				}
				readSize = num6 - offset;
				volumeSettingData = new global::Sekai.VolumeSettingData();
				volumeSettingData.Bgm = bgm;
				volumeSettingData.Se = se;
				volumeSettingData.Voice = voice;
			}
			return volumeSettingData;
		}
	}
}
