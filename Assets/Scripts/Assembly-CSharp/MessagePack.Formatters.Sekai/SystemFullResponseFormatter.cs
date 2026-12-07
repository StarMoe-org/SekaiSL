using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SystemFullResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SystemFullResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SystemFullResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "serverDate", 0 },
				{ "profile", 1 },
				{ "fixedFlg", 2 },
				{ "timezone", 3 },
				{ "appVersions", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serverDate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("profile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fixedFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("timezone"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appVersions")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SystemFullResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.serverDate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.profile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fixedFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.timezone, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SystemAppVersion[]>().Serialize(ref bytes, num, value.appVersions, formatterResolver);
		}

		public global::Sekai.SystemFullResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SystemFullResponse systemFullResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				systemFullResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long serverDate;
				string profile;
				bool fixedFlg;
				string timezone;
				global::Sekai.SystemAppVersion[] appVersions;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					serverDate = 0L;
					profile = null;
					fixedFlg = false;
					timezone = null;
					appVersions = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								appVersions = formatterResolver.GetFormatterWithVerify<global::Sekai.SystemAppVersion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								timezone = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								fixedFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								profile = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								serverDate = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					serverDate = 0L;
					profile = null;
					fixedFlg = false;
					timezone = null;
					appVersions = null;
				}
				readSize = num7 - offset;
				systemFullResponse = new global::Sekai.SystemFullResponse();
				systemFullResponse.serverDate = serverDate;
				systemFullResponse.profile = profile;
				systemFullResponse.fixedFlg = fixedFlg;
				systemFullResponse.timezone = timezone;
				systemFullResponse.appVersions = appVersions;
			}
			return systemFullResponse;
		}
	}
}
