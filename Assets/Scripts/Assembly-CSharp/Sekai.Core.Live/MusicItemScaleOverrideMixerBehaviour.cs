using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class MusicItemScaleOverrideMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private const float INVALIDATED_BEFORE_VALUE = -1f;

		private global::Sekai.Core.MusicItemModel targetMusicItemModel;

		private global::UnityEngine.Timeline.TimelineClip[] clips;

		private float beforeScale = -1f;

		public void Initialize(global::Sekai.Core.MusicItemModel musicItemModel, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetMusicItemModel = musicItemModel;
			this.clips = clips;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (!(targetMusicItemModel == null))
			{
				int currentClipIndex = global::Sekai.Timeline.Common.PlayableUtil.GetCurrentClipIndex(clips, playable.GetTime());
				if ((uint)currentClipIndex >> 31 << 31 == 0)
				{
					UnityEngine.Object asset = clips[currentClipIndex].asset;
					ProcessInsideClip((asset is null) ? null : (asset as MusicItemScaleOverrideClip));
				}
				else
				{
					ProcessOutsideClip();
				}
			}
		}

		private void ProcessInsideClip(MusicItemScaleOverrideClip clip)
		{
			if (!(clip == null))
			{
				float scale = clip.Scale;
				float num = beforeScale;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!(global::System.Math.Abs(num - scale) < ((!(((!(global::System.Math.Abs(scale) > global::System.Math.Abs(num))) ? global::System.Math.Abs(num) : global::System.Math.Abs(scale)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(scale) > global::System.Math.Abs(num))) ? global::System.Math.Abs(num) : global::System.Math.Abs(scale)) * 1E-06f))))
				{
					targetMusicItemModel.ApplyScaleOverride(scale);
					beforeScale = scale;
				}
			}
		}

		private void ProcessOutsideClip()
		{
			float num = beforeScale;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num2 = global::System.Math.Abs(-1f - num);
			float num3 = global::System.Math.Abs(num);
			float num4 = 1f;
			float num5 = num3;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			float num13;
			if (((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) * 1E-06f > epsilon * 8f)
			{
				float num8 = global::System.Math.Abs(num);
				float num9 = 1f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) * 1E-06f;
			}
			else
			{
				num13 = epsilon * 8f;
			}
			if (!(num2 < num13))
			{
				targetMusicItemModel.RestoreScaleOverride();
				beforeScale = -1f;
			}
		}
	}
}
