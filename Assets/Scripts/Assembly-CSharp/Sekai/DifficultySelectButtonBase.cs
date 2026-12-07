using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class DifficultySelectButtonBase : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public MusicDifficulty Difficulty;

			public MasterMusicDifficultyModel MasterMusicDifficultyModel;

			public global::Sekai.ApiData.UserCustomMusicScorePublishedResponse SelectedCustomMusicScoreResponse;

			public bool HasCustomMusicScore;

			public global::System.Action<global::Sekai.MusicDifficulty, bool> OnClickDifficulty;

			public global::System.Action<global::Sekai.MusicDifficulty> OnClickChangeMusicScoreBalloon;

			public bool IsSelectedCustomMusicScore => SelectedCustomMusicScoreResponse != null;

			public int GetPlayLevel()
			{
				return SelectedCustomMusicScoreResponse?.playLevel ?? MasterMusicDifficultyModel?.PlayLevel ?? 0;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _selectedCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh difficultyLevel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh difficultyText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _customMusicScoreDifficultyTextRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _customMusicScoreIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _customMusicScoreDifficultyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton difficultyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect difficultyLevelTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect difficultyTextTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _customDifficultyIconTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _customDifficultyTextTapEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _customDifficultyBalloonCoverObject;

		[global::UnityEngine.SerializeField]
		private MusicDifficulty musicDifficulty;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _changeMusicScoreBalloonButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _hasCustomMusicScoreBalloonObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedCustomMusicScoreIcon;

		private global::System.Action<global::Sekai.MusicDifficulty, bool> _onClickChangeDifficulty;

		private ViewData _viewData;

		public MusicDifficulty Difficulty => musicDifficulty;

		public void Setup(ViewData viewData)
		{
			_viewData = viewData;
			ViewData viewData2 = _viewData;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			int num;
			if (viewData2 != null)
			{
				MasterMusicDifficultyModel masterMusicDifficultyModel = viewData2.MasterMusicDifficultyModel;
				global::Sekai.ApiData.UserCustomMusicScorePublishedResponse selectedCustomMusicScoreResponse;
				if (masterMusicDifficultyModel != null)
				{
					selectedCustomMusicScoreResponse = viewData2.SelectedCustomMusicScoreResponse;
					customTextMesh = difficultyLevel;
					if (selectedCustomMusicScoreResponse != null)
					{
						num = selectedCustomMusicScoreResponse.playLevel;
						goto IL_0112;
					}
					num = masterMusicDifficultyModel.PlayLevel;
				}
				else
				{
					if (!viewData2.HasCustomMusicScore)
					{
						SetupEmpty(isSelected: false, viewData2.OnClickDifficulty);
						return;
					}
					selectedCustomMusicScoreResponse = viewData2.SelectedCustomMusicScoreResponse;
					customTextMesh = difficultyLevel;
					if (selectedCustomMusicScoreResponse != null)
					{
						num = selectedCustomMusicScoreResponse.playLevel;
						goto IL_0112;
					}
					num = 0;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"ViewData is null for Difficulty: {musicDifficulty}");
				return;
			}
			IL_0112:
			customTextMesh.text = num.ToString();
			difficultyButton.RemoveAllAndAddListener(OnClickDifficulty);
			ViewData viewData3 = _viewData;
			difficultyText.text = MusicUtility.GetDifficultyString(viewData3.Difficulty);
			MusicDifficulty difficulty = _viewData.Difficulty;
			_customMusicScoreDifficultyText.text = MusicUtility.GetDifficultyString(difficulty);
			_onClickChangeDifficulty = _viewData.OnClickDifficulty;
			difficultyButton.enabled = true;
			SetSelected(isSelected: false);
			_changeMusicScoreBalloonButton.RemoveAllAndAddListener(OnClickChangeMusicScoreBalloon);
			_selectedCustomMusicScoreIcon.color = ColorUtility.GetDifficultyColor(musicDifficulty);
			ViewData viewData4 = _viewData;
			_customMusicScoreDifficultyTextRoot.SetActive(viewData4.SelectedCustomMusicScoreResponse != null);
			ViewData viewData5 = _viewData;
			difficultyText.SetActive(viewData5.SelectedCustomMusicScoreResponse == null);
		}

		public virtual void SetupEmpty(bool isSelected, global::System.Action<global::Sekai.MusicDifficulty, bool> onClickMethod, bool isSelectable = true)
		{
			_viewData = null;
			difficultyButton.enabled = isSelectable;
			difficultyButton.interactable = isSelectable;
			difficultyButton.RemoveAllAndAddListener(OnClickDifficulty);
			difficultyLevel.text = "-";
			_onClickChangeDifficulty = onClickMethod;
			global::Sekai.UI.CustomTextMesh customTextMesh = difficultyLevel;
			float r;
			float g;
			float b;
			float a;
			if (!isSelected)
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				r = ColorUtility.SEKAI_BLACK_ALPHA_1.r;
				g = ColorUtility.SEKAI_BLACK_ALPHA_1.g;
				b = ColorUtility.SEKAI_BLACK_ALPHA_1.b;
				a = ColorUtility.SEKAI_BLACK_ALPHA_1.a;
			}
			customTextMesh.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			global::Sekai.UI.CustomTextMesh customTextMesh2 = difficultyText;
			float a2;
			float b3;
			float g3;
			float r3;
			if (isSelected)
			{
				global::UnityEngine.Color difficultyColor = ColorUtility.GetDifficultyColor(musicDifficulty);
				float r2 = difficultyColor.r;
				float g2 = difficultyColor.g;
				float b2 = difficultyColor.b;
				a2 = difficultyColor.a;
				b3 = b2;
				g3 = g2;
				r3 = r2;
			}
			else
			{
				r3 = 1f;
				g3 = 1f;
				b3 = 1f;
				a2 = 1f;
			}
			customTextMesh2.color = new global::UnityEngine.Color
			{
				r = r3,
				g = g3,
				b = b3,
				a = a2
			};
			global::Sekai.UI.CustomTextMesh customMusicScoreDifficultyText = _customMusicScoreDifficultyText;
			float a3;
			float b5;
			float g5;
			float r5;
			if (isSelected)
			{
				global::UnityEngine.Color difficultyColor2 = ColorUtility.GetDifficultyColor(musicDifficulty);
				float r4 = difficultyColor2.r;
				float g4 = difficultyColor2.g;
				float b4 = difficultyColor2.b;
				a3 = difficultyColor2.a;
				b5 = b4;
				g5 = g4;
				r5 = r4;
			}
			else
			{
				r5 = 1f;
				g5 = 1f;
				b5 = 1f;
				a3 = 1f;
			}
			customMusicScoreDifficultyText.color = new global::UnityEngine.Color
			{
				r = r5,
				g = g5,
				b = b5,
				a = a3
			};
			_hasCustomMusicScoreBalloonObject.SetActive(value: false);
			_changeMusicScoreBalloonButton.SetActive(isActive: false);
			_customMusicScoreDifficultyTextRoot.SetActive(value: false);
			difficultyText.SetActive(value: true);
			ShowsSelectedView(isSelected);
		}

		public void OnClickDifficulty()
		{
			_onClickChangeDifficulty?.Invoke(musicDifficulty, arg2: true);
		}

		private void OnClickChangeMusicScoreBalloon()
		{
			_viewData.OnClickChangeMusicScoreBalloon?.Invoke(musicDifficulty);
		}

		public void SetSelected(bool isSelected)
		{
			difficultyLevelTapEffect.KillFadeTween();
			difficultyTextTapEffect.KillFadeTween();
			_customDifficultyIconTapEffect.KillFadeTween();
			_customDifficultyTextTapEffect.KillFadeTween();
			SetupView(isSelected);
		}

		private void SetupView(bool isSelected)
		{
			ShowsSelectedView(isSelected);
			global::Sekai.UI.CustomTextMesh customTextMesh = difficultyLevel;
			float r;
			float g;
			float b;
			float a;
			if (!isSelected)
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				r = ColorUtility.SEKAI_BLACK_ALPHA_1.r;
				g = ColorUtility.SEKAI_BLACK_ALPHA_1.g;
				b = ColorUtility.SEKAI_BLACK_ALPHA_1.b;
				a = ColorUtility.SEKAI_BLACK_ALPHA_1.a;
			}
			customTextMesh.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			global::Sekai.UI.CustomTextMesh customTextMesh2 = difficultyText;
			float a2;
			float b3;
			float g3;
			float r3;
			if (isSelected)
			{
				global::UnityEngine.Color difficultyColor = ColorUtility.GetDifficultyColor(musicDifficulty);
				float r2 = difficultyColor.r;
				float g2 = difficultyColor.g;
				float b2 = difficultyColor.b;
				a2 = difficultyColor.a;
				b3 = b2;
				g3 = g2;
				r3 = r2;
			}
			else
			{
				r3 = 1f;
				g3 = 1f;
				b3 = 1f;
				a2 = 1f;
			}
			customTextMesh2.color = new global::UnityEngine.Color
			{
				r = r3,
				g = g3,
				b = b3,
				a = a2
			};
			global::Sekai.UI.CustomTextMesh customMusicScoreDifficultyText = _customMusicScoreDifficultyText;
			float a3;
			float b5;
			float g5;
			float r5;
			if (isSelected)
			{
				global::UnityEngine.Color difficultyColor2 = ColorUtility.GetDifficultyColor(musicDifficulty);
				float r4 = difficultyColor2.r;
				float g4 = difficultyColor2.g;
				float b4 = difficultyColor2.b;
				a3 = difficultyColor2.a;
				b5 = b4;
				g5 = g4;
				r5 = r4;
			}
			else
			{
				r5 = 1f;
				g5 = 1f;
				b5 = 1f;
				a3 = 1f;
			}
			customMusicScoreDifficultyText.color = new global::UnityEngine.Color
			{
				r = r5,
				g = g5,
				b = b5,
				a = a3
			};
			global::Sekai.UI.CustomImage customMusicScoreIcon = _customMusicScoreIcon;
			float a4;
			float b7;
			float g7;
			float r7;
			if (isSelected)
			{
				global::UnityEngine.Color difficultyColor3 = ColorUtility.GetDifficultyColor(musicDifficulty);
				float r6 = difficultyColor3.r;
				float g6 = difficultyColor3.g;
				float b6 = difficultyColor3.b;
				a4 = difficultyColor3.a;
				b7 = b6;
				g7 = g6;
				r7 = r6;
			}
			else
			{
				r7 = 1f;
				g7 = 1f;
				b7 = 1f;
				a4 = 1f;
			}
			customMusicScoreIcon.color = new global::UnityEngine.Color
			{
				r = r7,
				g = g7,
				b = b7,
				a = a4
			};
			difficultyButton.interactable = !isSelected;
			OnSetupView(isSelected);
			ViewData viewData = _viewData;
			if (viewData != null)
			{
				difficultyButton.enabled = viewData.Difficulty != MusicDifficulty.none;
				_changeMusicScoreBalloonButton.enabled = true;
				_changeMusicScoreBalloonButton.interactable = isSelected && _viewData.HasCustomMusicScore;
				_changeMusicScoreBalloonButton.SetActive(isSelected && _viewData.HasCustomMusicScore);
				_hasCustomMusicScoreBalloonObject.SetActive(!isSelected && _viewData.HasCustomMusicScore);
				_customDifficultyBalloonCoverObject.SetActive(value: false);
			}
		}

		private void ShowsSelectedView(bool shows)
		{
			_selectedCanvasGroup.alpha = ((!shows) ? 0f : 1f);
		}

		protected abstract void OnSetupView(bool isEnabledSelectedDisplay);

		public void DisableChangeMusicScoreBalloonButton()
		{
			if (_changeMusicScoreBalloonButton.gameObject.activeSelf)
			{
				_changeMusicScoreBalloonButton.enabled = false;
			}
		}

		public virtual void Disable()
		{
			_selectedCanvasGroup.alpha = 0f;
			difficultyLevel.color = ColorUtility.FONT_COLOR_DISABLE;
			difficultyText.color = ColorUtility.FONT_COLOR_DISABLE;
			_customMusicScoreDifficultyText.color = ColorUtility.FONT_COLOR_DISABLE;
			_customMusicScoreIcon.color = ColorUtility.FONT_COLOR_DISABLE;
			DisableChangeMusicScoreBalloonButton();
			_changeMusicScoreBalloonButton.SetActive(isActive: false);
			difficultyButton.enabled = false;
			ViewData viewData = _viewData;
			if (viewData != null)
			{
				_hasCustomMusicScoreBalloonObject.SetActive(viewData.HasCustomMusicScore);
				ViewData viewData2 = _viewData;
				_customDifficultyBalloonCoverObject.SetActive(viewData2.HasCustomMusicScore);
			}
		}
	}
}
