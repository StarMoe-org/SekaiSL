using System;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class TransformMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Transform targetTransform;

		private global::UnityEngine.Playables.PlayableDirector targetDirector;

		private global::UnityEngine.Timeline.TimelineClip[] targetClips;

		private TransformClip[] targetTransformClips;

		public void Setup(global::UnityEngine.Transform transform, global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetTransform = transform;
			targetDirector = director;
			targetClips = clips;
			targetTransformClips = null;
			if (targetClips.IsNullOrEmpty())
			{
				return;
			}
			int num = targetClips.Length;
			targetTransformClips = new TransformClip[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = targetClips[(nint)num2];
				TransformClip[] array = targetTransformClips;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				UnityEngine.Object asset = timelineClip.asset;
				TransformClip transformClip;
				if (asset is not null)
				{
					if (asset is TransformClip)
					{
						object obj = asset as TransformClip;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if (asset is TransformClip)
					{
						transformClip = asset as TransformClip;
						goto IL_0225;
					}
				}
				transformClip = null;
				IL_0225:
				array[(nint)num2] = transformClip;
				if (num == num3 + 1)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (targetTransform == null)
			{
				return;
			}
			TransformClip[] array = targetTransformClips;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			float num2 = global::UnityEngine.Vector3.zero.x;
			float num3 = global::UnityEngine.Vector3.zero.y;
			float num4 = global::UnityEngine.Vector3.zero.z;
			long num5 = 0L;
			int num6 = 0;
			float num7 = num2;
			float num8 = num3;
			float num9 = num4;
			float num10 = num2;
			float num11 = num3;
			float num12 = num4;
			while (true)
			{
				TransformClip transformClip = targetTransformClips[(nint)num5];
				if (!(transformClip == null))
				{
					float inputWeight = playable.GetInputWeight(num6);
					TransformBehaviour.Data data = transformClip.Behaviour.data;
					float x = data.position.x;
					float y = data.position.y;
					float z = data.position.z;
					float x2 = data.rotation.x;
					float y2 = data.rotation.y;
					float z2 = data.rotation.z;
					float x3 = data.scale.x;
					float y3 = data.scale.y;
					float z3 = data.scale.z;
					num2 += inputWeight * x;
					num3 += inputWeight * y;
					num4 += inputWeight * z;
					num7 += inputWeight * x2;
					num8 += inputWeight * y2;
					num9 += inputWeight * z2;
					num10 += inputWeight * x3;
					num11 += inputWeight * y3;
					num12 += inputWeight * z3;
				}
				if ((uint)num == num5 + 1L)
				{
					break;
				}
				num5++;
				num6++;
			}
			targetTransform.localPosition = new global::UnityEngine.Vector3
			{
				x = num2,
				y = num3,
				z = num4
			};
			targetTransform.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = num7,
				y = num8,
				z = num9
			};
			targetTransform.localScale = new global::UnityEngine.Vector3
			{
				x = num10,
				y = num11,
				z = num12
			};
		}
	}
}
