using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLiveClearRequest
	{
		[global::MessagePack.KeyAttribute("score1")]
		public UserMultiLiveClearScoreRequest score1;

		[global::MessagePack.KeyAttribute("score2")]
		public UserMultiLiveClearScoreRequest score2;

		[global::MessagePack.KeyAttribute("score3")]
		public UserMultiLiveClearScoreRequest score3;

		[global::MessagePack.KeyAttribute("score4")]
		public UserMultiLiveClearScoreRequest score4;

		[global::MessagePack.KeyAttribute("score5")]
		public UserMultiLiveClearScoreRequest score5;

		[global::MessagePack.KeyAttribute("totalScore")]
		public int totalScore;

		[global::MessagePack.KeyAttribute("superFeverFlg")]
		public bool superFeverFlg;

		[global::MessagePack.KeyAttribute("disconnectUserIds")]
		public global::System.Collections.Generic.List<long> disconnectUserIds;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName = string.Empty;

		[global::MessagePack.KeyAttribute("isMirrored")]
		public bool isMirrored;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterArchiveVoiceGroupIds")]
		public global::System.Collections.Generic.List<int> ingameCutinCharacterArchiveVoiceGroupIds;

		[global::MessagePack.KeyAttribute("privateRoomSettings")]
		public UserPrivateRoomSettings privateRoomSettings;
	}
}
