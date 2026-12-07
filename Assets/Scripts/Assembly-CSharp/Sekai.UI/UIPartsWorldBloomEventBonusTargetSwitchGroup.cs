using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsWorldBloomEventBonusTargetSwitchGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsUnitIcon[] _unitIcons;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _attributeIconsCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _unitIconsCanvasGroup;

		private global::System.Action _onClickInfoButton;

		private bool _isShowingUnitIcons = true;

		private static readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.UnitType> UnitTypeOrder = new global::System.Collections.Generic.List<global::Sekai.UnitType>
		{
			global::Sekai.UnitType.piapro,
			global::Sekai.UnitType.light_sound,
			global::Sekai.UnitType.idol,
			global::Sekai.UnitType.street,
			global::Sekai.UnitType.theme_park,
			global::Sekai.UnitType.school_refusal
		};

		private bool _isSwitching;

		private global::DG.Tweening.Sequence _switchSequence;

		private global::DG.Tweening.Tweener _fadeOutTweener;

		private global::DG.Tweening.Tweener _fadeInTweener;

		public void Setup()
		{
			if (SetupUnitIcons())
			{
				_infoButton.RemoveAllAndAddListener(() =>
				{
					_onClickInfoButton?.Invoke();
				});
				StartAutoSwitch();
			}
		}

		private bool SetupUnitIcons()
		{
			UIPartsUnitIcon[] unitIcons = _unitIcons;
			if (unitIcons == null)
			{
				throw new global::System.NullReferenceException();
			}
			int count = UnitTypeOrder.Count;
			int num = unitIcons.Length;
			if (count > num)
			{
				global::CP.LogUtility.LogError($"Unitアイコンの数({_unitIcons.Length})が、ボーナス対象Unitの数({UnitTypeOrder.Count})より少ないです。");
			}
			else
			{
				int num2 = 0;
				long num3 = 0L;
				while (num2 < UnitTypeOrder.Count)
				{
					UIPartsUnitIcon uIPartsUnitIcon = _unitIcons[(nint)num3];
					uIPartsUnitIcon.Setup(UnitTypeOrder[num2]);
					uIPartsUnitIcon.gameObject.SetActive(value: true);
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			return count <= num;
		}

		public void SetOnClickInfoButton(global::System.Action action)
		{
			_onClickInfoButton = action;
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		private void StartAutoSwitch()
		{
			StopAutoSwitch();
			_attributeIconsCanvasGroup.alpha = 0f;
			_unitIconsCanvasGroup.alpha = 1f;
			_isShowingUnitIcons = true;
			_isSwitching = false;
			_switchSequence = global::DG.Tweening.DOTween.Sequence().AppendInterval(2f).AppendCallback(SwitchDisplay)
				.SetLoops(-1);
		}

		private void StopAutoSwitch()
		{
			_switchSequence?.Kill();
			_switchSequence = null;
			_fadeOutTweener?.Kill();
			_fadeOutTweener = null;
			_fadeInTweener?.Kill();
			_fadeInTweener = null;
		}

		private void OnDisable()
		{
			StopAutoSwitch();
		}

		private void OnDestroy()
		{
			StopAutoSwitch();
		}

		private void SwitchDisplay()
		{
			if (!_isSwitching)
			{
				bool isShowingUnitIcons = _isShowingUnitIcons;
				_isSwitching = true;
				_isShowingUnitIcons = (byte)(sbyte)((isShowingUnitIcons ? 1u : 0u) ^ 1u) != 0;
				global::UnityEngine.CanvasGroup fadeOutGroup = (isShowingUnitIcons ? _unitIconsCanvasGroup : _attributeIconsCanvasGroup);
				global::UnityEngine.CanvasGroup fadeInGroup = (_isShowingUnitIcons ? _unitIconsCanvasGroup : _attributeIconsCanvasGroup);
				_fadeOutTweener?.Kill();
				_fadeOutTweener = global::DG.Tweening.DOTween.To(() => fadeOutGroup.alpha, (float a) =>
				{
					fadeOutGroup.alpha = a;
				}, 0f, 0.2f);
				_fadeOutTweener.OnComplete(() =>
				{
					OnFinishFadeOut(fadeOutGroup, fadeInGroup);
				});
			}
		}

		private void OnFinishFadeOut(global::UnityEngine.CanvasGroup fadeOutGroup, global::UnityEngine.CanvasGroup fadeInGroup)
		{
			fadeOutGroup.alpha = 0f;
			fadeInGroup.alpha = 0f;
			_fadeInTweener?.Kill();
			_fadeInTweener = global::DG.Tweening.DOTween.To(() => fadeInGroup.alpha, (float a) =>
			{
				fadeInGroup.alpha = a;
			}, 1f, 0.2f);
			_fadeInTweener.OnComplete(() =>
			{
				_isSwitching = false;
			});
		}
	}
}
