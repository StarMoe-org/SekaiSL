using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserPrivateRoomSettingsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserPrivateRoomSettings>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPrivateRoomSettingsFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "liveRuleType", 0 },
				{ "scoreCalculateType", 1 },
				{ "musicSelectionType", 2 },
				{ "musicDifficultyTypes", 3 },
				{ "deckTotalPowerRangeUpper", 4 },
				{ "deckTotalPowerRangeLower", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveRuleType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreCalculateType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSelectionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckTotalPowerRangeUpper"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deckTotalPowerRangeLower")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserPrivateRoomSettings value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.liveRuleType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreCalculateType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicSelectionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.musicDifficultyTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.deckTotalPowerRangeUpper, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.deckTotalPowerRangeLower, formatterResolver);
		}

		public global::Sekai.UserPrivateRoomSettings Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserPrivateRoomSettings userPrivateRoomSettings;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPrivateRoomSettings = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? deckTotalPowerRangeLower;
				int? deckTotalPowerRangeUpper;
				string[] musicDifficultyTypes;
				string musicSelectionType;
				string scoreCalculateType;
				string liveRuleType;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					deckTotalPowerRangeLower = null;
					deckTotalPowerRangeUpper = null;
					musicDifficultyTypes = null;
					musicSelectionType = null;
					scoreCalculateType = null;
					liveRuleType = null;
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
								deckTotalPowerRangeLower = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								deckTotalPowerRangeUpper = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								musicDifficultyTypes = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								musicSelectionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								scoreCalculateType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								liveRuleType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					deckTotalPowerRangeLower = null;
					deckTotalPowerRangeUpper = null;
					musicDifficultyTypes = null;
					musicSelectionType = null;
					scoreCalculateType = null;
					liveRuleType = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userPrivateRoomSettings = new global::Sekai.UserPrivateRoomSettings();
				userPrivateRoomSettings.liveRuleType = liveRuleType;
				userPrivateRoomSettings.scoreCalculateType = scoreCalculateType;
				userPrivateRoomSettings.musicSelectionType = musicSelectionType;
				userPrivateRoomSettings.musicDifficultyTypes = musicDifficultyTypes;
				userPrivateRoomSettings.deckTotalPowerRangeUpper = deckTotalPowerRangeUpper;
				userPrivateRoomSettings.deckTotalPowerRangeLower = deckTotalPowerRangeLower;
			}
			return userPrivateRoomSettings;
		}
	}
}
