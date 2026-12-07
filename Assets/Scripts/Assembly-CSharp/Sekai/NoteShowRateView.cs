using System;
using UnityEngine;

namespace Sekai
{
	public class NoteShowRateView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer hideAreaView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer showLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 minShowLineSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 maxShowLineSize;

		private global::UnityEngine.Material material;

		public void Setup(LiveSettingData liveSetting)
		{
			global::UnityEngine.GameObject gameObject;
			bool active;
			if ((1f - liveSetting._noteShowRate).Equals(1f))
			{
				gameObject = base.gameObject;
				active = false;
			}
			else
			{
				global::UnityEngine.Vector2 position = LiveUtility.CalcNoteShowRatePosition(1f - liveSetting._noteShowRate);
				float value = LiveUtility.CalcNoteShowRate(position);
				global::UnityEngine.SpriteRenderer spriteRenderer = showLine;
				float noteShowRate = liveSetting._noteShowRate;
				global::UnityEngine.Vector2 vector = minShowLineSize;
				global::UnityEngine.Vector2 vector2 = maxShowLineSize;
				global::UnityEngine.Vector2 size = default;
				float x = vector2.x;
				float num = vector.x - vector2.x;
				float num7;
				if (!(1f - noteShowRate < 0f))
				{
					float num2 = 1f - noteShowRate;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				size.x = x + num * num7;
				float y = vector2.y;
				float num8 = vector.y - vector2.y;
				float num14;
				if (!(1f - noteShowRate < 0f))
				{
					float num9 = 1f - noteShowRate;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				size.y = y + num8 * num14;
				spriteRenderer.size = size;
				global::UnityEngine.Transform transform = showLine.transform;
				global::UnityEngine.Vector2 size2 = showLine.size;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					y = position.y + size2.y * 0.5f
				};
				if (material == null)
				{
					material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/Live/Note/HideArea"));
				}
				hideAreaView.material = material;
				hideAreaView.material.SetFloat("_NoteShowRate", value);
				gameObject = base.gameObject;
				active = true;
			}
			gameObject.SetActive(active);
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
