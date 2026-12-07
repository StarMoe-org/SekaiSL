using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class MasterCustomProfileCollectionGachaBehaviorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCustomProfileCollectionGachaBehaviorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "customProfileGachaId", 1 },
				{ "seq", 2 },
				{ "costResourceType", 3 },
				{ "costResourceId", 4 },
				{ "costResourceQuantity", 5 },
				{ "spinCount", 6 },
				{ "executeLimit", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costResourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costResourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costResourceQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("spinCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("executeLimit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customProfileGachaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.costResourceType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costResourceId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costResourceQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.spinCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.executeLimit);
		}

		public global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior masterCustomProfileCollectionGachaBehavior;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCustomProfileCollectionGachaBehavior = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int customProfileGachaId;
				int seq;
				string costResourceType;
				int costResourceId;
				int costResourceQuantity;
				int spinCount;
				int executeLimit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					customProfileGachaId = 0;
					seq = 0;
					costResourceType = null;
					costResourceId = 0;
					costResourceQuantity = 0;
					spinCount = 0;
					executeLimit = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								executeLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								spinCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								costResourceQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								costResourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								costResourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					seq = 0;
					costResourceType = null;
					costResourceId = 0;
					costResourceQuantity = 0;
					spinCount = 0;
					executeLimit = 0;
				}
				readSize = num7 - offset;
				masterCustomProfileCollectionGachaBehavior = new global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior();
				masterCustomProfileCollectionGachaBehavior.id = id;
				masterCustomProfileCollectionGachaBehavior.customProfileGachaId = customProfileGachaId;
				masterCustomProfileCollectionGachaBehavior.seq = seq;
				masterCustomProfileCollectionGachaBehavior.costResourceType = costResourceType;
				masterCustomProfileCollectionGachaBehavior.costResourceId = costResourceId;
				masterCustomProfileCollectionGachaBehavior.costResourceQuantity = costResourceQuantity;
				masterCustomProfileCollectionGachaBehavior.spinCount = spinCount;
				masterCustomProfileCollectionGachaBehavior.executeLimit = executeLimit;
			}
			return masterCustomProfileCollectionGachaBehavior;
		}
	}
}
