using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsWorldBloomTypeBonusTargetSwitchGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomImage _bgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon[] _characterIcons;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _differentAttributeBonusText;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _characterIconsCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _differentAttributeBonusCanvasGroup;

		private global::System.Action _onClickInfoButton;

		private bool _isShowingCharacterIcons = true;

		private static readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.UnitType> UnitTypeOrder = new global::System.Collections.Generic.List<global::Sekai.UnitType>
		{
			global::Sekai.UnitType.light_sound,
			global::Sekai.UnitType.idol,
			global::Sekai.UnitType.street,
			global::Sekai.UnitType.theme_park,
			global::Sekai.UnitType.school_refusal,
			global::Sekai.UnitType.piapro
		};

		private bool _isSwitching;

		private global::DG.Tweening.Sequence _switchSequence;

		private global::DG.Tweening.Tweener _fadeOutTweener;

		private global::DG.Tweening.Tweener _fadeInTweener;

		public void Setup(global::System.Collections.Generic.IReadOnlyList<int> bonusCharacterIds)
		{
			_bgImage.SpriteName = "bg_eventbonusTarget";
			_differentAttributeBonusText.SetWordingText("WORD_DIFFERENT_ATTRIBUTE_BONUS_DESCRIPTION");
			_infoButton.RemoveAllAndAddListener(() =>
			{
				_onClickInfoButton?.Invoke();
			});
			if (SetupCharacterIcons(bonusCharacterIds))
			{
				StartAutoSwitch();
			}
		}

		private bool SetupCharacterIcons(global::System.Collections.Generic.IReadOnlyList<int> bonusCharacterIds)
		{
			_characterIcons.ForEach((global::Sekai.UIPartsCharacterIcon x) =>
			{
				x.gameObject.SetActive(value: false);
			});
			global::Sekai.UIPartsCharacterIcon[] characterIcons = _characterIcons;
			if (characterIcons == null)
			{
				throw new global::System.NullReferenceException();
			}
			int count = bonusCharacterIds.Count;
			int num = characterIcons.Length;
			if (count > num)
			{
				global::CP.LogUtility.LogError($"キャラクターアイコンの数({_characterIcons.Length})が、ボーナス対象キャラクターの数({bonusCharacterIds.Count})より少ないです。");
				return count <= num;
			}
			foreach (var item in bonusCharacterIds.Select((int id) =>
			{
				global::Sekai.UnitType unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(id).UnitType;
				(int, global::Sekai.UnitType) tuple = default;
				return (id: id, unitType: unitType);
			}).OrderBy(((int id, global::Sekai.UnitType unitType) x) =>
			{
				int num2 = UnitTypeOrder.IndexOf(x.unitType);
				return ((uint)num2 >= 2147483647u) ? int.MaxValue : num2;
			}).ToList()
				.Select(((int id, global::Sekai.UnitType unitType) x, int i) =>
				{
					(int, global::Sekai.UnitType, int) tupleLocal2 = default;
					return (id: x.id, unitType: x.unitType, index: i);
				}))
			{
				global::Sekai.UIPartsCharacterIcon uIPartsCharacterIcon = _characterIcons[item.index];
				uIPartsCharacterIcon.Setup(color: global::Sekai.UnitUtility.GetUnitColor(item.unitType), characterId: item.id, size: global::Sekai.UIPartsCharacterIcon.Size.Manual);
				uIPartsCharacterIcon.gameObject.SetActive(value: true);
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
			_differentAttributeBonusCanvasGroup.alpha = 0f;
			_characterIconsCanvasGroup.alpha = 1f;
			_isShowingCharacterIcons = true;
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

		private void OnDestroy()
		{
			StopAutoSwitch();
		}

		private void SwitchDisplay()
		{
			if (!_isSwitching)
			{
				bool isShowingCharacterIcons = _isShowingCharacterIcons;
				_isSwitching = true;
				_isShowingCharacterIcons = (byte)(sbyte)((isShowingCharacterIcons ? 1u : 0u) ^ 1u) != 0;
				global::UnityEngine.CanvasGroup fadeOutGroup = (isShowingCharacterIcons ? _characterIconsCanvasGroup : _differentAttributeBonusCanvasGroup);
				global::UnityEngine.CanvasGroup fadeInGroup = (_isShowingCharacterIcons ? _characterIconsCanvasGroup : _differentAttributeBonusCanvasGroup);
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
