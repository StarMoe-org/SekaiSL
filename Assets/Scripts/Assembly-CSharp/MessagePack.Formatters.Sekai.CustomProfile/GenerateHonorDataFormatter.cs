using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateHonorDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateHonorData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateHonorData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorType);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.level);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.fullSize);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.wordId);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.inverse);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.useUnitVirtualSinger);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missionProgress);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorBackgroundId);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.honorWordId);
		}

		public global::Sekai.CustomProfile.GenerateHonorData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateHonorData generateHonorData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateHonorData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int honorType;
				int id;
				int wordId;
				bool fullSize;
				int level;
				int missionProgress;
				int honorBackgroundId;
				bool inverse;
				bool useUnitVirtualSinger;
				int honorWordId;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					honorType = 0;
					id = 0;
					wordId = 0;
					fullSize = false;
					level = 0;
					missionProgress = 0;
					honorBackgroundId = 0;
					inverse = false;
					useUnitVirtualSinger = false;
					honorWordId = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 9u)
						{
							switch (num3)
							{
							case 9:
								honorWordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 8:
								honorBackgroundId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 7:
								missionProgress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 6:
								useUnitVirtualSinger = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 5:
								inverse = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 4:
								wordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 3:
								fullSize = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 2:
								level = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							default:
								honorType = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num == num3 + 1)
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
					honorType = 0;
					id = 0;
					wordId = 0;
					fullSize = false;
					level = 0;
					missionProgress = 0;
					honorBackgroundId = 0;
					inverse = false;
					useUnitVirtualSinger = false;
					honorWordId = 0;
				}
				readSize = num6 - offset;
				generateHonorData = new global::Sekai.CustomProfile.GenerateHonorData();
				generateHonorData.honorType = honorType;
				generateHonorData.id = id;
				generateHonorData.wordId = wordId;
				generateHonorData.fullSize = fullSize;
				generateHonorData.level = level;
				generateHonorData.missionProgress = missionProgress;
				generateHonorData.honorBackgroundId = honorBackgroundId;
				generateHonorData.inverse = inverse;
				generateHonorData.useUnitVirtualSinger = useUnitVirtualSinger;
				generateHonorData.honorWordId = honorWordId;
			}
			return generateHonorData;
		}
	}
}
