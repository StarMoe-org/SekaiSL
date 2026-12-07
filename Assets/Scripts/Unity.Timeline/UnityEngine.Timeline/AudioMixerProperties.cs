using System;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	internal class AudioMixerProperties : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float volume = 1f;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float stereoPan;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float spatialBlend;

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!playable.IsValid())
			{
				return;
			}
			global::UnityEngine.Playables.Playable playable2 = playable;
			if (!playable2.IsPlayableOfType<global::UnityEngine.Audio.AudioMixerPlayable>())
			{
				return;
			}
			int inputCount = playable2.GetInputCount();
			if (inputCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (playable2.GetInputWeight(num) > 0f)
				{
					global::UnityEngine.Playables.Playable input = playable2.GetInput(num);
					if (input.IsValid() && input.IsPlayableOfType<global::UnityEngine.Audio.AudioClipPlayable>())
					{
						global::UnityEngine.Audio.AudioClipPlayable audioClipPlayable = (global::UnityEngine.Audio.AudioClipPlayable)input;
						AudioClipProperties audioClipProperties = input.GetHandle().GetObject<AudioClipProperties>();
						float num2 = volume;
						float num3 = audioClipProperties.volume;
						float num9;
						if (!(num2 * num3 < 0f))
						{
							float num4 = num2 * num3;
							float num5 = 1f;
							float num6 = num4;
							uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
							num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
						}
						else
						{
							num9 = 0f;
						}
						audioClipPlayable.SetVolume(num9);
						float num10 = stereoPan;
						float num15;
						if (!(num10 < -1f))
						{
							float num11 = 1f;
							float num12 = num10;
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
						}
						else
						{
							num15 = -1f;
						}
						audioClipPlayable.SetStereoPan(num15);
						float num16 = spatialBlend;
						float num21;
						if (!(num16 < 0f))
						{
							float num17 = 1f;
							float num18 = num16;
							uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
							uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
							num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
						}
						else
						{
							num21 = 0f;
						}
						audioClipPlayable.SetSpatialBlend(num21);
					}
				}
				if (inputCount == num + 1)
				{
					break;
				}
				num++;
			}
		}
	}
}
