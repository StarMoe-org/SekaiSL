using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterRankMatchTierFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterRankMatchTier>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterRankMatchTierFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "rankMatchGradeId", 1 },
				{ "rankMatchClassId", 2 },
				{ "tier", 3 },
				{ "totalMusicDifficulty", 4 },
				{ "point", 5 },
				{ "gradeAssetbundleName", 6 },
				{ "tierAssetbundleName", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchGradeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchClassId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tier"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalMusicDifficulty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("point"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gradeAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tierAssetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterRankMatchTier value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchGradeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchClassId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tier);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalMusicDifficulty);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.point);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gradeAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.tierAssetbundleName, formatterResolver);
		}

		public global::Sekai.MasterRankMatchTier Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterRankMatchTier masterRankMatchTier;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterRankMatchTier = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int rankMatchGradeId;
				int rankMatchClassId;
				int tier;
				int totalMusicDifficulty;
				int point;
				string gradeAssetbundleName;
				string tierAssetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					rankMatchGradeId = 0;
					rankMatchClassId = 0;
					tier = 0;
					totalMusicDifficulty = 0;
					point = 0;
					gradeAssetbundleName = null;
					tierAssetbundleName = null;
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
								tierAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								gradeAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								point = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								totalMusicDifficulty = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								tier = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								rankMatchClassId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								rankMatchGradeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					rankMatchGradeId = 0;
					rankMatchClassId = 0;
					tier = 0;
					totalMusicDifficulty = 0;
					point = 0;
					gradeAssetbundleName = null;
					tierAssetbundleName = null;
				}
				readSize = num7 - offset;
				masterRankMatchTier = new global::Sekai.MasterRankMatchTier();
				masterRankMatchTier.id = id;
				masterRankMatchTier.rankMatchGradeId = rankMatchGradeId;
				masterRankMatchTier.rankMatchClassId = rankMatchClassId;
				masterRankMatchTier.tier = tier;
				masterRankMatchTier.totalMusicDifficulty = totalMusicDifficulty;
				masterRankMatchTier.point = point;
				masterRankMatchTier.gradeAssetbundleName = gradeAssetbundleName;
				masterRankMatchTier.tierAssetbundleName = tierAssetbundleName;
			}
			return masterRankMatchTier;
		}
	}
}
