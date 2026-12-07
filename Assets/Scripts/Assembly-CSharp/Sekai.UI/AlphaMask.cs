using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	public class AlphaMask : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image maskImage;

		[global::UnityEngine.SerializeField]
		private bool unmask;

		private global::UnityEngine.Canvas canvas;

		private global::UnityEngine.UI.Graphic[] targetGraphics;

		private global::UnityEngine.Material maskMaterial;

		private global::UnityEngine.RectTransform cachedRectTransform;

		private global::UnityEngine.Material MaskMaterial
		{
			get
			{
				if (maskMaterial == null)
				{
					maskMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Custom/UI/AlphaMask"));
				}
				return maskMaterial;
			}
		}

		private global::UnityEngine.UI.Image MaskImage
		{
			get
			{
				if (maskImage == null)
				{
					maskImage = GetComponent<global::UnityEngine.UI.Image>();
				}
				return maskImage;
			}
		}

		private global::UnityEngine.RectTransform RectTransform
		{
			get
			{
				if (cachedRectTransform == null)
				{
					global::UnityEngine.Transform transform = base.transform;
					if (transform is not null)
					{
						cachedRectTransform = transform as global::UnityEngine.RectTransform;
						global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
					}
					else
					{
						cachedRectTransform = null;
					}
				}
				return cachedRectTransform;
			}
		}

		private global::UnityEngine.Canvas RootCanvas
		{
			get
			{
				if (canvas == null)
				{
					global::UnityEngine.Canvas componentInParent = GetComponentInParent<global::UnityEngine.Canvas>();
					if (!(componentInParent != null))
					{
						return canvas;
					}
					if (componentInParent.rootCanvas != null)
					{
						canvas = componentInParent.rootCanvas;
					}
					else
					{
						canvas = componentInParent;
					}
				}
				return canvas;
			}
		}

		private void SetMaterial(global::UnityEngine.UI.Graphic[] graphics)
		{
			if (graphics == null || graphics.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				graphics[(nint)num].material = MaskMaterial;
				if (num2 + 1 >= graphics.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private bool IsValid()
		{
			if (!(RootCanvas == null))
			{
				if (RootCanvas.renderMode == global::UnityEngine.RenderMode.ScreenSpaceOverlay)
				{
					return false;
				}
				return !(MaskImage.sprite == null);
			}
			return false;
		}

		private void UpdateMaskParameter()
		{
			global::UnityEngine.Camera camera = ((RootCanvas != null) ? RootCanvas.worldCamera : null);
			if (!(camera == null))
			{
				global::UnityEngine.Matrix4x4 value = CalculateMatrix(camera);
				MaskMaterial.SetTexture("_MaskTex", MaskImage.sprite.texture);
				MaskMaterial.SetMatrix("_MaskMatrix", value);
				MaskMaterial.SetFloat("_UseUnmask", unmask ? 1f : 0f);
			}
		}

		private global::UnityEngine.Matrix4x4 CalculateMatrix(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Rect rect = CalcurateViewportRect(camera);
			global::UnityEngine.Matrix4x4 proj = global::UnityEngine.Matrix4x4.Ortho(zNear: camera.nearClipPlane, zFar: camera.farClipPlane, left: rect.x + rect.width * 0.5f - rect.width * 0.5f, right: rect.width * 0.5f + (rect.x + rect.width * 0.5f), bottom: rect.y + rect.height * 0.5f - rect.height * 0.5f, top: rect.height * 0.5f + (rect.y + rect.height * 0.5f));
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			float x2 = global::UnityEngine.Vector3.one.x;
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			return global::UnityEngine.Matrix4x4.TRS(new global::UnityEngine.Vector3
			{
				x = x * 0.5f,
				y = y * 0.5f,
				z = z * 0.5f
			}, identity, new global::UnityEngine.Vector3
			{
				x = x2 * 0.5f,
				y = y2 * 0.5f,
				z = z2 * 0.5f
			}) * global::UnityEngine.GL.GetGPUProjectionMatrix(proj, renderIntoTexture: false) * camera.worldToCameraMatrix;
		}

		private global::UnityEngine.Rect CalcurateViewportRect(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			RectTransform.GetWorldCorners(array);
			global::UnityEngine.Vector2 vector = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(camera, array[1]);
			global::UnityEngine.Vector2 vector2 = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(camera, array[3]);
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			int width2 = global::UnityEngine.Screen.width;
			int width3 = global::UnityEngine.Screen.width;
			int height2 = global::UnityEngine.Screen.height;
			int height3 = global::UnityEngine.Screen.height;
			float orthographicSize = camera.orthographicSize;
			int width4 = global::UnityEngine.Screen.width;
			int height4 = global::UnityEngine.Screen.height;
			return new global::UnityEngine.Rect((vector.x - (float)width * 0.5f) / ((float)width2 * 0.5f) * (orthographicSize * ((float)width4 / (float)height4)), (vector2.y - (float)height * 0.5f) / ((float)height2 * 0.5f) * orthographicSize, (vector2.x - vector.x) / ((float)width3 * 0.5f) * (orthographicSize * ((float)width4 / (float)height4)), (vector.y - vector2.y) / ((float)height3 * 0.5f) * orthographicSize);
		}

		private void GetMinMaxCorners(global::UnityEngine.Camera camera, global::UnityEngine.RectTransform root, ref global::UnityEngine.Vector3[] corners, ref global::UnityEngine.Vector2 leftTop, ref global::UnityEngine.Vector2 rightBottom)
		{
			if (root.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform child = root.GetChild(num);
					GetMinMaxCorners(camera, (child is null) ? null : (child as global::UnityEngine.RectTransform), ref corners, ref leftTop, ref rightBottom);
					if (num + 1 >= root.childCount)
					{
						break;
					}
					num++;
				}
			}
			root.GetWorldCorners(corners);
			global::UnityEngine.Vector2 vector = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(camera, corners[1]);
			global::UnityEngine.Vector2 vector2 = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(camera, corners[3]);
			float x = leftTop.x;
			float y = leftTop.y;
			leftTop = new global::UnityEngine.Vector2
			{
				x = ((!(x < vector.x)) ? vector.x : x),
				y = ((!(y > vector.y)) ? vector.y : y)
			};
			float x2 = rightBottom.x;
			float y2 = rightBottom.y;
			rightBottom = new global::UnityEngine.Vector2
			{
				x = ((!(x2 > vector2.x)) ? vector2.x : x2),
				y = ((!(y2 < vector2.y)) ? vector2.y : y2)
			};
		}

		private void OnEnable()
		{
			targetGraphics = null;
		}

		private void OnDisable()
		{
			global::UnityEngine.UI.Graphic[] array = targetGraphics;
			if (array != null)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if (num >= array.Length)
					{
						targetGraphics = null;
						return;
					}
					array[(nint)num2].material = null;
					array = targetGraphics;
					if (array == null)
					{
						break;
					}
					num++;
					num2++;
				}
				targetGraphics = null;
			}
			else
			{
				targetGraphics = null;
			}
		}

		private void Update()
		{
			if (!IsValid())
			{
				return;
			}
			global::UnityEngine.UI.Graphic[] array = targetGraphics;
			if (array == null || array.Length == 0)
			{
				targetGraphics = GetComponentsInChildren<global::UnityEngine.UI.Graphic>(includeInactive: true);
				targetGraphics = targetGraphics.Where((global::UnityEngine.UI.Graphic o) => o.transform != transform).ToArray();
				SetMaterial(targetGraphics);
			}
			UpdateMaskParameter();
		}
	}
}
