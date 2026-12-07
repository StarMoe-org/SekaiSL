using System;
using CP;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class TextureWipeController : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Material mat;

		private global::UnityEngine.Vector2 contentSize;

		private float currentScale;

		private float targetScale;

		private global::DG.Tweening.Tweener scaleTweenr;

		private global::UnityEngine.Texture2D defaultTexture;

		private void Awake()
		{
			Initialize();
		}

		private void Initialize()
		{
			if (mat == null)
			{
				global::UnityEngine.Material original = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Area/Materials/AreaWipeCircle");
				global::UnityEngine.UI.Graphic component = GetComponent<global::UnityEngine.UI.Graphic>();
				component.material = UnityEngine.Object.Instantiate(original);
				mat = component.material;
				global::UnityEngine.Texture texture = mat.GetTexture("_MaskTex");
				if (texture is not null)
				{
					defaultTexture = texture as global::UnityEngine.Texture2D;
					global::UnityEngine.Texture2D texture2D = texture as global::UnityEngine.Texture2D;
				}
				else
				{
					defaultTexture = null;
				}
			}
			global::UnityEngine.RectTransform component2 = GetComponent<global::UnityEngine.RectTransform>();
			float x = ScreenManager.Instance.ContentSize.x;
			float x2 = ScreenManager.Instance.ContentSize.x;
			component2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x + 64f,
				y = x2 + 64f
			};
			global::UnityEngine.Vector2 vector = (contentSize = component2.sizeDelta);
			if (vector.x <= 0f)
			{
				contentSize.x = 1f;
			}
			if (vector.y <= 0f)
			{
				contentSize.y = 1f;
			}
			currentScale = 0f;
		}

		public void SetMaskTexture(global::UnityEngine.Texture maskTexture)
		{
			bool flag = maskTexture == null;
			mat.SetTexture(ShaderPropertyID.MASK_TEX_ID, (!flag) ? maskTexture : defaultTexture);
		}

		public void SetColor(global::UnityEngine.Color color)
		{
			mat.SetColor(ShaderPropertyID.COLOR_ID, color);
		}

		public void SetPosition(global::UnityEngine.Vector2 position)
		{
			float x = contentSize.x;
			float y = contentSize.y;
			mat.SetFloat(ShaderPropertyID.OFFSET_X_ID, position.x / x);
			mat.SetFloat(ShaderPropertyID.OFFSET_Y_ID, position.y / y);
		}

		public void FadeOut(float duration, global::UnityEngine.Vector2 position, global::System.Action onFinished)
		{
			if (mat == null)
			{
				Initialize();
			}
			global::UnityEngine.Material material = mat;
			currentScale = 0.35f;
			targetScale = 5.5f;
			material.SetFloat(ShaderPropertyID.SCALE_ID, currentScale);
			SetPosition(position);
			scaleTweenr = global::DG.Tweening.DOTween.To(() => currentScale, (float s) =>
			{
				TextureWipeController textureWipeController = this;
				textureWipeController.currentScale = s;
				textureWipeController.mat.SetFloat(ShaderPropertyID.SCALE_ID, currentScale);
			}, targetScale, duration);
			global::DG.Tweening.Tweener tweener = scaleTweenr.SetEase(global::DG.Tweening.Ease.InCirc);
			scaleTweenr.OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		public void FadeIn(float duration, global::UnityEngine.Vector2 position, global::System.Action onFinished)
		{
			if (mat == null)
			{
				Initialize();
			}
			global::UnityEngine.Material material = mat;
			currentScale = 5.5f;
			targetScale = 0.25f;
			material.SetFloat(ShaderPropertyID.SCALE_ID, currentScale);
			SetPosition(position);
			scaleTweenr = global::DG.Tweening.DOTween.To(() => currentScale, (float s) =>
			{
				TextureWipeController textureWipeController = this;
				textureWipeController.currentScale = s;
				textureWipeController.mat.SetFloat(ShaderPropertyID.SCALE_ID, currentScale);
			}, targetScale, duration);
			global::DG.Tweening.Tweener tweener = scaleTweenr.SetEase(global::DG.Tweening.Ease.OutCirc);
			scaleTweenr.OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		public void Set(float scale, global::UnityEngine.Vector2 position)
		{
			currentScale = scale;
			targetScale = scale;
			mat.SetFloat(ShaderPropertyID.SCALE_ID, currentScale);
			SetPosition(position);
		}

		public TextureWipeController()
		{
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			currentScale = 0.25f;
			contentSize = zero;
		}
	}
}
