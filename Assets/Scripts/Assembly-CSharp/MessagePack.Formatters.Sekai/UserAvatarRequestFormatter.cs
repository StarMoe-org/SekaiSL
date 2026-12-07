using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAvatarRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAvatarRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAvatarRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "avatarCostumeId", 1 },
				{ "avatarAccessoryId", 2 },
				{ "avatarSkinColorId", 3 },
				{ "avatarCoordinateId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCostumeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarAccessoryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarSkinColorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCoordinateId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAvatarRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarCostumeId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarAccessoryId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarSkinColorId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarCoordinateId, formatterResolver);
		}

		public global::Sekai.UserAvatarRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAvatarRequest userAvatarRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAvatarRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? avatarCostumeId;
				long userId;
				int? avatarCoordinateId;
				int? avatarSkinColorId;
				int? avatarAccessoryId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					avatarCostumeId = null;
					userId = 0L;
					avatarCoordinateId = null;
					avatarSkinColorId = null;
					avatarAccessoryId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								avatarCoordinateId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								avatarSkinColorId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								avatarAccessoryId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								avatarCostumeId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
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
					avatarCostumeId = null;
					userId = 0L;
					avatarCoordinateId = null;
					avatarSkinColorId = null;
					avatarAccessoryId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userAvatarRequest = new global::Sekai.UserAvatarRequest();
				userAvatarRequest.avatarAccessoryId = avatarAccessoryId;
				userAvatarRequest.avatarSkinColorId = avatarSkinColorId;
				userAvatarRequest.avatarCoordinateId = avatarCoordinateId;
				userAvatarRequest.userId = userId;
				userAvatarRequest.avatarCostumeId = avatarCostumeId;
			}
			return userAvatarRequest;
		}
	}
}
