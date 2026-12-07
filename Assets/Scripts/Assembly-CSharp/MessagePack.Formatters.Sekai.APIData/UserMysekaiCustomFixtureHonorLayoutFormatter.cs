using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiCustomFixtureHonorLayoutFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiCustomFixtureHonorLayoutFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "position", 0 },
				{ "rotation", 1 },
				{ "mysekaiCustomFixtureId", 2 },
				{ "mysekaiUniqueId", 3 },
				{ "ornamentRotation", 4 },
				{ "honorId", 5 },
				{ "isFullSize", 6 },
				{ "honorBackgroundId", 7 },
				{ "honorWordId", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiUniqueId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ornamentRotation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isFullSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBackgroundId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorWordId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isFullSize);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorBackgroundId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorWordId, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiCustomFixtureHonorLayout = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isFullSize;
				int honorId;
				int ornamentRotation;
				int? honorWordId;
				int? honorBackgroundId;
				string mysekaiUniqueId;
				int mysekaiCustomFixtureId;
				int rotation;
				global::Sekai.ApiData.UserMysekaiFixturePosition position;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					isFullSize = false;
					honorId = 0;
					ornamentRotation = 0;
					honorWordId = null;
					honorBackgroundId = null;
					mysekaiUniqueId = null;
					mysekaiCustomFixtureId = 0;
					rotation = 0;
					position = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								honorWordId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								honorBackgroundId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								isFullSize = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 5:
								honorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								ornamentRotation = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								mysekaiUniqueId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiCustomFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								rotation = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								position = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixturePosition>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					isFullSize = false;
					honorId = 0;
					ornamentRotation = 0;
					honorWordId = null;
					honorBackgroundId = null;
					mysekaiUniqueId = null;
					mysekaiCustomFixtureId = 0;
					rotation = 0;
					position = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiCustomFixtureHonorLayout = new global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout();
				userMysekaiCustomFixtureHonorLayout.position = position;
				userMysekaiCustomFixtureHonorLayout.rotation = rotation;
				userMysekaiCustomFixtureHonorLayout.mysekaiCustomFixtureId = mysekaiCustomFixtureId;
				userMysekaiCustomFixtureHonorLayout.mysekaiUniqueId = mysekaiUniqueId;
				userMysekaiCustomFixtureHonorLayout.honorBackgroundId = honorBackgroundId;
				userMysekaiCustomFixtureHonorLayout.honorWordId = honorWordId;
				userMysekaiCustomFixtureHonorLayout.ornamentRotation = ornamentRotation;
				userMysekaiCustomFixtureHonorLayout.honorId = honorId;
				userMysekaiCustomFixtureHonorLayout.isFullSize = isFullSize;
			}
			return userMysekaiCustomFixtureHonorLayout;
		}
	}
}
