using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class LimitedTermScoreRankRewardResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.LimitedTermScoreRankRewardResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public LimitedTermScoreRankRewardResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "obtainedRewards", 0 },
				{ "scoreRankRewardType", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreRankRewardType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.LimitedTermScoreRankRewardResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.obtainedRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreRankRewardType, formatterResolver);
		}

		public global::Sekai.LimitedTermScoreRankRewardResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.LimitedTermScoreRankRewardResult limitedTermScoreRankRewardResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				limitedTermScoreRankRewardResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserResource[] obtainedRewards;
				string scoreRankRewardType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					obtainedRewards = null;
					scoreRankRewardType = null;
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
								obtainedRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								scoreRankRewardType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					obtainedRewards = null;
					scoreRankRewardType = null;
				}
				readSize = num7 - offset;
				limitedTermScoreRankRewardResult = new global::Sekai.LimitedTermScoreRankRewardResult();
				limitedTermScoreRankRewardResult.obtainedRewards = obtainedRewards;
				limitedTermScoreRankRewardResult.scoreRankRewardType = scoreRankRewardType;
			}
			return limitedTermScoreRankRewardResult;
		}
	}
}
