using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class WorldMapSwitchButton : global::UnityEngine.MonoBehaviour
	{
		private const float ICON_FADE_TIME = 0.125f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform toSekaiButtonTrans;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform toRealButtonTrans;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask mask;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage maskTexture;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup iconCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject tapEffect;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		public float maskVal;

		[global::UnityEngine.SerializeField]
		private UIPartsBalloon alivableCollaborationView;

		private global::UnityEngine.Material material;

		

		public float MaskValue
		{
			get
			{
				return maskVal;
			}
			set
			{
				global::UnityEngine.UI.Mask mask = this.mask;
				maskVal = value;
				mask.GetModifiedMaterial(material).SetFloat(ShaderPropertyID.WEIGHT_ID, maskVal);
			}
		}

		private void Awake()
		{
			InstantiateMaterial();
		}

		

		

		private global::System.Collections.IEnumerator TransitionPlayList()
		{
			WorldMapSwitchButton CS_0024_003C_003E8__locals6 = this;
			global::UnityEngine.RectTransform component = CS_0024_003C_003E8__locals6.iconCanvasGroup.GetComponent<global::UnityEngine.RectTransform>();
			component.localScale = global::UnityEngine.Vector3.one;
			component.DOScale(1.5f, 0.125f);
			CS_0024_003C_003E8__locals6.iconCanvasGroup.alpha = 1f;
			global::DG.Tweening.DOTween.To(() => CS_0024_003C_003E8__locals6.iconCanvasGroup.alpha, (float x) =>
			{
				CS_0024_003C_003E8__locals6.iconCanvasGroup.alpha = x;
			}, 0f, 0.125f);
			global::DG.Tweening.DOTween.To(() => CS_0024_003C_003E8__locals6.maskVal, (float x) =>
			{
				CS_0024_003C_003E8__locals6.MaskValue = x;
			}, 1f, 0.25f).SetDelay(0.125f);
			yield return null;
		}

		private global::System.Collections.IEnumerator TransitionReal()
		{
			WorldMapSwitchButton CS_0024_003C_003E8__locals6 = this;
			global::UnityEngine.RectTransform component = CS_0024_003C_003E8__locals6.iconCanvasGroup.GetComponent<global::UnityEngine.RectTransform>();
			component.localScale = new global::UnityEngine.Vector3
			{
				x = 1.5f,
				y = 1.5f,
				z = 1.5f
			};
			CS_0024_003C_003E8__locals6.iconCanvasGroup.alpha = 0f;
			global::DG.Tweening.DOTween.To(() => CS_0024_003C_003E8__locals6.maskVal, (float x) =>
			{
				CS_0024_003C_003E8__locals6.MaskValue = x;
			}, 0f, 0.25f);
			component.DOScale(1f, 0.2f).SetDelay(0.125f);
			global::DG.Tweening.DOTween.To(() => CS_0024_003C_003E8__locals6.iconCanvasGroup.alpha, (float x) =>
			{
				CS_0024_003C_003E8__locals6.iconCanvasGroup.alpha = x;
			}, 1f, 0.2f).SetDelay(0.125f);
			yield return null;
		}

		private void OnValidate()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				InstantiateMaterial();
				mask.GetModifiedMaterial(material).SetFloat(ShaderPropertyID.WEIGHT_ID, maskVal);
			}
		}

		private void InstantiateMaterial()
		{
			if (material == null)
			{
				material = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.Material>("WorldMap/Image/WorldMapStripMask"));
				maskTexture.material = material;
			}
		}

		private void OnDestroy()
		{
			Unload();
		}

		public void Unload()
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
				material = null;
			}
		}

		
	}
}
