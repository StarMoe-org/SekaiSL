using DG.Tweening;
using UnityEngine;

namespace Sekai.UI
{
	public class AreaItemEffectSwitchGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup allMemberCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup multiUnitCanvasGroup;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh allMemberValueText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh multiUnitValueText;

		private const float SWITCH_INTERVAL = 2f;

		private bool isShowingAllMember = true;

		private bool isSwitching;

		private global::DG.Tweening.Sequence switchSequence;

		private global::DG.Tweening.Tweener fadeOutTweener;

		private global::DG.Tweening.Tweener fadeInTweener;

		public void Setup(double allMemberRate, double multiUnitRate)
		{
			allMemberValueText.SetWordingText("FORMAT_ADD_PARAM", allMemberRate);
			CustomTextMesh customTextMesh = multiUnitValueText;
			object[] array = new object[1];
			object obj = multiUnitRate;
			if (obj != null)
			{
				array[0] = obj;
				customTextMesh.SetWordingText("FORMAT_ADD_PARAM", array);
				StartAutoSwitch();
			}
			else
			{
				array[0] = obj;
				customTextMesh.SetWordingText("FORMAT_ADD_PARAM", array);
				StartAutoSwitch();
			}
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		private void OnDisable()
		{
			StopAutoSwitch();
		}

		private void StartAutoSwitch()
		{
			StopAutoSwitch();
			multiUnitCanvasGroup.alpha = 0f;
			allMemberCanvasGroup.alpha = 1f;
			isShowingAllMember = true;
			isSwitching = false;
			switchSequence = global::DG.Tweening.DOTween.Sequence().AppendInterval(2f).AppendCallback(SwitchDisplay)
				.SetLoops(-1);
		}

		private void StopAutoSwitch()
		{
			switchSequence?.Kill();
			switchSequence = null;
			fadeOutTweener?.Kill();
			fadeOutTweener = null;
			fadeInTweener?.Kill();
			fadeInTweener = null;
		}

		private void OnDestroy()
		{
			StopAutoSwitch();
		}

		private void SwitchDisplay()
		{
			if (!isSwitching)
			{
				bool flag = isShowingAllMember;
				isSwitching = true;
				isShowingAllMember = (byte)(sbyte)((flag ? 1u : 0u) ^ 1u) != 0;
				global::UnityEngine.CanvasGroup fadeOutGroup = (flag ? allMemberCanvasGroup : multiUnitCanvasGroup);
				global::UnityEngine.CanvasGroup fadeInGroup = (isShowingAllMember ? allMemberCanvasGroup : multiUnitCanvasGroup);
				fadeOutTweener?.Kill();
				fadeOutTweener = global::DG.Tweening.DOTween.To(() => fadeOutGroup.alpha, (float a) =>
				{
					fadeOutGroup.alpha = a;
				}, 0f, 0.2f);
				fadeOutTweener.OnComplete(() =>
				{
					OnFinishFadeOut(fadeOutGroup, fadeInGroup);
				});
			}
		}

		private void OnFinishFadeOut(global::UnityEngine.CanvasGroup fadeOutGroup, global::UnityEngine.CanvasGroup fadeInGroup)
		{
			fadeOutGroup.alpha = 0f;
			fadeInGroup.alpha = 0f;
			fadeInTweener?.Kill();
			fadeInTweener = global::DG.Tweening.DOTween.To(() => fadeInGroup.alpha, (float a) =>
			{
				fadeInGroup.alpha = a;
			}, 1f, 0.2f);
			fadeInTweener.OnComplete(() =>
			{
				isSwitching = false;
			});
		}
	}
}
