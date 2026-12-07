using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class UserCustomProfileCardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.UserCustomProfileCard>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCustomProfileCardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "customProfileId", 0 },
				{ "customProfileCardId", 1 },
				{ "thumbnailPath", 2 },
				{ "customProfileCard", 3 },
				{ "seq", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("thumbnailPath"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCard"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.UserCustomProfileCard value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileCardId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.thumbnailPath, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.ProfileCardData>().Serialize(ref bytes, num, value.customProfileCard, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
		}

		public global::Sekai.CustomProfile.UserCustomProfileCard Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.UserCustomProfileCard userCustomProfileCard;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCustomProfileCard = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int customProfileId;
				int customProfileCardId;
				string thumbnailPath;
				global::Sekai.CustomProfile.ProfileCardData customProfileCard;
				int seq;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					customProfileId = 0;
					customProfileCardId = 0;
					thumbnailPath = null;
					customProfileCard = null;
					seq = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								customProfileCard = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.ProfileCardData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								thumbnailPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								customProfileCardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								customProfileId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					customProfileId = 0;
					customProfileCardId = 0;
					thumbnailPath = null;
					customProfileCard = null;
					seq = 0;
				}
				readSize = num7 - offset;
				userCustomProfileCard = new global::Sekai.CustomProfile.UserCustomProfileCard();
				userCustomProfileCard.customProfileId = customProfileId;
				userCustomProfileCard.customProfileCardId = customProfileCardId;
				userCustomProfileCard.thumbnailPath = thumbnailPath;
				userCustomProfileCard.customProfileCard = customProfileCard;
				userCustomProfileCard.seq = seq;
			}
			return userCustomProfileCard;
		}
	}
}
