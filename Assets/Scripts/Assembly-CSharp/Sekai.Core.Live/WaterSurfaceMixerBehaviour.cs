using System.Linq;
using CP;
using Sekai.Rendering;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class WaterSurfaceMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private WaterSurfaceClip[] _clips;

		private global::Sekai.Rendering.WaterSurfaceController _waterSurfaceController;

		protected global::UnityEngine.Playables.PlayableDirector Director { get; private set; }

		public void Initialize(WaterSurfaceTrack track, global::Sekai.Rendering.WaterSurfaceController waterSurfaceController, global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			if (clips != null)
			{
				_clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<WaterSurfaceClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = _clips.Select((WaterSurfaceClip c) => c.Smoothness).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = _clips.Select((WaterSurfaceClip c) => c.DistortionPower).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends3 = _clips.Select((WaterSurfaceClip c) => c.DistortionDistance).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends4 = _clips.Select((WaterSurfaceClip c) => c.WaveMoveSpeed).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends5 = _clips.Select((WaterSurfaceClip c) => c.WaveNoiseSize).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends6 = _clips.Select((WaterSurfaceClip c) => c.NormalNoiseSize).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends7 = _clips.Select((WaterSurfaceClip c) => c.NormalPower).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends8 = _clips.Select((WaterSurfaceClip c) => c.Brightness).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector3Blend[] blends9 = _clips.Select((WaterSurfaceClip c) => c.LightDir).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends10 = _clips.Select((WaterSurfaceClip c) => c.PolarCenterPos).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends11 = _clips.Select((WaterSurfaceClip c) => c.RadialScale).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends12 = _clips.Select((WaterSurfaceClip c) => c.RadialSpreadSpeed).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends13 = _clips.Select((WaterSurfaceClip c) => c.RotationSpeed).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends14 = _clips.Select((WaterSurfaceClip c) => c.PolarCenterMaskSize).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends15 = _clips.Select((WaterSurfaceClip c) => c.PolarCenterMaskFade).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends3, clips);
				bool flag4 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends4, clips);
				bool flag5 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends5, clips);
				bool flag6 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends6, clips);
				bool flag7 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends7, clips);
				bool flag8 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends8, clips);
				bool flag9 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector3>.Setup(blends9, clips);
				bool flag10 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends10, clips);
				bool flag11 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends11, clips);
				bool flag12 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends12, clips);
				bool flag13 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends13, clips);
				bool flag14 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends14, clips);
				bool flag15 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends15, clips);
			}
			Director = director;
			_waterSurfaceController = waterSurfaceController;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (_waterSurfaceController == null)
			{
				global::CP.LogUtility.LogError("[NullReferenceException] Target(WaterSurfaceController) is null");
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			int currentClipIndex = playable.GetCurrentClipIndex();
			if ((uint)currentClipIndex >> 31 << 31 == 0)
			{
				ProcessWaterSurface(currentClipIndex, Director.time, _waterSurfaceController);
			}
		}

		private void ProcessWaterSurface(int currentClipIndex, double timelineTimeStamp, global::Sekai.Rendering.WaterSurfaceController controller)
		{
			WaterSurfaceClip[] clips = _clips;
			int num = clips.Length;
			WaterSurfaceClip waterSurfaceClip = clips[currentClipIndex];
			controller.UpdateTimerParameter(timelineTimeStamp);
			controller.UpdateSmoothnessParameters(waterSurfaceClip.Smoothness.CalcBlend(timelineTimeStamp));
			controller.UpdateDistortionParameters(waterSurfaceClip.DistortionPower.CalcBlend(timelineTimeStamp), waterSurfaceClip.DistortionDistance.CalcBlend(timelineTimeStamp), waterSurfaceClip.WaveMoveSpeed.CalcBlend(timelineTimeStamp));
			controller.UpdateWaveParameters(waterSurfaceClip.WaveNoiseSize.CalcBlend(timelineTimeStamp), waterSurfaceClip.NormalNoiseSize.CalcBlend(timelineTimeStamp), waterSurfaceClip.NormalPower.CalcBlend(timelineTimeStamp), waterSurfaceClip.Brightness.CalcBlend(timelineTimeStamp), waterSurfaceClip.LightDir.CalcBlend(timelineTimeStamp));
			controller.UpdateSecondaryNormalParameters(waterSurfaceClip.UseSecondaryNormal.Param);
			global::Sekai.Timeline.Common.ReferenceBoolParam usePolarUV = waterSurfaceClip.UsePolarUV;
			controller.UpdatePolarWaveParameters(centerPos: waterSurfaceClip.PolarCenterPos.CalcBlend(timelineTimeStamp), radialScale: waterSurfaceClip.RadialScale.CalcBlend(timelineTimeStamp), radialSpreadSpeed: waterSurfaceClip.RadialSpreadSpeed.CalcBlend(timelineTimeStamp), rotationSpeed: waterSurfaceClip.RotationSpeed.CalcBlend(timelineTimeStamp), maskSize: waterSurfaceClip.PolarCenterMaskSize.CalcBlend(timelineTimeStamp), maskFade: waterSurfaceClip.PolarCenterMaskFade.CalcBlend(timelineTimeStamp), usePolarUV: usePolarUV.Param);
		}
	}
}
