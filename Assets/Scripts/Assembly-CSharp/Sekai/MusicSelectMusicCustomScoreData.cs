using System.Collections.Generic;
using Sekai.ApiData;

namespace Sekai
{
	public class MusicSelectMusicCustomScoreData
	{
		public readonly int MusicId;

		public global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> SelectedCustomMusicScoreDic { get; set; }

		public global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> SelectableCustomMusicScoreListDic { get; set; }

		public MusicSelectMusicCustomScoreData(int musicId)
		{
			MusicId = musicId;
			SelectedCustomMusicScoreDic = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>();
			SelectableCustomMusicScoreListDic = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>();
		}

		public bool HasSelectedCustomMusicScore(MusicDifficulty difficulty)
		{
			if (SelectedCustomMusicScoreDic.ContainsKey(difficulty))
			{
				return SelectedCustomMusicScoreDic[difficulty] != null;
			}
			return false;
		}

		public bool HasSelectableCustomMusicScore(MusicDifficulty difficulty)
		{
			if (SelectableCustomMusicScoreListDic.ContainsKey(difficulty))
			{
				return SelectableCustomMusicScoreListDic[difficulty].Count > 0;
			}
			return false;
		}
	}
}
