using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAreaStatus : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string AREA_STATUS_UNRELEASED = "unreleased";

		public const string AREA_STATUS_RELEASED = "released";

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.KeyAttribute("userAreaPlaylistStatus")]
		public UserAreaPlaylistStatus userAreaPlaylistStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		public UserAreaStatusType Type { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			Type = status.TryGetEnum<UserAreaStatusType>();
		}
	}
}
