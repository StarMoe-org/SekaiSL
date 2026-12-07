using System;
using System.Collections.Generic;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class JudgmentDescriptionView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite fast;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite late;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite flickMiss;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer spriteRenderer;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResultDescription, global::UnityEngine.Sprite> sprites;

		private float time;

		private bool isFastLateFlick;

		private void Start()
		{
			sprites = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResultDescription, global::UnityEngine.Sprite>();
			sprites.Add(global::Sekai.Live.NoteResultDescription.Fast, fast);
			sprites.Add(global::Sekai.Live.NoteResultDescription.Late, late);
			sprites.Add(global::Sekai.Live.NoteResultDescription.FlickMiss, flickMiss);
			isFastLateFlick = LiveSettingData.LoadFromStorage().IsFastLateFlick;
		}

		public void Excute((global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) judgeInfo)
		{
			if ((uint)(judgeInfo.result + -3) > 3u || !isFastLateFlick)
			{
				return;
			}
			if (sprites.ContainsKey(judgeInfo.description))
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResultDescription, global::UnityEngine.Sprite> dictionary = sprites;
				this.spriteRenderer.sprite = dictionary[judgeInfo.description];
				global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
				time = 0f;
				spriteRenderer.transform.localScale = global::UnityEngine.Vector3.zero;
			}
			global::UnityEngine.SpriteRenderer spriteRenderer2;
			global::UnityEngine.Sprite sprite;
			if (judgeInfo.description != global::Sekai.Live.NoteResultDescription.FlickMiss)
			{
				if (judgeInfo.description != global::Sekai.Live.NoteResultDescription.Late)
				{
					if (judgeInfo.description == global::Sekai.Live.NoteResultDescription.Fast)
					{
						spriteRenderer2 = this.spriteRenderer;
						sprite = fast;
					}
					else
					{
						spriteRenderer2 = this.spriteRenderer;
						sprite = null;
					}
				}
				else
				{
					spriteRenderer2 = this.spriteRenderer;
					sprite = late;
				}
			}
			else
			{
				spriteRenderer2 = this.spriteRenderer;
				sprite = flickMiss;
			}
			spriteRenderer2.sprite = sprite;
			this.spriteRenderer.transform.localScale = global::UnityEngine.Vector3.zero;
		}

		private void Update()
		{
			float num = time;
			if (num > 0.3f)
			{
				spriteRenderer.transform.localScale = global::UnityEngine.Vector3.zero;
				return;
			}
			global::UnityEngine.Transform transform = spriteRenderer.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			global::UnityEngine.Vector3 localScale = default;
			float num7;
			if (!(num * 20f < 0f))
			{
				float num2 = num * 20f;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = 1f - ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				num7 = 1f;
			}
			float num13;
			if (!(num * 20f < 0f))
			{
				float num8 = num * 20f;
				float num9 = 1f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num13 = 1f - ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
			}
			else
			{
				num13 = 1f;
			}
			float num19;
			if (!(num * 20f < 0f))
			{
				float num14 = num * 20f;
				float num15 = 1f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num19 = 1f - ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
			}
			else
			{
				num19 = 1f;
			}
			localScale.x = (1f - num7 * (num13 * num19)) * x;
			float num25;
			if (!(num * 20f < 0f))
			{
				float num20 = num * 20f;
				float num21 = 1f;
				float num22 = num20;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num25 = 1f - ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
			}
			else
			{
				num25 = 1f;
			}
			float num31;
			if (!(num * 20f < 0f))
			{
				float num26 = num * 20f;
				float num27 = 1f;
				float num28 = num26;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				num31 = 1f - ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 < num27)) ? num27 : num28))))));
			}
			else
			{
				num31 = 1f;
			}
			float num37;
			if (!(num * 20f < 0f))
			{
				float num32 = num * 20f;
				float num33 = 1f;
				float num34 = num32;
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				num37 = 1f - ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 < num33)) ? num33 : num34))))));
			}
			else
			{
				num37 = 1f;
			}
			localScale.y = (1f - num25 * (num31 * num37)) * y;
			float num43;
			if (!(num * 20f < 0f))
			{
				float num38 = num * 20f;
				float num39 = 1f;
				float num40 = num38;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				num43 = 1f - ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
			}
			else
			{
				num43 = 1f;
			}
			float num49;
			if (!(num * 20f < 0f))
			{
				float num44 = num * 20f;
				float num45 = 1f;
				float num46 = num44;
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
				uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				num49 = 1f - ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 < num45)) ? num45 : num46))))));
			}
			else
			{
				num49 = 1f;
			}
			float num55;
			if (!(num * 20f < 0f))
			{
				float num50 = num * 20f;
				float num51 = 1f;
				float num52 = num50;
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				num55 = 1f - ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 < num51)) ? num51 : num52))))));
			}
			else
			{
				num55 = 1f;
			}
			localScale.z = (1f - num43 * (num49 * num55)) * z;
			transform.localScale = localScale;
			time += global::UnityEngine.Time.deltaTime;
		}
	}
}
