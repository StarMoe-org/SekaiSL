using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class MasterCustomProfileCollectionGachaDetailFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCustomProfileCollectionGachaDetailFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "customProfileGachaId", 1 },
				{ "customProfileResourceType", 2 },
				{ "customProfileResourceId", 3 },
				{ "customProfileResourceQuantity", 4 },
				{ "weight", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourceQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("weight")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileGachaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.customProfileResourceType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileResourceId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileResourceQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.weight);
		}

		public global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail masterCustomProfileCollectionGachaDetail;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCustomProfileCollectionGachaDetail = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int customProfileGachaId;
				string customProfileResourceType;
				int customProfileResourceId;
				int customProfileResourceQuantity;
				int weight;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					customProfileGachaId = 0;
					customProfileResourceType = null;
					customProfileResourceId = 0;
					customProfileResourceQuantity = 0;
					weight = 0;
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
								weight = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								customProfileResourceQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								customProfileResourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								customProfileResourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								customProfileGachaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					customProfileGachaId = 0;
					customProfileResourceType = null;
					customProfileResourceId = 0;
					customProfileResourceQuantity = 0;
					weight = 0;
				}
				readSize = num7 - offset;
				masterCustomProfileCollectionGachaDetail = new global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail();
				masterCustomProfileCollectionGachaDetail.id = id;
				masterCustomProfileCollectionGachaDetail.customProfileGachaId = customProfileGachaId;
				masterCustomProfileCollectionGachaDetail.customProfileResourceType = customProfileResourceType;
				masterCustomProfileCollectionGachaDetail.customProfileResourceId = customProfileResourceId;
				masterCustomProfileCollectionGachaDetail.customProfileResourceQuantity = customProfileResourceQuantity;
				masterCustomProfileCollectionGachaDetail.weight = weight;
			}
			return masterCustomProfileCollectionGachaDetail;
		}
	}
}
