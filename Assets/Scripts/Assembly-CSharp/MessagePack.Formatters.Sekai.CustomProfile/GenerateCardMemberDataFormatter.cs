using System.Runtime.CompilerServices;
using Sekai;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateCardMemberDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateCardMemberData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateCardMemberData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard>().Serialize(ref bytes, num, value.UserCard, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.CardMemberType>().Serialize(ref bytes, num, value.type, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.useAfterSpecialTraining);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.showDetail);
		}

		public global::Sekai.CustomProfile.GenerateCardMemberData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateCardMemberData generateCardMemberData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateCardMemberData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserCard userCard;
				global::Sekai.CustomProfile.CardMemberType type;
				bool useAfterSpecialTraining;
				bool showDetail;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					userCard = null;
					type = global::Sekai.CustomProfile.CardMemberType.Invalid;
					useAfterSpecialTraining = false;
					showDetail = false;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								showDetail = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 2:
								useAfterSpecialTraining = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 1:
								type = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.CardMemberType>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							default:
								userCard = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					userCard = null;
					type = global::Sekai.CustomProfile.CardMemberType.Invalid;
					useAfterSpecialTraining = false;
					showDetail = false;
				}
				readSize = num6 - offset;
				generateCardMemberData = new global::Sekai.CustomProfile.GenerateCardMemberData();
				generateCardMemberData.UserCard = userCard;
				generateCardMemberData.type = type;
				generateCardMemberData.useAfterSpecialTraining = useAfterSpecialTraining;
				generateCardMemberData.showDetail = showDetail;
			}
			return generateCardMemberData;
		}
	}
}
