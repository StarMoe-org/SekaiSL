using System;
using System.Collections.Generic;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class MusicSelectCellBase : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public global::Sekai.MusicViewDataBase musicData;

			public bool isSelected;

			public int index;

			public bool isCheck;

			public bool IsOpenTournament;

			public global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomScores;

			public int MusicId => musicData?.SelectedId ?? 0;

			public bool IsPreliminaryTournamentMusic()
			{
				if (IsOpenTournament)
				{
					
				}
				return false;
			}

			public bool HasSelectedCustomScore(global::Sekai.MusicDifficulty difficulty)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> dictionary = selectedCustomScores;
				if (dictionary == null)
				{
					return false;
				}
				if (dictionary.TryGetValue(difficulty, out var value))
				{
					return value != null;
				}
				return false;
			}

			public global::Sekai.MusicClearStatus GetClearStatus(global::Sekai.MusicDifficulty difficulty)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> dictionary = selectedCustomScores;
				if (dictionary != null)
				{
					bool flag = dictionary.TryGetValue(difficulty, out var value);
					if (value != null && flag)
					{
						return value.GetClearStatus();
					}
				}
				return musicData?.GetClearStatus(difficulty) ?? global::Sekai.MusicClearStatus.Undefined;
			}

			public int GetPlayLevel(global::Sekai.MusicDifficulty difficulty)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> dictionary = selectedCustomScores;
				if (dictionary != null)
				{
					bool flag = dictionary.TryGetValue(difficulty, out var value);
					if (value != null && flag)
					{
						return value.playLevel;
					}
				}
				return musicData?.GetPlayLevel(difficulty) ?? 0;
			}
		}

		[global::UnityEngine.SerializeField]
		protected CustomButton button;

		[global::UnityEngine.SerializeField]
		protected bool isSelectOnly;

		protected ViewData viewData;

		public ViewData Data => viewData;

		public global::System.Action<global::Sekai.MusicSelectListCell> OnClickCell { get; set; }

		public bool IsReleased { get; protected set; }

		public abstract void Setup(ViewData viewData, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode, global::System.Action<bool, int> onCheckCellEvent);

		protected abstract void OnClick();
	}
}
