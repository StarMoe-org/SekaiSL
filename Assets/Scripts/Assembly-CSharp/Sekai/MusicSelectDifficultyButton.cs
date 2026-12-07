using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSelectDifficultyButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float spaceThreshold = 300f;

		[global::UnityEngine.SerializeField]
		private float movement = -150f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton difficultyEasyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton difficultyNormalButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton difficultyHardButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton difficultyExpertButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton difficultyMasterButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultySelectEasyDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultySelectNormalDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultySelectHardDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultySelectExpertDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultySelectMasterDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultyDeselectEasyDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultyDeselectNormalDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultyDeselectHardDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultyDeselectExpertDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultyDeselectMasterDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject difficultyMasterLockObject;

		

		private MusicViewDataBase selectMusicCellData;

		

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickDifficultyEasy()
		{
			UpdateDifficulty(MusicDifficulty.easy);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickDifficultyNormal()
		{
			UpdateDifficulty(MusicDifficulty.normal);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickDifficultyHard()
		{
			UpdateDifficulty(MusicDifficulty.hard);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickDifficultyExpert()
		{
			UpdateDifficulty(MusicDifficulty.expert);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickDifficultyMaster()
		{
			UpdateDifficulty(MusicDifficulty.master);
		}

		public void UpdateDifficulty(MusicDifficulty difficulty)
		{
			
		}

		public void ChangePreliminaryTournamentDifficulty(bool isEnable)
		{
			difficultyEasyButton.enabled = !isEnable;
			difficultyNormalButton.enabled = !isEnable;
			difficultyHardButton.enabled = !isEnable;
			difficultyExpertButton.enabled = !isEnable;
		}

		public void UpdateDifficultyButton(MusicDifficulty difficultyType, MusicViewDataBase selectMusicCellData)
		{
			this.selectMusicCellData = selectMusicCellData;
			if ((uint)(difficultyType + -1) <= 4u)
			{
				global::Sekai.UI.CustomButton customButton = (difficultyType + -1) switch
				{
					MusicDifficulty.expert => difficultyMasterButton, 
					MusicDifficulty.hard => difficultyExpertButton, 
					MusicDifficulty.normal => difficultyHardButton, 
					MusicDifficulty.easy => difficultyNormalButton, 
					_ => difficultyEasyButton, 
				};
				difficultySelectEasyDisplay.SetActive(customButton == difficultyEasyButton);
				global::Sekai.UI.CustomButton customButton2 = difficultyEasyButton;
				difficultyDeselectEasyDisplay.SetActive(customButton != customButton2);
				global::Sekai.UI.CustomButton customButton3 = difficultyNormalButton;
				difficultySelectNormalDisplay.SetActive(customButton == customButton3);
				global::Sekai.UI.CustomButton customButton4 = difficultyNormalButton;
				difficultyDeselectNormalDisplay.SetActive(customButton != customButton4);
				global::Sekai.UI.CustomButton customButton5 = difficultyHardButton;
				difficultySelectHardDisplay.SetActive(customButton == customButton5);
				global::Sekai.UI.CustomButton customButton6 = difficultyHardButton;
				difficultyDeselectHardDisplay.SetActive(customButton != customButton6);
				global::Sekai.UI.CustomButton customButton7 = difficultyExpertButton;
				difficultySelectExpertDisplay.SetActive(customButton == customButton7);
				global::Sekai.UI.CustomButton customButton8 = difficultyExpertButton;
				difficultyDeselectExpertDisplay.SetActive(customButton != customButton8);
				global::Sekai.UI.CustomButton customButton9 = difficultyMasterButton;
				difficultySelectMasterDisplay.SetActive(customButton == customButton9);
				global::Sekai.UI.CustomButton customButton10 = difficultyMasterButton;
				difficultyDeselectMasterDisplay.SetActive(customButton != customButton10);
				global::UnityEngine.GameObject gameObject = difficultyEasyButton.gameObject;
				global::UnityEngine.GameObject gameObject2;
				bool active;
				if (selectMusicCellData != null)
				{
					gameObject.SetActive(selectMusicCellData.ExistsDifficulty(MusicDifficulty.easy));
					difficultyNormalButton.gameObject.SetActive(selectMusicCellData.ExistsDifficulty(MusicDifficulty.normal));
					difficultyHardButton.gameObject.SetActive(selectMusicCellData.ExistsDifficulty(MusicDifficulty.hard));
					difficultyExpertButton.gameObject.SetActive(selectMusicCellData.ExistsDifficulty(MusicDifficulty.expert));
					difficultyMasterButton.gameObject.SetActive(selectMusicCellData.ExistsDifficulty(MusicDifficulty.master));
					bool flag = selectMusicCellData.IsReleased(MusicDifficulty.master);
					global::Sekai.UI.CustomButton customButton11 = difficultyMasterButton;
					if (flag)
					{
						customButton11.HideCover();
					}
					else
					{
						customButton11.ShowCover();
					}
					gameObject2 = difficultyMasterLockObject.gameObject;
					active = !flag;
				}
				else
				{
					gameObject.SetActive(value: true);
					difficultyNormalButton.gameObject.SetActive(value: true);
					difficultyHardButton.gameObject.SetActive(value: true);
					difficultyExpertButton.gameObject.SetActive(value: true);
					difficultyMasterButton.gameObject.SetActive(value: true);
					difficultyMasterButton.HideCover();
					gameObject2 = difficultyMasterLockObject.gameObject;
					active = false;
				}
				gameObject2.SetActive(active);
			}
			else
			{
				object[] array = new object[1];
				object obj = difficultyType;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("不明な難易度. difficultyType{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("不明な難易度. difficultyType{0}", array);
				}
			}
		}

		private void AdjustDifficultyButtonPosition()
		{
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Transform parent = (transform as global::UnityEngine.RectTransform).parent;
			global::UnityEngine.Rect rect = ((global::UnityEngine.RectTransform)transform).rect;
			global::UnityEngine.Rect rect2 = (parent as global::UnityEngine.RectTransform).rect;
			global::UnityEngine.Vector2 anchoredPosition = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
			float num = spaceThreshold;
			if (anchoredPosition.y + (rect2.height - rect.height) * 0.5f > num)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
				float num2 = movement;
				((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition2.x + 0f,
					y = anchoredPosition2.y + num2
				};
			}
		}
	}
}
