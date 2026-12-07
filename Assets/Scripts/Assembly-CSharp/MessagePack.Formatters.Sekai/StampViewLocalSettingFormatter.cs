using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class StampViewLocalSettingFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StampViewLocalSetting>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public StampViewLocalSettingFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "ScreenStampSetting", 0 },
				{ "MultiLiveStampSetting", 1 },
				{ "VirtualLiveStampSetting", 2 },
				{ "CustomProfileStampSetting", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ScreenStampSetting"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MultiLiveStampSetting"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualLiveStampSetting"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomProfileStampSetting")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StampViewLocalSetting value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Serialize(ref bytes, num, value.ScreenStampSetting, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Serialize(ref bytes, num, value.MultiLiveStampSetting, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Serialize(ref bytes, num, value.VirtualLiveStampSetting, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Serialize(ref bytes, num, value.CustomProfileStampSetting, formatterResolver);
		}

		public global::Sekai.StampViewLocalSetting Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StampViewLocalSetting stampViewLocalSetting;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				stampViewLocalSetting = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.StampLocalSetting screenStampSetting;
				global::Sekai.StampLocalSetting multiLiveStampSetting;
				global::Sekai.StampLocalSetting virtualLiveStampSetting;
				global::Sekai.StampLocalSetting customProfileStampSetting;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					screenStampSetting = null;
					multiLiveStampSetting = null;
					virtualLiveStampSetting = null;
					customProfileStampSetting = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								customProfileStampSetting = formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveStampSetting = formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								multiLiveStampSetting = formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								screenStampSetting = formatterResolver.GetFormatterWithVerify<global::Sekai.StampLocalSetting>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					screenStampSetting = null;
					multiLiveStampSetting = null;
					virtualLiveStampSetting = null;
					customProfileStampSetting = null;
				}
				readSize = num7 - offset;
				stampViewLocalSetting = new global::Sekai.StampViewLocalSetting();
				stampViewLocalSetting.ScreenStampSetting = screenStampSetting;
				stampViewLocalSetting.MultiLiveStampSetting = multiLiveStampSetting;
				stampViewLocalSetting.VirtualLiveStampSetting = virtualLiveStampSetting;
				stampViewLocalSetting.CustomProfileStampSetting = customProfileStampSetting;
			}
			return stampViewLocalSetting;
		}
	}
}
