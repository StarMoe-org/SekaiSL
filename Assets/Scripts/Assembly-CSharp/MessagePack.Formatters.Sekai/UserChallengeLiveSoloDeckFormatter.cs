using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserChallengeLiveSoloDeckFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserChallengeLiveSoloDeck>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserChallengeLiveSoloDeckFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "characterId", 0 },
				{ "leader", 1 },
				{ "support1", 2 },
				{ "support2", 3 },
				{ "support3", 4 },
				{ "support4", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("leader"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support4")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserChallengeLiveSoloDeck value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.leader, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support4, formatterResolver);
		}

		public global::Sekai.UserChallengeLiveSoloDeck Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserChallengeLiveSoloDeck userChallengeLiveSoloDeck;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userChallengeLiveSoloDeck = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? support;
				int? support2;
				int? support3;
				int? support4;
				int characterId;
				int? leader;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					support = null;
					support2 = null;
					support3 = null;
					support4 = null;
					characterId = 0;
					leader = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								support = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								support2 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								support3 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								support4 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								leader = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					support = null;
					support2 = null;
					support3 = null;
					support4 = null;
					characterId = 0;
					leader = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userChallengeLiveSoloDeck = new global::Sekai.UserChallengeLiveSoloDeck();
				userChallengeLiveSoloDeck.leader = leader;
				userChallengeLiveSoloDeck.characterId = characterId;
				userChallengeLiveSoloDeck.support1 = support4;
				userChallengeLiveSoloDeck.support2 = support3;
				userChallengeLiveSoloDeck.support3 = support2;
				userChallengeLiveSoloDeck.support4 = support;
			}
			return userChallengeLiveSoloDeck;
		}
	}
}
