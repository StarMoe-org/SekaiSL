using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterPanelMissionCampaignFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterPanelMissionCampaign>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterPanelMissionCampaignFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "assetbundleName", 2 },
				{ "bgmAssetbundleName", 3 },
				{ "selectableLimit", 4 },
				{ "startAt", 5 },
				{ "progressEndAt", 6 },
				{ "closedAt", 7 },
				{ "panelMissionSheetGroups", 8 },
				{ "informationId", 9 },
				{ "panelMissionSelectionType", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bgmAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectableLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progressEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("closedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionSheetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("informationId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionSelectionType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterPanelMissionCampaign value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.bgmAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selectableLimit);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.progressEndAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.closedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMissionSheetGroup[]>().Serialize(ref bytes, num, value.panelMissionSheetGroups, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.informationId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.panelMissionSelectionType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterPanelMissionCampaign Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterPanelMissionCampaign masterPanelMissionCampaign;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterPanelMissionCampaign = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				string assetbundleName;
				string bgmAssetbundleName;
				int selectableLimit;
				long startAt;
				long progressEndAt;
				long closedAt;
				global::Sekai.MasterPanelMissionSheetGroup[] panelMissionSheetGroups;
				int informationId;
				string panelMissionSelectionType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					assetbundleName = null;
					bgmAssetbundleName = null;
					selectableLimit = 0;
					startAt = 0L;
					progressEndAt = 0L;
					closedAt = 0L;
					panelMissionSheetGroups = null;
					informationId = 0;
					panelMissionSelectionType = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								panelMissionSelectionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								informationId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								panelMissionSheetGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMissionSheetGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								closedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 6:
								progressEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								selectableLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								bgmAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					bgmAssetbundleName = null;
					selectableLimit = 0;
					startAt = 0L;
					progressEndAt = 0L;
					closedAt = 0L;
					panelMissionSheetGroups = null;
					informationId = 0;
					panelMissionSelectionType = null;
				}
				readSize = num7 - offset;
				masterPanelMissionCampaign = new global::Sekai.MasterPanelMissionCampaign();
				masterPanelMissionCampaign.id = id;
				masterPanelMissionCampaign.name = name;
				masterPanelMissionCampaign.assetbundleName = assetbundleName;
				masterPanelMissionCampaign.bgmAssetbundleName = bgmAssetbundleName;
				masterPanelMissionCampaign.selectableLimit = selectableLimit;
				masterPanelMissionCampaign.startAt = startAt;
				masterPanelMissionCampaign.progressEndAt = progressEndAt;
				masterPanelMissionCampaign.closedAt = closedAt;
				masterPanelMissionCampaign.panelMissionSheetGroups = panelMissionSheetGroups;
				masterPanelMissionCampaign.informationId = informationId;
				masterPanelMissionCampaign.panelMissionSelectionType = panelMissionSelectionType;
				masterPanelMissionCampaign.OnAfterDeserialize();
			}
			return masterPanelMissionCampaign;
		}
	}
}
