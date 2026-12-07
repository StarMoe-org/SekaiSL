using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserConfigFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserConfig>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserConfigFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "defaultMusicType", 0 },
				{ "isDisplayLoginStatus", 1 },
				{ "friendRequestScope", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultMusicType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDisplayLoginStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendRequestScope")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserConfig value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.defaultMusicType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDisplayLoginStatus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.friendRequestScope, formatterResolver);
		}

		public global::Sekai.UserConfig Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserConfig userConfig;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userConfig = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string defaultMusicType;
				bool isDisplayLoginStatus;
				string friendRequestScope;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					defaultMusicType = null;
					isDisplayLoginStatus = false;
					friendRequestScope = null;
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
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0221;
									}
									defaultMusicType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									isDisplayLoginStatus = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								friendRequestScope = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0221:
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
					defaultMusicType = null;
					isDisplayLoginStatus = false;
					friendRequestScope = null;
				}
				readSize = num7 - offset;
				userConfig = new global::Sekai.UserConfig();
				userConfig.defaultMusicType = defaultMusicType;
				userConfig.isDisplayLoginStatus = isDisplayLoginStatus;
				userConfig.friendRequestScope = friendRequestScope;
			}
			return userConfig;
		}
	}
}
