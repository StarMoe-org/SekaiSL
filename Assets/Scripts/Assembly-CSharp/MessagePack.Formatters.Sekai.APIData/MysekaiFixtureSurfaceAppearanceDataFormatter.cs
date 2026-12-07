using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MysekaiFixtureSurfaceAppearanceDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiFixtureSurfaceAppearanceDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiFixtureSurfaceAppearanceType", 0 },
				{ "mysekaiFixtureId", 1 },
				{ "textureId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSurfaceAppearanceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("textureId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiFixtureSurfaceAppearanceType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.textureId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiFixtureSurfaceAppearanceData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string mysekaiFixtureSurfaceAppearanceType;
				int mysekaiFixtureId;
				int textureId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiFixtureSurfaceAppearanceType = null;
					mysekaiFixtureId = 0;
					textureId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0210;
									}
									mysekaiFixtureSurfaceAppearanceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									mysekaiFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								textureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
						}
						IL_0210:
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
					mysekaiFixtureSurfaceAppearanceType = null;
					mysekaiFixtureId = 0;
					textureId = 0;
				}
				readSize = num7 - offset;
				mysekaiFixtureSurfaceAppearanceData = new global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData();
				mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureSurfaceAppearanceType = mysekaiFixtureSurfaceAppearanceType;
				mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureId = mysekaiFixtureId;
				mysekaiFixtureSurfaceAppearanceData.textureId = textureId;
				mysekaiFixtureSurfaceAppearanceData.OnAfterDeserialize();
			}
			return mysekaiFixtureSurfaceAppearanceData;
		}
	}
}
