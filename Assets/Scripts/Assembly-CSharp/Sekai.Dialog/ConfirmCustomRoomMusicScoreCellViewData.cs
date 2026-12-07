

namespace Sekai.Dialog
{
	public class ConfirmCustomRoomMusicScoreCellViewData
	{
		public string UserId { get; set; }

		public int PlayerIndex { get; set; }

		public string PlayerName { get; set; }

		public global::Sekai.CardThumbnailViewDataBase LeaderCardInfo { get; set; }

		

		public bool IsReady { get; set; }

		public bool IsScoreSelectMasterOnly { get; set; }

		public bool IsWaitingMasterClient { get; set; }

		public string MusicScoreName { get; set; }

		public string AuthorName { get; set; }

		public global::Sekai.MusicDifficulty Difficulty { get; set; }

		public int PlayLevel { get; set; }

		public bool IsOfficial { get; set; }
	}
}
