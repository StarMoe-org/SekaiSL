using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "gameCharacterUnitIds", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitIds") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num2 + (num + offset), value.gameCharacterUnitIds, formatterResolver);
		}

		public global::Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest debugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<int> gameCharacterUnitIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gameCharacterUnitIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num6 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3));
						}
						else
						{
							gameCharacterUnitIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
						}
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
					gameCharacterUnitIds = null;
				}
				readSize = num7 - offset;
				debugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest = new global::Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest();
				debugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest.gameCharacterUnitIds = gameCharacterUnitIds;
			}
			return debugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest;
		}
	}
}
