using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiCustomFixtureBondsHonorLayoutFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiCustomFixtureBondsHonorLayoutFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "position", 0 },
				{ "rotation", 1 },
				{ "mysekaiCustomFixtureId", 2 },
				{ "mysekaiUniqueId", 3 },
				{ "ornamentRotation", 4 },
				{ "bondsHonorId", 5 },
				{ "isFullSize", 6 },
				{ "bondsHonorWordId", 7 },
				{ "isInverse", 8 },
				{ "isUnitVirtualSinger", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiUniqueId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ornamentRotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isFullSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorWordId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isInverse"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isUnitVirtualSinger")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Serialize(ref bytes, num, value.position, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rotation);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCustomFixtureId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiUniqueId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.ornamentRotation);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bondsHonorId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isFullSize);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bondsHonorWordId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isInverse);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isUnitVirtualSinger);
		}

		public global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiCustomFixtureBondsHonorLayout = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.UserMysekaiFixturePosition position;
				int rotation;
				int mysekaiCustomFixtureId;
				string mysekaiUniqueId;
				int ornamentRotation;
				int bondsHonorId;
				int bondsHonorWordId;
				bool isFullSize;
				bool isInverse;
				bool isUnitVirtualSinger;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					position = null;
					rotation = 0;
					mysekaiCustomFixtureId = 0;
					mysekaiUniqueId = null;
					ornamentRotation = 0;
					bondsHonorId = 0;
					bondsHonorWordId = 0;
					isFullSize = false;
					isInverse = false;
					isUnitVirtualSinger = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								isUnitVirtualSinger = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								isInverse = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								bondsHonorWordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								isFullSize = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 5:
								bondsHonorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								ornamentRotation = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								mysekaiUniqueId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiCustomFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								rotation = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								position = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					position = null;
					rotation = 0;
					mysekaiCustomFixtureId = 0;
					mysekaiUniqueId = null;
					ornamentRotation = 0;
					bondsHonorId = 0;
					bondsHonorWordId = 0;
					isFullSize = false;
					isInverse = false;
					isUnitVirtualSinger = false;
				}
				readSize = num7 - offset;
				userMysekaiCustomFixtureBondsHonorLayout = new global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout();
				userMysekaiCustomFixtureBondsHonorLayout.position = position;
				userMysekaiCustomFixtureBondsHonorLayout.rotation = rotation;
				userMysekaiCustomFixtureBondsHonorLayout.mysekaiCustomFixtureId = mysekaiCustomFixtureId;
				userMysekaiCustomFixtureBondsHonorLayout.mysekaiUniqueId = mysekaiUniqueId;
				userMysekaiCustomFixtureBondsHonorLayout.ornamentRotation = ornamentRotation;
				userMysekaiCustomFixtureBondsHonorLayout.bondsHonorId = bondsHonorId;
				userMysekaiCustomFixtureBondsHonorLayout.bondsHonorWordId = bondsHonorWordId;
				userMysekaiCustomFixtureBondsHonorLayout.isFullSize = isFullSize;
				userMysekaiCustomFixtureBondsHonorLayout.isInverse = isInverse;
				userMysekaiCustomFixtureBondsHonorLayout.isUnitVirtualSinger = isUnitVirtualSinger;
			}
			return userMysekaiCustomFixtureBondsHonorLayout;
		}
	}
}
