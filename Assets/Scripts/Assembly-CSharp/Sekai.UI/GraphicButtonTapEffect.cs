using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using uPalette.Generated;

namespace Sekai.UI
{
	public class GraphicButtonTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic _effectGraphic;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		protected global::UnityEngine.UI.Graphic _effectGraphicIcon;

		[global::UnityEngine.HeaderAttribute("デフォルトカラー選択(uPalette)")]
		[global::UnityEngine.SerializeField]
		protected global::uPalette.Generated.ColorEntry _defaultColorPalette;

		[global::UnityEngine.HeaderAttribute("エフェクトカラー選択(uPalette)")]
		[global::UnityEngine.SerializeField]
		protected global::uPalette.Generated.ColorEntry _effectColorPalette;

		[global::UnityEngine.HeaderAttribute("エフェクト透明度を個別指定するか")]
		[global::UnityEngine.SerializeField]
		protected bool _useCustomAlpha;

		[global::UnityEngine.HeaderAttribute("個別指定のデフォルト透明度")]
		[global::UnityEngine.SerializeField]
		protected float _customDefaultAlpha;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("個別指定のエフェクト透明度")]
		protected float _customEffectAlpha = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Awake時にuPaletteカラーで初期化（エンジニア設定）")]
		[global::UnityEngine.TooltipAttribute("画面構築処理によってはfalseにする必要があります")]
		private bool _refreshColorWhenAwake = true;

		protected global::UnityEngine.Color _defaultColor;

		protected global::UnityEngine.Color _effectColor;

		private global::DG.Tweening.Tweener _effectTweener;

		private global::DG.Tweening.Tweener _effectIconTweener;

		protected virtual void Awake()
		{
			if (_refreshColorWhenAwake)
			{
				RefreshColor();
			}
		}

		public void RefreshColor()
		{
			SetDefaultColor(global::Sekai.PaletteUtility.GetColor(_defaultColorPalette));
			SetEffectColor(global::Sekai.PaletteUtility.GetColor(_effectColorPalette));
		}

		public void SetEffectGraphic(global::UnityEngine.UI.Graphic effectGraphic)
		{
			_effectGraphic = effectGraphic;
		}

		public override void KillFadeTween()
		{
			_effectTweener?.Kill();
			_effectIconTweener?.Kill();
		}

		public override void ResetInteraction()
		{
			RefreshColor();
		}

		public void SetDefaultColor(global::UnityEngine.Color defaultColor)
		{
			KillFadeTween();
			bool useCustomAlpha = _useCustomAlpha;
			_defaultColor = defaultColor;
			if (useCustomAlpha)
			{
				float customDefaultAlpha = _customDefaultAlpha;
				_defaultColor = new global::UnityEngine.Color
				{
					r = defaultColor.r,
					g = defaultColor.g,
					b = defaultColor.b,
					a = customDefaultAlpha
				};
			}
			if (_effectGraphic != null)
			{
				_effectGraphic.color = _defaultColor;
			}
			if (_effectGraphicIcon != null)
			{
				_effectGraphicIcon.color = _defaultColor;
			}
		}

		public void SetEffectColor(global::UnityEngine.Color effectColor)
		{
			KillFadeTween();
			bool useCustomAlpha = _useCustomAlpha;
			_effectColor = effectColor;
			if (useCustomAlpha)
			{
				float customEffectAlpha = _customEffectAlpha;
				_effectColor = new global::UnityEngine.Color
				{
					r = effectColor.r,
					g = effectColor.g,
					b = effectColor.b,
					a = customEffectAlpha
				};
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

		internal void FadeIn(float duration)
		{
			KillFadeTween();
			_effectTweener = _effectGraphic.DOColor(_effectColor, duration);
			if (_effectGraphicIcon != null)
			{
				_effectIconTweener = _effectGraphicIcon.DOColor(_effectColor, duration);
			}
		}

		private void FadeOut(float duration, global::System.Action onComplete = null)
		{
			KillFadeTween();
			_effectTweener = _effectGraphic.DOColor(_defaultColor, duration).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			if (_effectGraphicIcon != null)
			{
				_effectIconTweener = _effectGraphicIcon.DOColor(_defaultColor, duration);
			}
		}
	}
}
