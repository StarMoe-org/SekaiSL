using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class DebugUserMysekaiGateCharacterVisitResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUserMysekaiGateCharacterVisitResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userMysekaiGate", 0 },
				{ "userMysekaiGateCharacters", 1 },
				{ "mysekaiCharacterTalkWithReadHistories", 2 },
				{ "updatedResources", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkWithReadHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGate>().Serialize(ref bytes, num, value.userMysekaiGate, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>>().Serialize(ref bytes, num, value.userMysekaiGateCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkWithReadHistories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
		}

		public global::Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponse debugUserMysekaiGateCharacterVisitResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUserMysekaiGateCharacterVisitResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> mysekaiCharacterTalkWithReadHistories;
				global::Sekai.SuiteUser updatedResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userMysekaiGate = null;
					userMysekaiGateCharacters = null;
					mysekaiCharacterTalkWithReadHistories = null;
					updatedResources = null;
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
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiCharacterTalkWithReadHistories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userMysekaiGateCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userMysekaiGate = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGate>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userMysekaiGate = null;
					userMysekaiGateCharacters = null;
					mysekaiCharacterTalkWithReadHistories = null;
					updatedResources = null;
				}
				readSize = num7 - offset;
				debugUserMysekaiGateCharacterVisitResponse = new global::Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponse();
				debugUserMysekaiGateCharacterVisitResponse.userMysekaiGate = userMysekaiGate;
				debugUserMysekaiGateCharacterVisitResponse.userMysekaiGateCharacters = userMysekaiGateCharacters;
				debugUserMysekaiGateCharacterVisitResponse.mysekaiCharacterTalkWithReadHistories = mysekaiCharacterTalkWithReadHistories;
				debugUserMysekaiGateCharacterVisitResponse.updatedResources = updatedResources;
			}
			return debugUserMysekaiGateCharacterVisitResponse;
		}
	}
}
