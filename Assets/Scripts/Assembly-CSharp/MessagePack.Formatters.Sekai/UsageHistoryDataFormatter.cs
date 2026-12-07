using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UsageHistoryDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UsageHistoryData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UsageHistoryDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "StampHistories", 0 },
				{ "CheerfulStampHistories", 1 },
				{ "VirtualLiveHistories", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("StampHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CheerfulStampHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualLiveHistories")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UsageHistoryData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStamp>>().Serialize(ref bytes, num, value.StampHistories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStamp>>().Serialize(ref bytes, num, value.CheerfulStampHistories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
		}

		public global::Sekai.UsageHistoryData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UsageHistoryData usageHistoryData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				usageHistoryData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.UserStamp> stampHistories;
				global::System.Collections.Generic.List<global::Sekai.UserStamp> cheerfulStampHistories;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					stampHistories = null;
					cheerfulStampHistories = null;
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
										goto IL_0232;
									}
									stampHistories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStamp>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									cheerfulStampHistories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStamp>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
							}
						}
						IL_0232:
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
					stampHistories = null;
					cheerfulStampHistories = null;
				}
				readSize = num7 - offset;
				usageHistoryData = new global::Sekai.UsageHistoryData();
				usageHistoryData.StampHistories = stampHistories;
				usageHistoryData.CheerfulStampHistories = cheerfulStampHistories;
			}
			return usageHistoryData;
		}
	}
}
