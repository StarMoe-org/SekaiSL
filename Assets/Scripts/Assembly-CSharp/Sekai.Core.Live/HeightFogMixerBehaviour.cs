using System.Linq;
using CP;
using Sekai.Rendering;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class HeightFogMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private HeightFogClip[] clips;

		private global::Sekai.Rendering.IHeightFogController _heightFogController;

		protected global::UnityEngine.Playables.PlayableDirector Director { get; private set; }

		public void Initialize(HeightFogTrack track, global::Sekai.Rendering.IHeightFogController heightFogControllerController, global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			if (clips != null)
			{
				this.clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<HeightFogClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = this.clips.Select((HeightFogClip c) => c.FogIntensity).ToArray();
				global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogAxisMode>[] array = this.clips.Select((HeightFogClip c) => c.AxisMode).ToArray();
				global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Rendering.HeightFogEnums.FogLayersMode>[] array2 = this.clips.Select((HeightFogClip c) => c.FogMode).ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends2 = this.clips.Select((HeightFogClip c) => c.DistanceColorStart).ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends3 = this.clips.Select((HeightFogClip c) => c.DistanceColorEnd).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends4 = this.clips.Select((HeightFogClip c) => c.DistanceColorDuo).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends5 = this.clips.Select((HeightFogClip c) => c.DistanceStart).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends6 = this.clips.Select((HeightFogClip c) => c.DistanceEnd).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends7 = this.clips.Select((HeightFogClip c) => c.HeightStart).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends8 = this.clips.Select((HeightFogClip c) => c.HeightEnd).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends9 = this.clips.Select((HeightFogClip c) => c.FarDistanceHeight).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends10 = this.clips.Select((HeightFogClip c) => c.FarDistanceOffset).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends3, clips);
				bool flag4 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends4, clips);
				bool flag5 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends5, clips);
				bool flag6 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends6, clips);
				bool flag7 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends7, clips);
				bool flag8 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends8, clips);
				bool flag9 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends9, clips);
				bool flag10 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends10, clips);
			}
			Director = director;
			_heightFogController = heightFogControllerController;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (_heightFogController != null)
			{
				if ((uint)playable.GetCurrentClipIndex() >> 31 << 31 != 0)
				{
					DisablePostEffect(_heightFogController);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("[NullReferenceException] Target(IHeightFogController) is null");
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			int currentClipIndex = playable.GetCurrentClipIndex();
			if ((uint)currentClipIndex >> 31 << 31 == 0)
			{
				ProcessHeightFog(currentClipIndex, Director.time, _heightFogController);
			}
		}

		protected void DisablePostEffect(global::Sekai.Rendering.IHeightFogController controller)
		{
			controller.UpdateIntensity(0f);
		}

		private void ProcessHeightFog(int currentClipIndex, double timelineTimeStamp, global::Sekai.Rendering.IHeightFogController heightFogController)
		{
			HeightFogClip[] array = clips;
			int num = array.Length;
			HeightFogClip heightFogClip = array[currentClipIndex];
			if (!heightFogController.UseDirectParams())
			{
				heightFogController.UpdateIntensity(heightFogClip.FogIntensity.CalcBlend(timelineTimeStamp));
				heightFogController.UpdateAxis(heightFogClip.AxisMode.Param);
				heightFogController.UpdateMultiplyDistanceAndHeight(heightFogClip.FogMode.Param);
				heightFogController.UpdateLightParams(heightFogClip.LightIntensity.CalcBlend(timelineTimeStamp));
				heightFogController.UpdateDistanceParams(heightFogClip.DistanceColorStart.CalcBlend(timelineTimeStamp), heightFogClip.DistanceColorEnd.CalcBlend(timelineTimeStamp), heightFogClip.DistanceColorDuo.CalcBlend(timelineTimeStamp), heightFogClip.DistanceStart.CalcBlend(timelineTimeStamp), heightFogClip.DistanceEnd.CalcBlend(timelineTimeStamp));
				heightFogController.UpdateHeightParams(heightFogClip.HeightStart.CalcBlend(timelineTimeStamp), heightFogClip.HeightEnd.CalcBlend(timelineTimeStamp), heightFogClip.FarDistanceHeight.CalcBlend(timelineTimeStamp), heightFogClip.FarDistanceOffset.CalcBlend(timelineTimeStamp));
				heightFogController.UpdateTime((float)timelineTimeStamp);
			}
		}
	}
}
