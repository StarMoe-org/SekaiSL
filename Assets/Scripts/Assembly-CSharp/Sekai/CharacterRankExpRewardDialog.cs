using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CharacterRankExpRewardDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private CharacterRankExpLayout expLayout;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh addExpText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator titleAnimator;

		private int startTotalExp;

		private int endTotalExp;

		private bool finished;

		private int characterId;

		public static async global::Cysharp.Threading.Tasks.UniTask ShowCharacterRankExpRewardDialog(int characterId, UserCharacter beforeCharacter, UserCharacter currentCharacter)
		{
			if (beforeCharacter.characterRank == LevelUtility.GetLvMax("character"))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHARA_EXP_GET");
				return;
			}
			CharacterRankExpRewardDialog dialog = ScreenManager.Instance.Show1ButtonDialog<CharacterRankExpRewardDialog>(DialogType.CharacterRankExpRewardDialog, null);
			dialog.Setup(characterId, beforeCharacter.totalExp, currentCharacter.totalExp);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialog == null);
		}

		public void Setup(int characterId, int startTotalExp, int endTotalExp)
		{
			expLayout.Setup(startTotalExp, characterId);
			this.startTotalExp = startTotalExp;
			this.endTotalExp = endTotalExp;
			finished = false;
			this.characterId = characterId;
			addExpText.text = WordingManager.GetFormat("WORD_ADD_FORMAT", endTotalExp - startTotalExp);
			OnOpen += PlayExpAnimation;
		}

		public void PlayExpAnimation()
		{
			titleAnimator.gameObject.SetActive(value: true);
			expLayout.Play(startTotalExp, endTotalExp, OnFinishedAnimation);
		}

		protected override void Update()
		{
			base.Update();
		}

		private void OnFinishedAnimation()
		{
			if (!finished)
			{
				finished = true;
				OnClickOK();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickScreen()
		{
			if (expLayout.IsPlay())
			{
				expLayout.Stop();
				expLayout.Setup(endTotalExp, characterId);
			}
			else if (!finished)
			{
				finished = true;
				OnClickOK();
			}
		}

		private void Finish()
		{
			if (!finished)
			{
				finished = true;
				OnClickOK();
			}
		}

		protected override void OnClickOK()
		{
			if (finished)
			{
				global::CP.SystemUtility.SafeCallback(onClickOK);
				Close();
			}
		}

		protected override void OpenAnimation()
		{
			global::DG.Tweening.Tweener tweener = windowObject.transform.DOScale(1f, 0.02f);
			global::DG.Tweening.Tweener tweener2 = GetComponent<global::UnityEngine.CanvasGroup>().DOFade(1f, 0.125f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(OnFinishOpenAnimation);
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.COLOR_BASE_DBL_ALPHA_30, 0f, 0.024999999f);
			}
		}

		protected override void CloseAnimation()
		{
			global::DG.Tweening.Tweener tweener = GetComponent<global::UnityEngine.CanvasGroup>().DOFade(0f, 0.125f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(Destroy);
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.BLACK_ALPHA_0, 0f, 0.024999999f);
			}
		}
	}
}
