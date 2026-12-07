using System;
using Sekai.Timeline.Common;
using TMPro;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class TextUpdateMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::TMPro.TextMeshPro text;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(global::TMPro.TextMeshPro bindingText, global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			Clips = clips;
			Director = director;
			text = bindingText;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = Director.time;
			int currentClipIndex = global::Sekai.Timeline.Common.PlayableUtil.GetCurrentClipIndex(Clips, time);
			if (currentClipIndex != -1)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = Clips[currentClipIndex];
				TextUpdateClip textUpdateClip = (TextUpdateClip)timelineClip.asset;
				TextUpdateTrack parentTrack = textUpdateClip.ParentTrack;
				double start = timelineClip.start;
				switch (parentTrack.paramType)
				{
				case TextUpdateParamType.TypeWriter:
					ProcessTypeWriter(textUpdateClip, time - start);
					break;
				case TextUpdateParamType.TextOverwrite:
					ProcessTextOverwrite(textUpdateClip, time - start);
					break;
				}
			}
			else if (text != null)
			{
				text.SetText(string.Empty, syncTextInputBox: false);
			}
		}

		private void ProcessTypeWriter(TextUpdateClip textUpdateClip, double clipTime)
		{
			string text = textUpdateClip.Text;
			int duration = textUpdateClip.Duration;
			int length = text.Length;
			if (!(this.text != null))
			{
				return;
			}
			string text2 = textUpdateClip.Text;
			global::TMPro.TextMeshPro textMeshPro = this.text;
			float num6;
			if (!((float)clipTime / (float)duration < 0f))
			{
				float num = (float)clipTime / (float)duration;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			int length2;
			if (num6 * (float)length == float.PositiveInfinity)
			{
				length2 = int.MinValue;
			}
			else
			{
				float num12;
				if (!((float)clipTime / (float)duration < 0f))
				{
					float num7 = (float)clipTime / (float)duration;
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				float num13 = num12 * (float)length;
				length2 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			textMeshPro.SetText(text2.Substring(0, length2), syncTextInputBox: false);
		}

		private void ProcessTextOverwrite(TextUpdateClip textUpdateClip, double clipTime)
		{
			if (this.text == null)
			{
				return;
			}
			switch (textUpdateClip.TextOverwriteModeIndex)
			{
			case 0:
			{
				int duration2 = textUpdateClip.Duration;
				int num4;
				if (clipTime == double.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					num4 = ((clipTime == clipTime) ? ((!(clipTime < 2147483648.0)) ? int.MaxValue : ((clipTime > -2147483648.0) ? ((int)clipTime) : int.MinValue)) : 0);
				}
				if (num4 > duration2)
				{
					break;
				}
				int countStartNum = textUpdateClip.CountStartNum;
				int num5 = textUpdateClip.CountLimitNum;
				int num6 = countStartNum;
				int num7;
				if (clipTime == double.PositiveInfinity)
				{
					num7 = int.MinValue;
				}
				else
				{
					num7 = ((clipTime == clipTime) ? ((!(clipTime < 2147483648.0)) ? int.MaxValue : ((clipTime > -2147483648.0) ? ((int)clipTime) : int.MinValue)) : 0);
				}
				if (num6 + num7 < num5)
				{
					int num8 = countStartNum;
					int num9;
					if (clipTime == double.PositiveInfinity)
					{
						num9 = int.MinValue;
					}
					else
					{
						num9 = ((clipTime == clipTime) ? ((!(clipTime < 2147483648.0)) ? int.MaxValue : ((clipTime > -2147483648.0) ? ((int)clipTime) : int.MinValue)) : 0);
					}
					num5 = num8 + num9;
				}
				else if (textUpdateClip.IsLoop)
				{
					int num10 = countStartNum;
					int num11;
					if (clipTime == double.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						num11 = ((clipTime == clipTime) ? ((!(clipTime < 2147483648.0)) ? int.MaxValue : ((clipTime > -2147483648.0) ? ((int)clipTime) : int.MinValue)) : 0);
					}
					int num12 = num10 + num11;
					int num13 = countStartNum;
					int num14;
					if (clipTime == double.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						num14 = ((clipTime == clipTime) ? ((!(clipTime < 2147483648.0)) ? int.MaxValue : ((clipTime > -2147483648.0) ? ((int)clipTime) : int.MinValue)) : 0);
					}
					int num15 = num13 + num14;
					int num16 = num5;
					int num17 = num15;
					num5 = num12 - num16 switch
					{
						0 => 0, 
						-1 => -num17, 
						_ => num17 / num16, 
					} * num5;
				}
				int digit = textUpdateClip.Digit;
				this.text.SetText(num5.ToString("D" + digit), syncTextInputBox: false);
				break;
			}
			case 1:
			{
				int duration = textUpdateClip.Duration;
				string text = textUpdateClip.Text;
				global::TMPro.TextMeshPro textMeshPro;
				int startIndex;
				if (duration != 0)
				{
					float num;
					if ((float)clipTime / (float)duration < 0f)
					{
						num = 0f;
					}
					else
					{
						if (!((float)clipTime / (float)duration < 1f))
						{
							break;
						}
						num = (float)clipTime / (float)duration;
					}
					int length = text.Length;
					textMeshPro = this.text;
					int num2;
					if ((float)global::System.Math.Floor(num * (float)length) == float.PositiveInfinity)
					{
						num2 = int.MinValue;
					}
					else
					{
						float num3 = (float)global::System.Math.Floor(num * (float)length);
						num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					startIndex = num2;
				}
				else
				{
					textMeshPro = this.text;
					startIndex = 0;
				}
				textMeshPro.SetText(text.Substring(startIndex, 1), syncTextInputBox: false);
				break;
			}
			}
		}
	}
}
