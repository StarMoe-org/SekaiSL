using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Flash Graphic")]
	[global::UnityEngine.ExecuteInEditMode]
	public class FlashGraphic : global::UnityEngine.EventSystems.UIBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
	{
		public float DecayTime;

		public global::UnityEngine.Color DefaultColor;

		public global::UnityEngine.Color FlashColor;

		public global::UnityEngine.UI.Graphic Target;

		private bool _isHoldingUntilNextPress;

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			Target.CrossFadeColor(FlashColor, 0f, ignoreTimeScale: true, useAlpha: true);
			_isHoldingUntilNextPress = false;
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!_isHoldingUntilNextPress)
			{
				Target.CrossFadeColor(DefaultColor, DecayTime, ignoreTimeScale: true, useAlpha: true);
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (!_isHoldingUntilNextPress)
			{
				Target.CrossFadeColor(DefaultColor, 0f, ignoreTimeScale: true, useAlpha: true);
			}
		}

		public void Flash()
		{
			Target.CrossFadeColor(FlashColor, 0f, ignoreTimeScale: true, useAlpha: true);
			Target.CrossFadeColor(DefaultColor, DecayTime, ignoreTimeScale: true, useAlpha: true);
			_isHoldingUntilNextPress = false;
		}

		public void FlashAndHoldUntilNextPress()
		{
			Target.CrossFadeColor(FlashColor, 0f, ignoreTimeScale: true, useAlpha: true);
			_isHoldingUntilNextPress = true;
		}

		public FlashGraphic()
		{
			FlashColor.a = 1f;
			DecayTime = 0.15f;
			DefaultColor.r = 1f;
			DefaultColor.g = 1f;
			DefaultColor.b = 1f;
			DefaultColor.a = 0f;
			FlashColor.r = 1f;
			FlashColor.g = 1f;
			FlashColor.b = 1f;
		}
	}
}
