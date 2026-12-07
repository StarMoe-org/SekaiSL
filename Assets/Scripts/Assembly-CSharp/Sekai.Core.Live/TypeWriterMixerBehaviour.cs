using System;
using System.Linq;
using Sekai.Timeline.Common;
using TMPro;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class TypeWriterMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private TypeWriterClip[] typeWriterClips;

		private global::TMPro.TextMeshPro text;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(global::TMPro.TextMeshPro bindingText)
		{
			typeWriterClips = Clips.Select((global::UnityEngine.Timeline.TimelineClip x) => x.asset).OfType<TypeWriterClip>().ToArray();
			text = bindingText;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = Director.time;
			int currentClipIndex = global::Sekai.Timeline.Common.PlayableUtil.GetCurrentClipIndex(Clips, time);
			global::TMPro.TextMeshPro textMeshPro;
			string sourceText;
			if (currentClipIndex != -1)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = Clips[currentClipIndex];
				if (timelineClip == null)
				{
					throw new global::System.NullReferenceException();
				}
				TypeWriterClip typeWriterClip = typeWriterClips[currentClipIndex];
				string text = typeWriterClip.Text;
				double start = timelineClip.start;
				float duration = typeWriterClip.Duration;
				int length = text.Length;
				if (!(this.text != null))
				{
					return;
				}
				string text2 = typeWriterClip.Text;
				textMeshPro = this.text;
				float num6;
				if (!((float)(time - start) / duration < 0f))
				{
					float num = (float)(time - start) / duration;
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
					if (!((float)(time - start) / duration < 0f))
					{
						float num7 = (float)(time - start) / duration;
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
				sourceText = text2.Substring(0, length2);
			}
			else
			{
				if (!(this.text != null))
				{
					return;
				}
				textMeshPro = this.text;
				sourceText = string.Empty;
			}
			textMeshPro.SetText(sourceText, syncTextInputBox: false);
		}
	}
}
