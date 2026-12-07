using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PostUserInvitationRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PostUserInvitationRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PostUserInvitationRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "opponentUserId", 0 },
				{ "invitationType", 1 },
				{ "roomId", 2 },
				{ "value", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("opponentUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("invitationType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("roomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("value")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PostUserInvitationRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.opponentUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.invitationType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.roomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.value, formatterResolver);
		}

		public global::Sekai.PostUserInvitationRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PostUserInvitationRequest postUserInvitationRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				postUserInvitationRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long opponentUserId;
				string invitationType;
				string roomId;
				string value;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					opponentUserId = 0L;
					invitationType = null;
					roomId = null;
					value = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value2) && (uint)value2 <= 3u)
						{
							switch (value2)
							{
							case 3:
								value = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								invitationType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								opponentUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					opponentUserId = 0L;
					invitationType = null;
					roomId = null;
					value = null;
				}
				readSize = num7 - offset;
				postUserInvitationRequest = new global::Sekai.PostUserInvitationRequest();
				postUserInvitationRequest.opponentUserId = opponentUserId;
				postUserInvitationRequest.invitationType = invitationType;
				postUserInvitationRequest.roomId = roomId;
				postUserInvitationRequest.value = value;
			}
			return postUserInvitationRequest;
		}
	}
}
