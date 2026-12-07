using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiCustomFixtureCollectionLayoutFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiCustomFixtureCollectionLayoutFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "position", 0 },
				{ "rotation", 1 },
				{ "mysekaiCustomFixtureId", 2 },
				{ "mysekaiUniqueId", 3 },
				{ "ornamentRotation", 4 },
				{ "customProfileResourceId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiUniqueId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ornamentRotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourceId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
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
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileResourceId);
		}

		public global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiCustomFixtureCollectionLayout = null;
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
				int customProfileResourceId;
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
					customProfileResourceId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								customProfileResourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					customProfileResourceId = 0;
				}
				readSize = num7 - offset;
				userMysekaiCustomFixtureCollectionLayout = new global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout();
				userMysekaiCustomFixtureCollectionLayout.position = position;
				userMysekaiCustomFixtureCollectionLayout.rotation = rotation;
				userMysekaiCustomFixtureCollectionLayout.mysekaiCustomFixtureId = mysekaiCustomFixtureId;
				userMysekaiCustomFixtureCollectionLayout.mysekaiUniqueId = mysekaiUniqueId;
				userMysekaiCustomFixtureCollectionLayout.ornamentRotation = ornamentRotation;
				userMysekaiCustomFixtureCollectionLayout.customProfileResourceId = customProfileResourceId;
			}
			return userMysekaiCustomFixtureCollectionLayout;
		}
	}
}
