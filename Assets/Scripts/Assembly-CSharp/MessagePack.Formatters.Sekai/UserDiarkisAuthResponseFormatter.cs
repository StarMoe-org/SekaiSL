using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserDiarkisAuthResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserDiarkisAuthResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserDiarkisAuthResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "clientKey", 1 },
				{ "tcpHost", 2 },
				{ "tcpPort", 3 },
				{ "udpHost", 4 },
				{ "udpPort", 5 },
				{ "sid", 6 },
				{ "encryptionKey", 7 },
				{ "encryptionIv", 8 },
				{ "encryptionMacKey", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("clientKey"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tcpHost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tcpPort"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("udpHost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("udpPort"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sid"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("encryptionKey"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("encryptionIv"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("encryptionMacKey")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserDiarkisAuthResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.clientKey, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.tcpHost, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tcpPort);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.udpHost, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.udpPort);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sid, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.encryptionKey, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.encryptionIv, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.encryptionMacKey, formatterResolver);
		}

		public global::Sekai.UserDiarkisAuthResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserDiarkisAuthResponse userDiarkisAuthResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userDiarkisAuthResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				string clientKey;
				string tcpHost;
				int tcpPort;
				string udpHost;
				int udpPort;
				string sid;
				string encryptionKey;
				string encryptionIv;
				string encryptionMacKey;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					clientKey = null;
					tcpHost = null;
					tcpPort = 0;
					udpHost = null;
					udpPort = 0;
					sid = null;
					encryptionKey = null;
					encryptionIv = null;
					encryptionMacKey = null;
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
								encryptionMacKey = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								encryptionIv = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								encryptionKey = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								sid = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								udpPort = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								udpHost = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								tcpPort = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								tcpHost = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								clientKey = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					userId = 0L;
					clientKey = null;
					tcpHost = null;
					tcpPort = 0;
					udpHost = null;
					udpPort = 0;
					sid = null;
					encryptionKey = null;
					encryptionIv = null;
					encryptionMacKey = null;
				}
				readSize = num7 - offset;
				userDiarkisAuthResponse = new global::Sekai.UserDiarkisAuthResponse();
				userDiarkisAuthResponse.userId = userId;
				userDiarkisAuthResponse.clientKey = clientKey;
				userDiarkisAuthResponse.tcpHost = tcpHost;
				userDiarkisAuthResponse.tcpPort = tcpPort;
				userDiarkisAuthResponse.udpHost = udpHost;
				userDiarkisAuthResponse.udpPort = udpPort;
				userDiarkisAuthResponse.sid = sid;
				userDiarkisAuthResponse.encryptionKey = encryptionKey;
				userDiarkisAuthResponse.encryptionIv = encryptionIv;
				userDiarkisAuthResponse.encryptionMacKey = encryptionMacKey;
			}
			return userDiarkisAuthResponse;
		}
	}
}
