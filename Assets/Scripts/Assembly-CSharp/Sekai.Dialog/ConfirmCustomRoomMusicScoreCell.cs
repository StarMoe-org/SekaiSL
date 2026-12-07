using System;

using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ConfirmCustomRoomMusicScoreCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _playerIndexImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardThumbnail _cardThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _playerNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] _honorParents;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _prepareText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _waitingText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _officialRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _customRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _musicScoreNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _authorNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyPlayLevel _musicDifficultyPlayLevel;

		private global::Sekai.IUIPartsHonor[] _honorImages;

		public void Setup(ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			SetupPlayerInfo(viewData);
			SetupScoreInfo(viewData);
		}

		internal void SetupPlayerInfo(ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			_playerIndexImage.color = global::Sekai.ColorUtility.GetMultiLivePlayerColor(viewData.PlayerIndex);
			_playerNameText.text = viewData.PlayerName;
			global::Sekai.CardThumbnailViewDataBase leaderCardInfo = viewData.LeaderCardInfo;
			if (leaderCardInfo != null)
			{
				_cardThumbnail.Setup(leaderCardInfo, null);
			}
			if (_honorImages == null)
			{
				_honorImages = new global::Sekai.IUIPartsHonor[_honorParents.Length];
			}
			RemoveBeforeHonorImages();
			
		}

		public void SetupScoreInfo(ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			_prepareText.gameObject.SetActive(!viewData.IsReady);
			_waitingText.gameObject.SetActive(value: false);
			if (viewData.IsReady)
			{
				_musicDifficultyPlayLevel.Setup(viewData.Difficulty, viewData.PlayLevel);
				if (!viewData.IsOfficial)
				{
					_musicScoreNameText.SetText(viewData.MusicScoreName);
					_authorNameText.SetText(viewData.AuthorName);
				}
				_waitingText.gameObject.SetActive(viewData.IsScoreSelectMasterOnly && viewData.IsWaitingMasterClient);
				if (!viewData.IsScoreSelectMasterOnly || !viewData.IsWaitingMasterClient)
				{
					_officialRoot.SetActive(viewData.IsOfficial);
					_customRoot.SetActive(!viewData.IsOfficial);
					_musicDifficultyPlayLevel.Show();
					return;
				}
				_prepareText.gameObject.SetActive(value: false);
			}
			_officialRoot.SetActive(value: false);
			_customRoot.SetActive(value: false);
			_musicDifficultyPlayLevel.Hide();
		}

		

		internal void RemoveBeforeHonorImages()
		{
			global::Sekai.IUIPartsHonor[] honorImages = _honorImages;
			if (honorImages == null)
			{
				return;
			}
			for (long num = 0L; num < honorImages.Length; num++)
			{
				global::Sekai.IUIPartsHonor iUIPartsHonor = honorImages[(nint)num];
				if (iUIPartsHonor != null)
				{
					iUIPartsHonor.KillIfLoading();
					_honorImages[(nint)num].Release();
					_honorImages[(nint)num] = null;
					honorImages = _honorImages;
				}
			}
		}

		public void Dispose()
		{
			RemoveBeforeHonorImages();
		}
	}
}
