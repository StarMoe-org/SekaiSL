using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.Live
{
	[global::UnityEngine.ExecuteInEditMode]
	public class OverlayMask : global::UnityEngine.EventSystems.UIBehaviour
	{
		private const string maskedShaderName = "Sekai/OverlayMask";

		public global::UnityEngine.Texture2D alphaTexture;

		public global::UnityEngine.GameObject[] managedMaskingTarget;

		private global::UnityEngine.RectTransform m_RectTransform;

		private global::UnityEngine.Material m_MaskedMaterial;

		private global::UnityEngine.RectTransform rectTransform
		{
			get
			{
				global::UnityEngine.RectTransform rectTransform = m_RectTransform;
				if (rectTransform is null)
				{
					rectTransform = (m_RectTransform = GetComponent<global::UnityEngine.RectTransform>());
				}
				return rectTransform;
			}
		}

		private global::UnityEngine.Vector4 softMaskRect
		{
			get
			{
				global::UnityEngine.Rect rect = rectTransform.rect;
				global::UnityEngine.Vector2 pivot = rectTransform.pivot;
				return new global::UnityEngine.Vector4
				{
					x = rect.width,
					y = rect.height,
					z = pivot.x,
					w = pivot.y
				};
			}
		}

		private global::UnityEngine.Material maskedMaterial
		{
			get
			{
				if (m_MaskedMaterial == null)
				{
					m_MaskedMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/OverlayMask"));
					UpdateAlphaTexture();
				}
				return m_MaskedMaterial;
			}
		}

		protected OverlayMask()
		{
		}

		private void UpdateAlphaTexture()
		{
			maskedMaterial.SetTexture(global::Sekai.ShaderPropertyID.SOFT_MASK_TEX_ID, alphaTexture);
		}

		private void UpdateTransformInfo()
		{
			maskedMaterial.SetVector(global::Sekai.ShaderPropertyID.SOFT_MASK_RECT_ID, softMaskRect);
			maskedMaterial.SetMatrix(global::Sekai.ShaderPropertyID.SOFT_MASK_TRANS_ID, transform.worldToLocalMatrix);
		}

		public bool MaskEnabled()
		{
			if (IsActive())
			{
				return alphaTexture != null;
			}
			return false;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (MaskEnabled())
			{
				MaskAllChildren();
				MaskAllManaged();
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			ResetAllChildren();
			ResetAllManaged();
		}

		public void MaskOneGameObject(global::UnityEngine.GameObject obj)
		{
			if (obj == null)
			{
				return;
			}
			global::UnityEngine.UI.MaskableGraphic[] componentsInChildren = obj.GetComponentsInChildren<global::UnityEngine.UI.MaskableGraphic>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].material = maskedMaterial;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ResetOneGameObject(global::UnityEngine.GameObject obj)
		{
			if (obj == null)
			{
				return;
			}
			global::UnityEngine.UI.MaskableGraphic[] componentsInChildren = obj.GetComponentsInChildren<global::UnityEngine.UI.MaskableGraphic>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].material = null;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void MaskAllChildren()
		{
			foreach (global::UnityEngine.Transform item in transform)
			{
				MaskOneGameObject(item.gameObject);
			}
		}

		public void ResetAllChildren()
		{
			foreach (global::UnityEngine.Transform item in transform)
			{
				ResetOneGameObject(item.gameObject);
			}
		}

		public void MaskAllManaged()
		{
			global::UnityEngine.GameObject[] array = managedMaskingTarget;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				MaskOneGameObject(array[(nint)num]);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		public void ResetAllManaged()
		{
			global::UnityEngine.GameObject[] array = managedMaskingTarget;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				ResetOneGameObject(array[(nint)num]);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private void Update()
		{
			if (transform.hasChanged)
			{
				UpdateTransformInfo();
				transform.hasChanged = false;
			}
		}
	}
}
