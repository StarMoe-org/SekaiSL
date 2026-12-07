using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserPanelMissionCampaignRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserPanelMissionCampaignRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPanelMissionCampaignRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "panelMissionCampaignId", 0 },
				{ "panelMissionSheetIds", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionCampaignId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionSheetIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserPanelMissionCampaignRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.panelMissionCampaignId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.panelMissionSheetIds, formatterResolver);
		}

		public global::Sekai.UserPanelMissionCampaignRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserPanelMissionCampaignRequest userPanelMissionCampaignRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPanelMissionCampaignRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int panelMissionCampaignId;
				int[] panelMissionSheetIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					panelMissionCampaignId = 0;
					panelMissionSheetIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01c8;
								}
								panelMissionCampaignId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
							else
							{
								panelMissionSheetIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01c8:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					panelMissionCampaignId = 0;
					panelMissionSheetIds = null;
				}
				readSize = num7 - offset;
				userPanelMissionCampaignRequest = new global::Sekai.UserPanelMissionCampaignRequest();
				userPanelMissionCampaignRequest.panelMissionCampaignId = panelMissionCampaignId;
				userPanelMissionCampaignRequest.panelMissionSheetIds = panelMissionSheetIds;
			}
			return userPanelMissionCampaignRequest;
		}
	}
}
