using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalk>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiGameCharacterUnitGroupId", 1 },
				{ "mysekaiCharacterTalkConditionGroupId", 2 },
				{ "mysekaiSiteGroupId", 3 },
				{ "mysekaiCharacterTalkTermId", 4 },
				{ "characterArchiveMysekaiCharacterTalkGroupId", 5 },
				{ "assetbundleName", 6 },
				{ "lua", 7 },
				{ "isEnabledForMulti", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGameCharacterUnitGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkConditionGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTermId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveMysekaiCharacterTalkGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lua"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEnabledForMulti")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalk value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGameCharacterUnitGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkConditionGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkTermId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterArchiveMysekaiCharacterTalkGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.lua, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEnabledForMulti);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalk Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalk = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiGameCharacterUnitGroupId;
				int mysekaiCharacterTalkConditionGroupId;
				int mysekaiSiteGroupId;
				int mysekaiCharacterTalkTermId;
				int characterArchiveMysekaiCharacterTalkGroupId;
				string assetbundleName;
				string lua;
				bool isEnabledForMulti;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiGameCharacterUnitGroupId = 0;
					mysekaiCharacterTalkConditionGroupId = 0;
					mysekaiSiteGroupId = 0;
					mysekaiCharacterTalkTermId = 0;
					characterArchiveMysekaiCharacterTalkGroupId = 0;
					assetbundleName = null;
					lua = null;
					isEnabledForMulti = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								isEnabledForMulti = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								lua = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								characterArchiveMysekaiCharacterTalkGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								mysekaiCharacterTalkTermId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								mysekaiSiteGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiCharacterTalkConditionGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiGameCharacterUnitGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiGameCharacterUnitGroupId = 0;
					mysekaiCharacterTalkConditionGroupId = 0;
					mysekaiSiteGroupId = 0;
					mysekaiCharacterTalkTermId = 0;
					characterArchiveMysekaiCharacterTalkGroupId = 0;
					assetbundleName = null;
					lua = null;
					isEnabledForMulti = false;
				}
				readSize = num7 - offset;
				masterMysekaiCharacterTalk = new global::Sekai.ApiData.MasterMysekaiCharacterTalk();
				masterMysekaiCharacterTalk.id = id;
				masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId = mysekaiGameCharacterUnitGroupId;
				masterMysekaiCharacterTalk.mysekaiCharacterTalkConditionGroupId = mysekaiCharacterTalkConditionGroupId;
				masterMysekaiCharacterTalk.mysekaiSiteGroupId = mysekaiSiteGroupId;
				masterMysekaiCharacterTalk.mysekaiCharacterTalkTermId = mysekaiCharacterTalkTermId;
				masterMysekaiCharacterTalk.characterArchiveMysekaiCharacterTalkGroupId = characterArchiveMysekaiCharacterTalkGroupId;
				masterMysekaiCharacterTalk.assetbundleName = assetbundleName;
				masterMysekaiCharacterTalk.lua = lua;
				masterMysekaiCharacterTalk.isEnabledForMulti = isEnabledForMulti;
				masterMysekaiCharacterTalk.OnAfterDeserialize();
			}
			return masterMysekaiCharacterTalk;
		}
	}
}
