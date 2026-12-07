using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PlayerFramePartsLayoutItem
	{
		[global::MessagePack.KeyAttribute("partPosition")]
		public string partPosition;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.PlayerFramePartPosition Position => global::CP.TextUtility.StringToEnum(partPosition, global::Sekai.PlayerFramePartPosition.part1);
	}
}
