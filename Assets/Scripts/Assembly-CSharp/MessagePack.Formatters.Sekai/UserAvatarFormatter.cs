using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAvatarFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAvatar>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAvatarFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "avatarCostumeId", 0 },
				{ "avatarAccessoryId", 1 },
				{ "avatarSkinColorId", 2 },
				{ "avatarCoordinateId", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCostumeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarAccessoryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarSkinColorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCoordinateId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAvatar value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarCostumeId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarAccessoryId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarSkinColorId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.avatarCoordinateId, formatterResolver);
		}

		public global::Sekai.UserAvatar Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAvatar userAvatar;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAvatar = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? avatarCoordinateId;
				int? avatarSkinColorId;
				int? avatarAccessoryId;
				int? avatarCostumeId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					avatarCoordinateId = null;
					avatarSkinColorId = null;
					avatarAccessoryId = null;
					avatarCostumeId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								avatarCoordinateId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								avatarSkinColorId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								avatarAccessoryId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								avatarCostumeId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					avatarCoordinateId = null;
					avatarSkinColorId = null;
					avatarAccessoryId = null;
					avatarCostumeId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userAvatar = new global::Sekai.UserAvatar();
				userAvatar.avatarCostumeId = avatarCostumeId;
				userAvatar.avatarAccessoryId = avatarAccessoryId;
				userAvatar.avatarSkinColorId = avatarSkinColorId;
				userAvatar.avatarCoordinateId = avatarCoordinateId;
			}
			return userAvatar;
		}
	}
}
