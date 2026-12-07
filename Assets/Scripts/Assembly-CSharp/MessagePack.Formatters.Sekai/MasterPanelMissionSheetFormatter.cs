using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterPanelMissionSheetFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterPanelMissionSheet>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterPanelMissionSheetFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "panelMissionSheetGroupId", 1 },
				{ "name", 2 },
				{ "assetbundleName", 3 },
				{ "seq", 4 },
				{ "panelMissions", 5 },
				{ "rewards", 6 },
				{ "isInitialSelected", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionSheetGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isInitialSelected")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterPanelMissionSheet value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.panelMissionSheetGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMission[]>().Serialize(ref bytes, num, value.panelMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMissionReward[]>().Serialize(ref bytes, num, value.rewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isInitialSelected);
		}

		public global::Sekai.MasterPanelMissionSheet Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterPanelMissionSheet masterPanelMissionSheet;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterPanelMissionSheet = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int panelMissionSheetGroupId;
				string name;
				string assetbundleName;
				int seq;
				global::Sekai.MasterPanelMission[] panelMissions;
				global::Sekai.MasterPanelMissionReward[] rewards;
				bool isInitialSelected;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					panelMissionSheetGroupId = 0;
					name = null;
					assetbundleName = null;
					seq = 0;
					panelMissions = null;
					rewards = null;
					isInitialSelected = false;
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
								isInitialSelected = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 6:
								rewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMissionReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								panelMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								panelMissionSheetGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					panelMissionSheetGroupId = 0;
					name = null;
					assetbundleName = null;
					seq = 0;
					panelMissions = null;
					rewards = null;
					isInitialSelected = false;
				}
				readSize = num7 - offset;
				masterPanelMissionSheet = new global::Sekai.MasterPanelMissionSheet();
				masterPanelMissionSheet.id = id;
				masterPanelMissionSheet.panelMissionSheetGroupId = panelMissionSheetGroupId;
				masterPanelMissionSheet.name = name;
				masterPanelMissionSheet.assetbundleName = assetbundleName;
				masterPanelMissionSheet.seq = seq;
				masterPanelMissionSheet.panelMissions = panelMissions;
				masterPanelMissionSheet.rewards = rewards;
				masterPanelMissionSheet.isInitialSelected = isInitialSelected;
			}
			return masterPanelMissionSheet;
		}
	}
}
