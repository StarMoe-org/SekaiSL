using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAuthResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAuthResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAuthResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "sessionToken", 0 },
				{ "appVersion", 1 },
				{ "removeAssetVersion", 2 },
				{ "dataVersion", 3 },
				{ "assetVersion", 4 },
				{ "multiPlayVersion", 5 },
				{ "assetHash", 6 },
				{ "appVersionStatus", 7 },
				{ "updatedResources", 8 },
				{ "isStreamingVirtualLiveForceOpenUser", 9 },
				{ "deviceId", 10 },
				{ "userBanInfo", 11 },
				{ "suiteMasterSplitPath", 12 },
				{ "obtainedBondsRewardIds", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sessionToken"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("removeAssetVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dataVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiPlayVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetHash"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appVersionStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isStreamingVirtualLiveForceOpenUser"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deviceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBanInfo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("suiteMasterSplitPath"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedBondsRewardIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAuthResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sessionToken, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.appVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.removeAssetVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.dataVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.multiPlayVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetHash, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.appVersionStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isStreamingVirtualLiveForceOpenUser);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.deviceId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBanInfo>().Serialize(ref bytes, num, value.userBanInfo, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.suiteMasterSplitPath, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.obtainedBondsRewardIds, formatterResolver);
		}

		public global::Sekai.UserAuthResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAuthResponse userAuthResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAuthResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string sessionToken;
				string appVersion;
				string removeAssetVersion;
				string dataVersion;
				string assetVersion;
				string multiPlayVersion;
				string assetHash;
				string appVersionStatus;
				global::Sekai.SuiteUser updatedResources;
				bool isStreamingVirtualLiveForceOpenUser;
				string deviceId;
				global::Sekai.UserBanInfo userBanInfo;
				string[] suiteMasterSplitPath;
				int[] obtainedBondsRewardIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					sessionToken = null;
					appVersion = null;
					removeAssetVersion = null;
					dataVersion = null;
					assetVersion = null;
					multiPlayVersion = null;
					assetHash = null;
					appVersionStatus = null;
					updatedResources = null;
					isStreamingVirtualLiveForceOpenUser = false;
					deviceId = null;
					userBanInfo = null;
					suiteMasterSplitPath = null;
					obtainedBondsRewardIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								obtainedBondsRewardIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								suiteMasterSplitPath = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								userBanInfo = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBanInfo>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								deviceId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								isStreamingVirtualLiveForceOpenUser = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								appVersionStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								assetHash = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								multiPlayVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								assetVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								dataVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								removeAssetVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								appVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								sessionToken = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					sessionToken = null;
					appVersion = null;
					removeAssetVersion = null;
					dataVersion = null;
					assetVersion = null;
					multiPlayVersion = null;
					assetHash = null;
					appVersionStatus = null;
					updatedResources = null;
					isStreamingVirtualLiveForceOpenUser = false;
					deviceId = null;
					userBanInfo = null;
					suiteMasterSplitPath = null;
					obtainedBondsRewardIds = null;
				}
				readSize = num7 - offset;
				userAuthResponse = new global::Sekai.UserAuthResponse();
				userAuthResponse.sessionToken = sessionToken;
				userAuthResponse.appVersion = appVersion;
				userAuthResponse.removeAssetVersion = removeAssetVersion;
				userAuthResponse.dataVersion = dataVersion;
				userAuthResponse.assetVersion = assetVersion;
				userAuthResponse.multiPlayVersion = multiPlayVersion;
				userAuthResponse.assetHash = assetHash;
				userAuthResponse.appVersionStatus = appVersionStatus;
				userAuthResponse.updatedResources = updatedResources;
				userAuthResponse.isStreamingVirtualLiveForceOpenUser = isStreamingVirtualLiveForceOpenUser;
				userAuthResponse.deviceId = deviceId;
				userAuthResponse.userBanInfo = userBanInfo;
				userAuthResponse.suiteMasterSplitPath = suiteMasterSplitPath;
				userAuthResponse.obtainedBondsRewardIds = obtainedBondsRewardIds;
			}
			return userAuthResponse;
		}
	}
}
