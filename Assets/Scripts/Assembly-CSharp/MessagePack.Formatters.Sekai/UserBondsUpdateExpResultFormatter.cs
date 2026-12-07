using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserBondsUpdateExpResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserBondsUpdateExpResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserBondsUpdateExpResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "bondsGroupId", 0 },
				{ "expResult", 1 },
				{ "grantedBondsRewards", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("grantedBondsRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserBondsUpdateExpResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bondsGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Serialize(ref bytes, num, value.expResult, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Serialize(ref bytes, num, value.grantedBondsRewards, formatterResolver);
		}

		public global::Sekai.UserBondsUpdateExpResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserBondsUpdateExpResult userBondsUpdateExpResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userBondsUpdateExpResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int bondsGroupId;
				global::Sekai.UpdateExpResult expResult;
				global::System.Collections.Generic.List<global::Sekai.UserResource> grantedBondsRewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					bondsGroupId = 0;
					expResult = null;
					grantedBondsRewards = null;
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
									bondsGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
								else
								{
									expResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								grantedBondsRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					bondsGroupId = 0;
					expResult = null;
					grantedBondsRewards = null;
				}
				readSize = num7 - offset;
				userBondsUpdateExpResult = new global::Sekai.UserBondsUpdateExpResult();
				userBondsUpdateExpResult.bondsGroupId = bondsGroupId;
				userBondsUpdateExpResult.expResult = expResult;
				userBondsUpdateExpResult.grantedBondsRewards = grantedBondsRewards;
			}
			return userBondsUpdateExpResult;
		}
	}
}
