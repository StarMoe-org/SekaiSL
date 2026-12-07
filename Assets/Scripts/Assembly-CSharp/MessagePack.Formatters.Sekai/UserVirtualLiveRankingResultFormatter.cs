using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveRankingResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveRankingResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveRankingResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveId", 0 },
				{ "virtualLiveRankingStatus", 1 },
				{ "ownRanking", 2 },
				{ "higherRankings", 3 },
				{ "lowerRankings", 4 },
				{ "topRankings", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRankingStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ownRanking"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("higherRankings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lowerRankings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topRankings")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveRankingResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveRankingStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking>().Serialize(ref bytes, num, value.ownRanking, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserRanking>>().Serialize(ref bytes, num, value.higherRankings, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserRanking>>().Serialize(ref bytes, num, value.lowerRankings, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserRanking>>().Serialize(ref bytes, num, value.topRankings, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserVirtualLiveRankingResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveRankingResult userVirtualLiveRankingResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveRankingResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveId;
				string virtualLiveRankingStatus;
				global::Sekai.UserRanking ownRanking;
				global::System.Collections.Generic.List<global::Sekai.UserRanking> higherRankings;
				global::System.Collections.Generic.List<global::Sekai.UserRanking> lowerRankings;
				global::System.Collections.Generic.List<global::Sekai.UserRanking> topRankings;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveId = 0;
					virtualLiveRankingStatus = null;
					ownRanking = null;
					higherRankings = null;
					lowerRankings = null;
					topRankings = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								topRankings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserRanking>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								lowerRankings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserRanking>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								higherRankings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserRanking>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								ownRanking = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								virtualLiveRankingStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					virtualLiveId = 0;
					virtualLiveRankingStatus = null;
					ownRanking = null;
					higherRankings = null;
					lowerRankings = null;
					topRankings = null;
				}
				readSize = num7 - offset;
				userVirtualLiveRankingResult = new global::Sekai.UserVirtualLiveRankingResult();
				userVirtualLiveRankingResult.virtualLiveId = virtualLiveId;
				userVirtualLiveRankingResult.virtualLiveRankingStatus = virtualLiveRankingStatus;
				userVirtualLiveRankingResult.ownRanking = ownRanking;
				userVirtualLiveRankingResult.higherRankings = higherRankings;
				userVirtualLiveRankingResult.lowerRankings = lowerRankings;
				userVirtualLiveRankingResult.topRankings = topRankings;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userVirtualLiveRankingResult).OnAfterDeserialize();
			}
			return userVirtualLiveRankingResult;
		}
	}
}
