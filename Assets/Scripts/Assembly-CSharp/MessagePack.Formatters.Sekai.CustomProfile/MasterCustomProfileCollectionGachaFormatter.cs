using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class MasterCustomProfileCollectionGachaFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCustomProfileCollectionGachaFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "assetbundleName", 2 },
				{ "customProfileGachaBehaviors", 3 },
				{ "customProfileGachaDetails", 4 },
				{ "description", 5 },
				{ "notice", 6 },
				{ "startAt", 7 },
				{ "endAt", 8 },
				{ "customProfileGachaCategory", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaDetails"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("notice"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaCategory")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior[]>().Serialize(ref bytes, num, value.customProfileGachaBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[]>().Serialize(ref bytes, num, value.customProfileGachaDetails, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.notice, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.customProfileGachaCategory, formatterResolver);
		}

		public global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha masterCustomProfileCollectionGacha;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCustomProfileCollectionGacha = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				string assetbundleName;
				global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior[] customProfileGachaBehaviors;
				global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[] customProfileGachaDetails;
				string description;
				string notice;
				long startAt;
				long endAt;
				string customProfileGachaCategory;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					assetbundleName = null;
					customProfileGachaBehaviors = null;
					customProfileGachaDetails = null;
					description = null;
					notice = null;
					startAt = 0L;
					endAt = 0L;
					customProfileGachaCategory = null;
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
								customProfileGachaCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 7:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 6:
								notice = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								customProfileGachaDetails = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								customProfileGachaBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					assetbundleName = null;
					customProfileGachaBehaviors = null;
					customProfileGachaDetails = null;
					description = null;
					notice = null;
					startAt = 0L;
					endAt = 0L;
					customProfileGachaCategory = null;
				}
				readSize = num7 - offset;
				masterCustomProfileCollectionGacha = new global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha();
				masterCustomProfileCollectionGacha.id = id;
				masterCustomProfileCollectionGacha.name = name;
				masterCustomProfileCollectionGacha.assetbundleName = assetbundleName;
				masterCustomProfileCollectionGacha.customProfileGachaBehaviors = customProfileGachaBehaviors;
				masterCustomProfileCollectionGacha.customProfileGachaDetails = customProfileGachaDetails;
				masterCustomProfileCollectionGacha.description = description;
				masterCustomProfileCollectionGacha.notice = notice;
				masterCustomProfileCollectionGacha.startAt = startAt;
				masterCustomProfileCollectionGacha.endAt = endAt;
				masterCustomProfileCollectionGacha.customProfileGachaCategory = customProfileGachaCategory;
			}
			return masterCustomProfileCollectionGacha;
		}
	}
}
