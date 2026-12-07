using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSelectListCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton selfButton;

		[global::UnityEngine.SerializeField]
		protected global::CP.ClickDetector selfButtonClickDetector;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject underLineObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MusicSelectListCellHighLightContents highlightContents;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MusicSelectListCellNeutralContents neutralContents;

		protected MusicDifficulty musicDifficulty;

		protected MusicViewDataBase viewData;

		public global::System.Action<global::Sekai.MusicSelectListCell> OnClickSelectedCellEvent;

		public global::System.Action<bool, int> OnCheckCellEvent;

		[global::UnityEngine.SerializeField]
		protected float highlightSizeX;

		[global::UnityEngine.SerializeField]
		protected float highlightSizeY;

		private readonly global::Sekai.UI.MusicSelectCellBase.ViewData _cellData = new global::Sekai.UI.MusicSelectCellBase.ViewData();

		public global::Sekai.UI.MusicSelectListCellNeutralContents NeutralContents => neutralContents;

		public bool EnableSelfButton
		{
			get
			{
				return selfButton.enabled;
			}
			set
			{
				selfButton.enabled = value;
				selfButtonClickDetector.raycastTarget = value;
			}
		}

		public float HighlightSizeX => highlightSizeX;

		public float HighlightSizeY => highlightSizeY;

		public bool VisibleUnderLine
		{
			get
			{
				return underLineObject.activeSelf;
			}
			set
			{
				if (underLineObject.activeSelf != value)
				{
					underLineObject.SetActive(value);
				}
			}
		}

		public MusicViewDataBase ViewData => viewData;

		public virtual void Initialize()
		{
			ChangeNotHighlightedDisplay();
		}

		public virtual void Setup(MusicViewDataBase data, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = MusicSelect.CellViewMode.Live, bool isCheck = false, bool isOpenTournament = false, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomScores = null)
		{
			viewData = data;
			try
			{
				global::Sekai.UI.MusicSelectCellBase.ViewData cellData = _cellData;
				musicDifficulty = difficulty;
				cellData.musicData = viewData;
				global::Sekai.UI.MusicSelectCellBase.ViewData cellData2 = _cellData;
				cellData2.selectedCustomScores = selectedCustomScores;
				cellData2.isSelected = false;
				cellData2.isCheck = isCheck;
				cellData2.IsOpenTournament = isOpenTournament;
				ChangeNotHighlightedDisplay(playAnimation: false);
				highlightContents.Setup(_cellData, difficulty, cellViewMode);
				neutralContents.Setup(_cellData, difficulty, cellViewMode);
				highlightContents.OnClickCheckCellEvent = OnCheckCell;
				neutralContents.OnClickCheckCellEvent = OnCheckCell;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void UpdateViewData(MusicViewDataBase data)
		{
			_cellData.musicData = viewData;
			neutralContents.UpdateViewData(_cellData);
		}

		public virtual void ChangeHighlightDisplay(bool playAnimation = true)
		{
			try
			{
				global::Sekai.UI.MusicSelectListCellHighLightContents musicSelectListCellHighLightContents = highlightContents;
				if (playAnimation)
				{
					musicSelectListCellHighLightContents.SetActiveInFade(active: true);
					neutralContents.SetActiveInFade(active: false);
				}
				else
				{
					musicSelectListCellHighLightContents.SetActive(active: true);
					neutralContents.SetActive(active: false);
				}
				VisibleUnderLine = false;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void LoadJacket()
		{
		}

		public virtual void ChangeNotHighlightedDisplay(bool playAnimation = true)
		{
			global::Sekai.UI.MusicSelectListCellHighLightContents musicSelectListCellHighLightContents = highlightContents;
			if (playAnimation)
			{
				musicSelectListCellHighLightContents.SetActiveInFade(active: false);
				neutralContents.SetActiveInFade(active: true);
			}
			else
			{
				musicSelectListCellHighLightContents.SetActive(active: false);
				neutralContents.SetActive(active: true);
			}
			VisibleUnderLine = true;
		}

		public void UpdateTournamentBadgeActive()
		{
			highlightContents.UpdateTournamentBadgeActive();
			neutralContents.UpdateTournamentBadgeActive();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickSelectedCell()
		{
			OnClickSelectedCellEvent?.Invoke(this);
		}

		public void OnCheckCell(bool isCheck)
		{
			Check(isCheck);
			OnCheckCellEvent?.Invoke(isCheck, currentIndex);
		}

		public void Check(bool isCheck)
		{
			highlightContents.CheckDefault(isCheck);
			neutralContents.CheckDefault(isCheck);
		}

		public void SetMysekaiSettingBGM()
		{
			highlightContents.SetMysekaiSettingBGM();
			neutralContents.SetMysekaiSettingBGM();
		}
	}
}
