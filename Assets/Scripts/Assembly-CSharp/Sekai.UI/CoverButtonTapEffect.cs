using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class CoverButtonTapEffect : GraphicButtonTapEffect
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic _baseGraphic;

		protected override void Awake()
		{
			SetDefaultColor(global::Sekai.ColorUtility.WHITE_ALPHA_0);
			SetEffectColor(global::Sekai.PaletteUtility.GetColor(_effectColorPalette));
		}

		public override void OnButtonViewEnabled()
		{
			_defaultColor = global::Sekai.ColorUtility.WHITE_ALPHA_0;
		}

		public override void OnPressed()
		{
			SetEffectGraphic();
			FadeIn(FadeInTime);
		}

		private void SetEffectGraphic()
		{
			if (_effectGraphic == null)
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Cover");
				_effectGraphic = _baseGraphic.CopyTo(gameObject);
				global::UnityEngine.Transform transform = gameObject.transform;
				global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				rectTransform.SetParent(_baseGraphic.gameObject.transform);
				rectTransform.SetAsFirstSibling();
				rectTransform.Stretch();
				rectTransform.localScale = global::UnityEngine.Vector3.one;
			}
			else if (_baseGraphic != null)
			{
				global::UnityEngine.UI.Graphic graphic = _effectGraphic.CopyFrom(_baseGraphic);
			}
			_effectGraphic.material = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("UI/Materials/FillColor");
			_effectGraphic.color = _defaultColor;
		}
	}
}
