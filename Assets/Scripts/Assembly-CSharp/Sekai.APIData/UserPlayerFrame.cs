using System.Collections.Generic;
using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPlayerFrame : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("playerFrameId")]
		public int playerFrameId;

		[global::MessagePack.KeyAttribute("playerFrameAttachStatus")]
		public string playerFrameAttachStatus;

		[global::MessagePack.KeyAttribute("partsLayout")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> partsLayout;

		[global::MessagePack.KeyAttribute("editCount")]
		public int editCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.PlayerFrameAttachStatus PlayerFrameAttachStatus { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			InitPlayerFrameAttachStatus();
		}

		public void InitPlayerFrameAttachStatus()
		{
			PlayerFrameAttachStatus = global::CP.TextUtility.StringToEnum(playerFrameAttachStatus, global::Sekai.PlayerFrameAttachStatus.first);
		}
	}
}
