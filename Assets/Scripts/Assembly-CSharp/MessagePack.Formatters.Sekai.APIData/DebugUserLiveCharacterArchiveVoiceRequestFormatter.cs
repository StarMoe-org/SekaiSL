using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class DebugUserLiveCharacterArchiveVoiceRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUserLiveCharacterArchiveVoiceRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "operationType", 0 },
				{ "ingameCutinCharacterId", 1 },
				{ "gameCharacterUnitIds", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("operationType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.operationType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.ingameCutinCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.gameCharacterUnitIds, formatterResolver);
		}

		public global::Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequest debugUserLiveCharacterArchiveVoiceRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUserLiveCharacterArchiveVoiceRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string operationType;
				int ingameCutinCharacterId;
				global::System.Collections.Generic.List<int> gameCharacterUnitIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					operationType = null;
					ingameCutinCharacterId = 0;
					gameCharacterUnitIds = null;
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
										goto IL_0221;
									}
									operationType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									ingameCutinCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								gameCharacterUnitIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0221:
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
					operationType = null;
					ingameCutinCharacterId = 0;
					gameCharacterUnitIds = null;
				}
				readSize = num7 - offset;
				debugUserLiveCharacterArchiveVoiceRequest = new global::Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequest();
				debugUserLiveCharacterArchiveVoiceRequest.operationType = operationType;
				debugUserLiveCharacterArchiveVoiceRequest.ingameCutinCharacterId = ingameCutinCharacterId;
				debugUserLiveCharacterArchiveVoiceRequest.gameCharacterUnitIds = gameCharacterUnitIds;
			}
			return debugUserLiveCharacterArchiveVoiceRequest;
		}
	}
}
