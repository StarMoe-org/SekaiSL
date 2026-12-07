using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class NoteShowRateSettingPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage hideAreaView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform showLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 minShowLineSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 maxShowLineSize;

		private global::UnityEngine.Material material;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3 startPosition;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3 judgmentPosition;

		public float ShowRate { get; private set; }

		public void Setup(float noteShowRate)
		{
			float num = noteShowRate;
			if (num.Equals(1f))
			{
				gameObject.SetActive(value: false);
				ShowRate = 1f;
				return;
			}
			float x = startPosition.x;
			float y = startPosition.y;
			float x2 = judgmentPosition.x;
			float y2 = judgmentPosition.y;
			global::UnityEngine.Vector2 vector = LiveUtility.CalcNoteShowRatePosition(num, new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			}, new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			});
			global::UnityEngine.Rect pixelRect = hideAreaView.canvas.pixelRect;
			float scaleFactor = hideAreaView.canvas.scaleFactor;
			global::UnityEngine.RectTransform rectTransform = showLine;
			ShowRate = (vector.y + pixelRect.height / scaleFactor * 0.5f) / (pixelRect.height / scaleFactor);
			global::UnityEngine.Vector2 vector2 = minShowLineSize;
			global::UnityEngine.Vector2 vector3 = maxShowLineSize;
			global::UnityEngine.Vector2 sizeDelta = default;
			float x3 = vector3.x;
			float num2 = vector2.x - vector3.x;
			float num8;
			if (!(num < 0f))
			{
				float num3 = num;
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0f;
			}
			sizeDelta.x = x3 + num2 * num8;
			float y3 = vector3.y;
			float num9 = vector2.y - vector3.y;
			float num15;
			if (!(num < 0f))
			{
				float num10 = num;
				float num11 = 1f;
				float num12 = num10;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
			}
			else
			{
				num15 = 0f;
			}
			sizeDelta.y = y3 + num9 * num15;
			rectTransform.sizeDelta = sizeDelta;
			global::UnityEngine.Transform transform = showLine.transform;
			global::UnityEngine.Vector2 sizeDelta2 = showLine.sizeDelta;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = vector.x,
				y = vector.y + sizeDelta2.y * 0.5f
			};
			if (material == null)
			{
				material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/Live/Note/HideArea"));
			}
			hideAreaView.material = material;
			hideAreaView.material.SetFloat("_NoteShowRate", ShowRate);
			gameObject.SetActive(value: true);
		}

		private void OnDestroy()
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
				material = null;
				hideAreaView.material = null;
			}
		}
	}
}
