using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class VirtualLiveWaitingRoom : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("lobbyAssetbundleName")]
		public string lobbyAssetbundleName;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(startAt);
			long timestamp = endAt;
			StartTime = dateTime;
			EndTime = TimeUtility.TimestampToDateTime(timestamp);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
