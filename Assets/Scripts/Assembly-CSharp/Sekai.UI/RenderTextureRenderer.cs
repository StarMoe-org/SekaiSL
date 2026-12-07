using System;


using UnityEngine;

namespace Sekai.UI
{
	public class RenderTextureRenderer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera camera;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScreenCanvasScaler screenCanvasScaler;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Canvas canvas;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private global::UnityEngine.Texture texture;

		private global::UnityEngine.Vector2 size;

		private global::UnityEngine.RectTransform target;

		public bool IsRendering
		{
			get
			{
				if (gameObject.activeSelf)
				{
					if (!IsNeedRender)
					{
						return false;
					}
					return !IsRendered;
				}
				return false;
			}
		}

		public bool IsNeedRender { get; private set; }

		public bool IsRendered { get; private set; }

		public global::UnityEngine.Texture GenerateTexture<T>(T target)
		{
			global::UnityEngine.Rect rect = ((target as global::UnityEngine.MonoBehaviour).transform as global::UnityEngine.RectTransform).rect;
			size = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			};
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			if (!((rect.width - x) * (rect.width - x) + (rect.height - y) * (rect.height - y) < 9.9999994E-11f))
			{
				global::UnityEngine.Texture texture = this.texture;
				if (texture is not null)
				{
					global::UnityEngine.Vector2 texelSize = texture.texelSize;
					global::UnityEngine.Vector2? vector = null;
					vector = texelSize;
					if (vector.HasValue)
					{
						global::UnityEngine.Vector2 vector2 = size;
						if ((vector.GetValueOrDefault().x - vector2.x) * (vector.GetValueOrDefault().x - vector2.x) + (vector.GetValueOrDefault().y - vector2.y) * (vector.GetValueOrDefault().y - vector2.y) < 9.9999994E-11f)
						{
							goto IL_03f5;
						}
					}
				}
				global::UnityEngine.Texture texture2 = this.texture;
				if (texture2 is not null && texture2 is global::UnityEngine.RenderTexture)
				{
					(texture2 as global::UnityEngine.RenderTexture).Release();
				}
				float x2 = size.x;
				float y2 = size.y;
				int width;
				if (x2 == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float num = x2;
					width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				int height;
				if (y2 == float.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					float num2 = y2;
					height = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				this.texture = new global::UnityEngine.RenderTexture(width, height, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
				global::UnityEngine.Texture texture3 = this.texture;
				if (texture3 is not null && texture3 is global::UnityEngine.RenderTexture)
				{
					bool flag = (texture3 as global::UnityEngine.RenderTexture).Create();
				}
			}
			IL_03f5:
			screenCanvasScaler.referenceResolution = size;
			global::UnityEngine.Camera camera = this.camera;
			global::UnityEngine.Texture texture4 = this.texture;
			camera.targetTexture = ((texture4 is null) ? null : (texture4 as global::UnityEngine.RenderTexture));
			canvasGroup.alpha = 1f;
			global::UnityEngine.Texture result = this.texture;
			IsNeedRender = true;
			return result;
		}

		public T GeneratePage<T>(T target)
		{
			if (target != null)
			{
				if (!(target as global::UnityEngine.MonoBehaviour != null))
				{
					throw new global::System.NullReferenceException();
				}
				if (!(target is global::UnityEngine.MonoBehaviour))
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.MonoBehaviour monoBehaviour = target as global::UnityEngine.MonoBehaviour;
				bool flag = target is global::UnityEngine.MonoBehaviour;
				global::UnityEngine.MonoBehaviour monoBehaviour2;
				if (!flag)
				{
					monoBehaviour2 = null;
				}
				else
				{
					global::UnityEngine.MonoBehaviour monoBehaviour3 = target as global::UnityEngine.MonoBehaviour;
					monoBehaviour2 = ((!flag) ? null : monoBehaviour);
				}
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(monoBehaviour2.gameObject, this.transform);
				global::UnityEngine.Transform transform = gameObject.transform;
				if (transform is not null)
				{
					this.target = transform as global::UnityEngine.RectTransform;
					global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
				}
				else
				{
					this.target = null;
				}
				
				global::UnityEngine.RectTransform rectTransform2 = this.target;
				float x = global::UnityEngine.Vector2.one.x;
				float y = global::UnityEngine.Vector2.one.y;
				rectTransform2.anchoredPosition = global::UnityEngine.Vector2.zero;
				this.target.anchorMax = new global::UnityEngine.Vector2
				{
					x = x * 0.5f,
					y = y * 0.5f
				};
				this.target.anchorMin = new global::UnityEngine.Vector2
				{
					x = x * 0.5f,
					y = y * 0.5f
				};
				this.target.pivot = new global::UnityEngine.Vector2
				{
					x = x * 0.5f,
					y = y * 0.5f
				};
				IsNeedRender = true;
				return gameObject.GetComponent<T>();
			}
			bool flag2 = (UnityEngine.Object)null != (UnityEngine.Object)null;
			throw new global::System.NullReferenceException();
		}

		public void DestroyChildrenObject(global::System.Action<int> onStopRefreshCoroutine)
		{
			IsNeedRender = true;
			IsRendered = false;
			
		}

		public void UpdateNeedRender()
		{
			if (gameObject.activeSelf && !IsNeedRender)
			{
				gameObject.SetActive(value: false);
			}
		}

		public void SetCanvasEnable(bool flag)
		{
			if (!IsNeedRender)
			{
				if (IsRendered)
				{
					return;
				}
				if (flag)
				{
					IsRendered = true;
				}
				else
				{
					IsNeedRender = false;
				}
			}
			if (gameObject.activeSelf != flag)
			{
				gameObject.SetActive(flag);
			}
		}

		public void SetNeedRender(bool flag)
		{
			IsNeedRender = flag;
		}

		private void OnDestroy()
		{
			Release();
		}

		private void Release()
		{
			if (!(this.texture != null))
			{
				return;
			}
			global::UnityEngine.Texture texture = this.texture;
			if (texture is not null)
			{
				if (!(texture is global::UnityEngine.RenderTexture))
				{
					this.texture = null;
					return;
				}
				(texture as global::UnityEngine.RenderTexture).Release();
			}
			this.texture = null;
		}

		public void Refresh(global::System.Action<int> onStopRefreshCoroutine)
		{
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
			DestroyChildrenObject(onStopRefreshCoroutine);
			IsNeedRender = true;
		}
	}
}
