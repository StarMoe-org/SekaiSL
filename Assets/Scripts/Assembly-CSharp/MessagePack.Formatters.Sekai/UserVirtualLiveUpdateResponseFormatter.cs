using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveUpdateResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveUpdateResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveUpdateResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "totalCheerPoint", 1 },
				{ "virtualLiveRewards", 2 },
				{ "cheerPointRewards", 3 },
				{ "privateRoomMemberCountRewards", 4 },
				{ "connectLiveRewards", 5 },
				{ "topRankings", 6 },
				{ "isRankingOutOfPeriod", 7 },
				{ "isCheerPointHighScore", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalCheerPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerPointRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateRoomMemberCountRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("connectLiveRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topRankings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRankingOutOfPeriod"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isCheerPointHighScore")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveUpdateResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.totalCheerPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.virtualLiveRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.cheerPointRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.privateRoomMemberCountRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.connectLiveRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Serialize(ref bytes, num, value.topRankings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isRankingOutOfPeriod);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isCheerPointHighScore);
		}

		public global::Sekai.UserVirtualLiveUpdateResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveUpdateResponse userVirtualLiveUpdateResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveUpdateResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				long totalCheerPoint;
				global::Sekai.UserResource[] virtualLiveRewards;
				global::Sekai.UserResource[] cheerPointRewards;
				global::Sekai.UserResource[] privateRoomMemberCountRewards;
				global::Sekai.UserResource[] connectLiveRewards;
				global::Sekai.UserRanking[] topRankings;
				bool isRankingOutOfPeriod;
				bool isCheerPointHighScore;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					totalCheerPoint = 0L;
					virtualLiveRewards = null;
					cheerPointRewards = null;
					privateRoomMemberCountRewards = null;
					connectLiveRewards = null;
					topRankings = null;
					isRankingOutOfPeriod = false;
					isCheerPointHighScore = false;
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
								isCheerPointHighScore = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								isRankingOutOfPeriod = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 6:
								topRankings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								connectLiveRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								privateRoomMemberCountRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								cheerPointRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								totalCheerPoint = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							default:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					updatedResources = null;
					totalCheerPoint = 0L;
					virtualLiveRewards = null;
					cheerPointRewards = null;
					privateRoomMemberCountRewards = null;
					connectLiveRewards = null;
					topRankings = null;
					isRankingOutOfPeriod = false;
					isCheerPointHighScore = false;
				}
				readSize = num7 - offset;
				userVirtualLiveUpdateResponse = new global::Sekai.UserVirtualLiveUpdateResponse();
				userVirtualLiveUpdateResponse.updatedResources = updatedResources;
				userVirtualLiveUpdateResponse.totalCheerPoint = totalCheerPoint;
				userVirtualLiveUpdateResponse.virtualLiveRewards = virtualLiveRewards;
				userVirtualLiveUpdateResponse.cheerPointRewards = cheerPointRewards;
				userVirtualLiveUpdateResponse.privateRoomMemberCountRewards = privateRoomMemberCountRewards;
				userVirtualLiveUpdateResponse.connectLiveRewards = connectLiveRewards;
				userVirtualLiveUpdateResponse.topRankings = topRankings;
				userVirtualLiveUpdateResponse.isRankingOutOfPeriod = isRankingOutOfPeriod;
				userVirtualLiveUpdateResponse.isCheerPointHighScore = isCheerPointHighScore;
			}
			return userVirtualLiveUpdateResponse;
		}
	}
}
