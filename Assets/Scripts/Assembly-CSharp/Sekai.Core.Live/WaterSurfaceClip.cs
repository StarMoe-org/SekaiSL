using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class WaterSurfaceClip : global::Sekai.Timeline.Common.ReferenceClipBase
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _smoothness = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.RangeAttribute(-0.5f, 0.5f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _distortionPower = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.1f);

		[global::UnityEngine.RangeAttribute(1f, 50f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _distortionDistance = new global::Sekai.Timeline.Common.ReferenceFloatBlend(5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _waveMoveSpeed = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _waveNoiseSize = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.one);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _normalNoiseSize = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.one);

		[global::UnityEngine.RangeAttribute(0f, 2f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _normalPower = new global::Sekai.Timeline.Common.ReferenceFloatBlend(1f);

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _brightness = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceVector3Blend _lightDir = new global::Sekai.Timeline.Common.ReferenceVector3Blend(new global::UnityEngine.Vector3
		{
			x = 1f,
			y = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam _useSecondaryNormal = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam _usePolarUV = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _polarCenterPos = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 50f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _radialScale = new global::Sekai.Timeline.Common.ReferenceFloatBlend(1f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _radialSpreadSpeed = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _rotationSpeed = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _polarCenterMaskSize = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _polarCenterMaskFade = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Smoothness => _smoothness;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DistortionPower => _distortionPower;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DistortionDistance => _distortionDistance;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend WaveMoveSpeed => _waveMoveSpeed;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend WaveNoiseSize => _waveNoiseSize;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend NormalNoiseSize => _normalNoiseSize;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend NormalPower => _normalPower;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Brightness => _brightness;

		public global::Sekai.Timeline.Common.ReferenceVector3Blend LightDir => _lightDir;

		public global::Sekai.Timeline.Common.ReferenceBoolParam UseSecondaryNormal => _useSecondaryNormal;

		public global::Sekai.Timeline.Common.ReferenceBoolParam UsePolarUV => _usePolarUV;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend PolarCenterPos => _polarCenterPos;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend RadialScale => _radialScale;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend RadialSpreadSpeed => _radialSpreadSpeed;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend RotationSpeed => _rotationSpeed;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend PolarCenterMaskSize => _polarCenterMaskSize;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend PolarCenterMaskFade => _polarCenterMaskFade;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph, null);
		}

		private void OnDestroy()
		{
		}
	}
}
