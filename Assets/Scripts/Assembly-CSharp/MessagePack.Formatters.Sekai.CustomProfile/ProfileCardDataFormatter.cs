using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class ProfileCardDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.ProfileCardData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ProfileCardDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "version", 0 },
				{ "generals", 1 },
				{ "generalBackgrounds", 2 },
				{ "storyBackgrounds", 3 },
				{ "standMembers", 4 },
				{ "cardMembers", 5 },
				{ "honors", 6 },
				{ "bondsHonors", 7 },
				{ "texts", 8 },
				{ "collections", 9 },
				{ "others", 10 },
				{ "shapes", 11 },
				{ "stamps", 12 },
				{ "characterIcons", 13 },
				{ "materials", 14 },
				{ "userInterfaceIcons", 15 }
			};
			____stringByteKeys = new byte[16][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("version"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("generals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("generalBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("standMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("texts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collections"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("others"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shapes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("stamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userInterfaceIcons")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.ProfileCardData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 16) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.version);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData>>().Serialize(ref bytes, num, value.generals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.generalBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.storyBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.standMembers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData>>().Serialize(ref bytes, num, value.cardMembers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData>>().Serialize(ref bytes, num, value.honors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>>().Serialize(ref bytes, num, value.bondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData>>().Serialize(ref bytes, num, value.texts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData>>().Serialize(ref bytes, num, value.collections, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.others, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>>().Serialize(ref bytes, num, value.shapes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.stamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.characterIcons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Serialize(ref bytes, num, value.materials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>>().Serialize(ref bytes, num, value.userInterfaceIcons, formatterResolver);
		}

		public global::Sekai.CustomProfile.ProfileCardData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.ProfileCardData profileCardData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				profileCardData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int version;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> collections;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> others;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> characterIcons;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> materials;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> userInterfaceIcons;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					version = 0;
					generals = null;
					generalBackgrounds = null;
					storyBackgrounds = null;
					standMembers = null;
					cardMembers = null;
					honors = null;
					bondsHonors = null;
					texts = null;
					collections = null;
					others = null;
					shapes = null;
					stamps = null;
					characterIcons = null;
					materials = null;
					userInterfaceIcons = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 15u)
						{
							switch (value)
							{
							case 15:
								userInterfaceIcons = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 14:
								materials = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								characterIcons = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								stamps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								shapes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								others = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								collections = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								texts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								bondsHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								honors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								cardMembers = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								standMembers = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								storyBackgrounds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								generalBackgrounds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								generals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								version = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					version = 0;
					generals = null;
					generalBackgrounds = null;
					storyBackgrounds = null;
					standMembers = null;
					cardMembers = null;
					honors = null;
					bondsHonors = null;
					texts = null;
					collections = null;
					others = null;
					shapes = null;
					stamps = null;
					characterIcons = null;
					materials = null;
					userInterfaceIcons = null;
				}
				readSize = num7 - offset;
				profileCardData = new global::Sekai.CustomProfile.ProfileCardData();
				profileCardData.version = version;
				profileCardData.generals = generals;
				profileCardData.generalBackgrounds = generalBackgrounds;
				profileCardData.storyBackgrounds = storyBackgrounds;
				profileCardData.standMembers = standMembers;
				profileCardData.cardMembers = cardMembers;
				profileCardData.honors = honors;
				profileCardData.bondsHonors = bondsHonors;
				profileCardData.texts = texts;
				profileCardData.collections = collections;
				profileCardData.others = others;
				profileCardData.shapes = shapes;
				profileCardData.stamps = stamps;
				profileCardData.characterIcons = characterIcons;
				profileCardData.materials = materials;
				profileCardData.userInterfaceIcons = userInterfaceIcons;
			}
			return profileCardData;
		}
	}
}
