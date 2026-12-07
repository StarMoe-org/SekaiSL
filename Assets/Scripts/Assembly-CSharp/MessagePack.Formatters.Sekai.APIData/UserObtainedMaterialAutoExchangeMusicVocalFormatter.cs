using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserObtainedMaterialAutoExchangeMusicVocalFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserObtainedMaterialAutoExchangeMusicVocalFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "consumedUserMaterialId", 0 },
				{ "obtainedUserResources", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("consumedUserMaterialId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedUserResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.consumedUserMaterialId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Serialize(ref bytes, num, value.obtainedUserResources, formatterResolver);
		}

		public global::Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal userObtainedMaterialAutoExchangeMusicVocal;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userObtainedMaterialAutoExchangeMusicVocal = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int consumedUserMaterialId;
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedUserResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					consumedUserMaterialId = 0;
					obtainedUserResources = null;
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
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01c8;
								}
								consumedUserMaterialId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
							else
							{
								obtainedUserResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01c8:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					consumedUserMaterialId = 0;
					obtainedUserResources = null;
				}
				readSize = num7 - offset;
				userObtainedMaterialAutoExchangeMusicVocal = new global::Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal();
				userObtainedMaterialAutoExchangeMusicVocal.consumedUserMaterialId = consumedUserMaterialId;
				userObtainedMaterialAutoExchangeMusicVocal.obtainedUserResources = obtainedUserResources;
			}
			return userObtainedMaterialAutoExchangeMusicVocal;
		}
	}
}
