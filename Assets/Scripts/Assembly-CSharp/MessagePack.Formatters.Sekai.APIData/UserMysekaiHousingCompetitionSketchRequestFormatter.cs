using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiHousingCompetitionSketchRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiHousingCompetitionSketchRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "isBackNumber", 0 },
				{ "mysekaiOwnerUserSubmittedAt", 1 },
				{ "mysekaiSiteId", 2 },
				{ "mysekaiBlueprintId", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isBackNumber"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiOwnerUserSubmittedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isBackNumber);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.mysekaiOwnerUserSubmittedAt, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiBlueprintId);
		}

		public global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest userMysekaiHousingCompetitionSketchRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiHousingCompetitionSketchRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long? mysekaiOwnerUserSubmittedAt;
				int mysekaiBlueprintId;
				int mysekaiSiteId;
				bool isBackNumber;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiOwnerUserSubmittedAt = null;
					mysekaiBlueprintId = 0;
					mysekaiSiteId = 0;
					isBackNumber = false;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								mysekaiBlueprintId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								mysekaiOwnerUserSubmittedAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								isBackNumber = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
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
					mysekaiOwnerUserSubmittedAt = null;
					mysekaiBlueprintId = 0;
					mysekaiSiteId = 0;
					isBackNumber = false;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiHousingCompetitionSketchRequest = new global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest();
				userMysekaiHousingCompetitionSketchRequest.mysekaiOwnerUserSubmittedAt = mysekaiOwnerUserSubmittedAt;
				userMysekaiHousingCompetitionSketchRequest.isBackNumber = isBackNumber;
				userMysekaiHousingCompetitionSketchRequest.mysekaiSiteId = mysekaiSiteId;
				userMysekaiHousingCompetitionSketchRequest.mysekaiBlueprintId = mysekaiBlueprintId;
			}
			return userMysekaiHousingCompetitionSketchRequest;
		}
	}
}
