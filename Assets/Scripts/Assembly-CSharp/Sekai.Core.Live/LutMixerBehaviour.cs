using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class LutMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private static readonly global::UnityEngine.Vector2 WHOLE_LUT_POINT = new global::UnityEngine.Vector2
		{
			x = 2f,
			y = 2f
		};

		private static readonly global::UnityEngine.Vector2 WHOLE_NON_LUT_POINT = new global::UnityEngine.Vector2
		{
			x = 3f,
			y = 3f
		};

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (!(playerData is ILutEffect lutEffect))
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			int num3 = 0;
			bool flag = true;
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				UnityEngine.Object asset = timelineClip.asset;
				LutClip lutClip = ((asset is null || !(asset is LutClip)) ? null : (asset as LutClip));
				if (!(lutClip == null))
				{
					float inputWeight = playable.GetInputWeight(num);
					if (lutClip is null)
					{
						throw new global::System.NullReferenceException();
					}
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						LutBehaviour template = lutClip.template;
						switch (num3)
						{
						case 0:
							lutEffect.SetFrontLutTex(template.texture3D);
							lutEffect.SetBackLutTex(null);
							lutEffect.SetFrontLutBlend(inputWeight);
							lutEffect.SetBackLutBlend(0f);
							if (template.isWholeLut)
							{
								lutEffect.SetFrontLutPoint(WHOLE_LUT_POINT);
								lutEffect.SetFrontNonLutPoint(WHOLE_NON_LUT_POINT);
							}
							else
							{
								lutEffect.SetFrontLutPoint(template.lutPosition);
								lutEffect.SetFrontNonLutPoint(template.nonLutPosition);
							}
							lutEffect.SetBackLutPoint(global::UnityEngine.Vector2.zero);
							lutEffect.SetBackNonLutPoint(global::UnityEngine.Vector2.zero);
							break;
						case 1:
							lutEffect.SetBackLutTex(template.texture3D);
							lutEffect.SetBackLutBlend(inputWeight);
							if (template.isWholeLut)
							{
								lutEffect.SetBackLutPoint(WHOLE_LUT_POINT);
								lutEffect.SetBackNonLutPoint(WHOLE_NON_LUT_POINT);
							}
							else
							{
								lutEffect.SetBackLutPoint(template.lutPosition);
								lutEffect.SetBackNonLutPoint(template.nonLutPosition);
							}
							break;
						}
						num3++;
						flag = false;
					}
				}
				array = Clips;
				num2 = (uint)(num + 1);
				num++;
			}
			if (flag)
			{
				lutEffect.SetFrontLutTex(null);
				lutEffect.SetBackLutTex(null);
				lutEffect.SetFrontLutBlend(0f);
				lutEffect.SetBackLutBlend(0f);
			}
		}
	}
}
