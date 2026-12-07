using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class CommonButtonTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic _buttonImage;

		[global::UnityEngine.SerializeField]
		private CustomImage _glowButtonImage;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _buttonTextMesh;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> _additionalTextList;

		[global::UnityEngine.SerializeField]
		private bool _autoSetEffectImage = true;

		private global::UnityEngine.Color _defaultButtonColor;

		private const string DEFAULT_TEXT_COLOR_CODE = "#444466";

		private global::UnityEngine.Color _effectButtonColor;

		private global::UnityEngine.Color _defaultTextColor;

		private global::UnityEngine.Color _effectTextColor;

		private global::DG.Tweening.Tweener _buttonImageTweener;

		private global::DG.Tweening.Tweener _glowButtonImageTweener;

		private global::DG.Tweening.Tweener _textTweener;

		private global::System.Collections.Generic.List<global::DG.Tweening.Tweener> _additionalTextTweener;

		public void Setup(string buttonTypeName, global::UnityEngine.Color effectButtonColor, global::UnityEngine.Color effectTextColor)
		{
			SetGlowImage(buttonTypeName);
			global::UnityEngine.Color wHITE_ALPHA_ = global::Sekai.ColorUtility.WHITE_ALPHA_0;
			_effectButtonColor = effectButtonColor;
			_defaultButtonColor = wHITE_ALPHA_;
			_defaultTextColor = global::Sekai.ColorUtility.Create("#444466");
			_effectTextColor = effectTextColor;
		}

		private void SetGlowImage(string buttonTypeName)
		{
			if (!(_glowButtonImage == null) && _autoSetEffectImage)
			{
				string spriteName = "eff_btn_round_h" + buttonTypeName + "_a70_wh";
				_glowButtonImage.SpriteName = spriteName;
			}
		}

		public override void OnPressed()
		{
			FadeIn(FadeInTime);
		}

		public override void OnReleased()
		{
			FadeOut(FadeOutTime);
		}

		private void FadeIn(float duration)
		{
			float duration2 = duration;
			global::DG.Tweening.Tweener buttonImageTweener = _buttonImageTweener;
			float duration3;
			if (buttonImageTweener == null)
			{
				duration3 = duration;
			}
			else
			{
				buttonImageTweener.Kill();
				duration3 = duration2;
			}
			_buttonImageTweener = _buttonImage.DOFade(0f, duration3);
			_glowButtonImageTweener?.Kill();
			_glowButtonImageTweener = _glowButtonImage.DOColor(_effectButtonColor, duration2).OnStart(() =>
			{
				_glowButtonImage.gameObject.SetActive(value: true);
			});
			_textTweener?.Kill();
			_textTweener = _buttonTextMesh.DOColor(_effectTextColor, duration2);
			_additionalTextTweener?.ForEach((global::DG.Tweening.Tweener tweener) =>
			{
				tweener?.Kill();
			});
			_additionalTextTweener = _additionalTextList.Select((CustomTextMesh text) => text.DOColor(_effectTextColor, duration2)).ToList();
		}

		private void FadeOut(float duration, global::System.Action onComplete = null)
		{
			float duration2 = duration;
			global::DG.Tweening.Tweener buttonImageTweener = _buttonImageTweener;
			float duration3;
			if (buttonImageTweener == null)
			{
				duration3 = duration;
			}
			else
			{
				buttonImageTweener.Kill();
				duration3 = duration2;
			}
			_buttonImageTweener = _buttonImage.DOFade(1f, duration3).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			_glowButtonImageTweener?.Kill();
			_glowButtonImageTweener = _glowButtonImage.DOColor(_defaultButtonColor, duration2).OnKill(() =>
			{
				if (_glowButtonImage != null)
				{
					_glowButtonImage.gameObject.SetActive(value: false);
				}
			}).OnComplete(() =>
			{
				if (_glowButtonImage != null)
				{
					_glowButtonImage.gameObject.SetActive(value: false);
				}
			});
			_textTweener?.Kill();
			_textTweener = _buttonTextMesh.DOColor(_defaultTextColor, duration2).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			_additionalTextTweener?.ForEach((global::DG.Tweening.Tweener tweener) =>
			{
				tweener?.Kill();
			});
			_additionalTextTweener = _additionalTextList.Select((CustomTextMesh text) => text.DOColor(_defaultTextColor, duration2).OnComplete(() =>
			{
				onComplete?.Invoke();
			})).ToList();
		}
	}
}
