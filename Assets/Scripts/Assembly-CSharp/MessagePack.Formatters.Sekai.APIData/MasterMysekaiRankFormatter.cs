using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiRankFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiRank>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiRankFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiRank", 1 },
				{ "totalExp", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalExp")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiRank value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalExp);
		}

		public global::Sekai.ApiData.MasterMysekaiRank Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiRank masterMysekaiRank;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiRank = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiRank;
				int totalExp;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					mysekaiRank = 0;
					totalExp = 0;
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
									id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
								else
								{
									mysekaiRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								totalExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					id = 0;
					mysekaiRank = 0;
					totalExp = 0;
				}
				readSize = num6 - offset;
				masterMysekaiRank = new global::Sekai.ApiData.MasterMysekaiRank();
				masterMysekaiRank.id = id;
				masterMysekaiRank.mysekaiRank = mysekaiRank;
				masterMysekaiRank.totalExp = totalExp;
			}
			return masterMysekaiRank;
		}
	}
}
