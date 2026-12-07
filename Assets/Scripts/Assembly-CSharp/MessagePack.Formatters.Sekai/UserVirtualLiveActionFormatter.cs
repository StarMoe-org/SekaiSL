using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveActionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveAction>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveActionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "stampUsages", 0 },
				{ "avatarMotionUsages", 1 },
				{ "penlightColorChangeUsages", 2 },
				{ "jumpCount", 3 },
				{ "commentCount", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("stampUsages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarMotionUsages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColorChangeUsages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("jumpCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("commentCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveAction value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStampUsage>>().Serialize(ref bytes, num, value.stampUsages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage>>().Serialize(ref bytes, num, value.avatarMotionUsages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage>>().Serialize(ref bytes, num, value.penlightColorChangeUsages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.jumpCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.commentCount);
		}

		public global::Sekai.UserVirtualLiveAction Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveAction userVirtualLiveAction;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveAction = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.UserStampUsage> stampUsages;
				global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage> avatarMotionUsages;
				global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage> penlightColorChangeUsages;
				int jumpCount;
				int commentCount;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					stampUsages = null;
					avatarMotionUsages = null;
					penlightColorChangeUsages = null;
					jumpCount = 0;
					commentCount = 0;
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
								commentCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								jumpCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								penlightColorChangeUsages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								avatarMotionUsages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								stampUsages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStampUsage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					stampUsages = null;
					avatarMotionUsages = null;
					penlightColorChangeUsages = null;
					jumpCount = 0;
					commentCount = 0;
				}
				readSize = num7 - offset;
				userVirtualLiveAction = new global::Sekai.UserVirtualLiveAction();
				userVirtualLiveAction.stampUsages = stampUsages;
				userVirtualLiveAction.avatarMotionUsages = avatarMotionUsages;
				userVirtualLiveAction.penlightColorChangeUsages = penlightColorChangeUsages;
				userVirtualLiveAction.jumpCount = jumpCount;
				userVirtualLiveAction.commentCount = commentCount;
			}
			return userVirtualLiveAction;
		}
	}
}
