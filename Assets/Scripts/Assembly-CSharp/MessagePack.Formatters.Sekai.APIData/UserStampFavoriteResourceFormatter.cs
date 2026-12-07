using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserStampFavoriteResourceFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserStampFavoriteResource>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserStampFavoriteResourceFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userStampFavoriteTabs", 0 },
				{ "userStampFavorites", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStampFavoriteTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStampFavorites")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserStampFavoriteResource value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserStampFavoriteTab>>().Serialize(ref bytes, num, value.userStampFavoriteTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStampFavorite>>().Serialize(ref bytes, num, value.userStampFavorites, formatterResolver);
		}

		public global::Sekai.ApiData.UserStampFavoriteResource Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserStampFavoriteResource userStampFavoriteResource;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userStampFavoriteResource = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserStampFavoriteTab> userStampFavoriteTabs;
				global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> userStampFavorites;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userStampFavoriteTabs = null;
					userStampFavorites = null;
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
									goto IL_01d9;
								}
								userStampFavoriteTabs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserStampFavoriteTab>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								userStampFavorites = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserStampFavorite>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01d9:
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
					userStampFavoriteTabs = null;
					userStampFavorites = null;
				}
				readSize = num7 - offset;
				userStampFavoriteResource = new global::Sekai.ApiData.UserStampFavoriteResource();
				userStampFavoriteResource.userStampFavoriteTabs = userStampFavoriteTabs;
				userStampFavoriteResource.userStampFavorites = userStampFavorites;
			}
			return userStampFavoriteResource;
		}
	}
}
