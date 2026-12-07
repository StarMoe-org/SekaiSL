using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class TextureFromUIFactory : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera camera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform root;

		public global::UnityEngine.Vector2 RenderTextureSize
		{
			get
			{
				int width = camera.targetTexture.width;
				int height = camera.targetTexture.height;
				return new global::UnityEngine.Vector2
				{
					x = width,
					y = height
				};
			}
		}

		public global::UnityEngine.RectTransform Root => root;

		public void Setup(global::UnityEngine.Vector2Int size, float userNameContentViewScale)
		{
			camera.targetTexture = global::UnityEngine.RenderTexture.GetTemporary(size.x, size.y, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
		}

		public void Release()
		{
			global::UnityEngine.RenderTexture targetTexture = camera.targetTexture;
			camera.targetTexture = null;
			global::UnityEngine.RenderTexture.ReleaseTemporary(targetTexture);
		}

		public void CreateAsync(ICreateTextureTarget target, global::System.Action<global::UnityEngine.Texture2D> onFinished)
		{
			ChangeLayer(target.Transform, camera.gameObject.layer);
			target.OnPreCreateTexture();
			StartCoroutine(OnCreateCoroutine(onFinished));
		}

		private global::System.Collections.IEnumerator OnCreateCoroutine(global::System.Action<global::UnityEngine.Texture2D> onFinished)
		{
			global::UnityEngine.Texture2D image = new global::UnityEngine.Texture2D(camera.targetTexture.width, camera.targetTexture.height, global::UnityEngine.TextureFormat.RGB24, mipChain: false);
			yield return new global::UnityEngine.WaitForEndOfFrame();
			global::UnityEngine.RenderTexture.active = camera.targetTexture;
			global::UnityEngine.Texture2D texture2D = image;
			texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, texture2D.width, image.height), 0, 0);
			image.Apply();
			global::UnityEngine.RenderTexture.active = null;
			global::CP.SystemUtility.SafeCallback(onFinished, image);
		}

		private void ChangeLayer(global::UnityEngine.Transform root, int layerId)
		{
			if (root.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					ChangeLayer(root.GetChild(num), layerId);
					if (num + 1 >= root.childCount)
					{
						break;
					}
					num++;
				}
				root.gameObject.layer = layerId;
			}
			else
			{
				root.gameObject.layer = layerId;
			}
		}
	}
}
