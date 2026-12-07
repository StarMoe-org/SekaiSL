using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserProfileHonorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserProfileHonor>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserProfileHonorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "seq", 0 },
				{ "profileHonorType", 1 },
				{ "honorId", 2 },
				{ "bondsHonorViewType", 3 },
				{ "bondsHonorWordId", 4 },
				{ "honorLevel", 5 },
				{ "honorBackgroundId", 6 },
				{ "honorWordId", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("profileHonorType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorViewType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorWordId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBackgroundId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorWordId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserProfileHonor value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.profileHonorType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.bondsHonorViewType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bondsHonorWordId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorBackgroundId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorWordId, formatterResolver);
		}

		public global::Sekai.UserProfileHonor Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserProfileHonor userProfileHonor;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userProfileHonor = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int honorLevel;
				int bondsHonorWordId;
				int? honorWordId;
				int? honorBackgroundId;
				string bondsHonorViewType;
				int honorId;
				string profileHonorType;
				int seq;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					honorLevel = 0;
					bondsHonorWordId = 0;
					honorWordId = null;
					honorBackgroundId = null;
					bondsHonorViewType = null;
					honorId = 0;
					profileHonorType = null;
					seq = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								honorWordId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								honorBackgroundId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								honorLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								bondsHonorWordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								bondsHonorViewType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								honorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								profileHonorType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					honorLevel = 0;
					bondsHonorWordId = 0;
					honorWordId = null;
					honorBackgroundId = null;
					bondsHonorViewType = null;
					honorId = 0;
					profileHonorType = null;
					seq = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				userProfileHonor = new global::Sekai.UserProfileHonor();
				userProfileHonor.seq = seq;
				userProfileHonor.profileHonorType = profileHonorType;
				userProfileHonor.honorId = honorId;
				userProfileHonor.bondsHonorViewType = bondsHonorViewType;
				userProfileHonor.honorBackgroundId = honorBackgroundId;
				userProfileHonor.honorWordId = honorWordId;
				userProfileHonor.bondsHonorWordId = bondsHonorWordId;
				userProfileHonor.honorLevel = honorLevel;
			}
			return userProfileHonor;
		}
	}
}
