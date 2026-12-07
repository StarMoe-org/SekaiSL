using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiCraftRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiCraftRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiCraftRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "blueprintId", 0 },
				{ "textureId", 1 },
				{ "cardId", 2 },
				{ "isSpecialTraining", 3 },
				{ "quantity", 4 },
				{ "mysekaiBlueprintTermId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("blueprintId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("textureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isSpecialTraining"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiCraftRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.blueprintId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.textureId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.cardId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.isSpecialTraining, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.quantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.mysekaiBlueprintTermId, formatterResolver);
		}

		public global::Sekai.ApiData.UserMysekaiCraftRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiCraftRequest userMysekaiCraftRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiCraftRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int quantity;
				int? mysekaiBlueprintTermId;
				int blueprintId;
				bool? isSpecialTraining;
				int? cardId;
				int? textureId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					quantity = 0;
					mysekaiBlueprintTermId = null;
					blueprintId = 0;
					isSpecialTraining = null;
					cardId = null;
					textureId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								mysekaiBlueprintTermId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								isSpecialTraining = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								cardId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								textureId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								blueprintId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					quantity = 0;
					mysekaiBlueprintTermId = null;
					blueprintId = 0;
					isSpecialTraining = null;
					cardId = null;
					textureId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiCraftRequest = new global::Sekai.ApiData.UserMysekaiCraftRequest();
				userMysekaiCraftRequest.textureId = textureId;
				userMysekaiCraftRequest.cardId = cardId;
				userMysekaiCraftRequest.isSpecialTraining = isSpecialTraining;
				userMysekaiCraftRequest.blueprintId = blueprintId;
				userMysekaiCraftRequest.mysekaiBlueprintTermId = mysekaiBlueprintTermId;
				userMysekaiCraftRequest.quantity = quantity;
			}
			return userMysekaiCraftRequest;
		}
	}
}
