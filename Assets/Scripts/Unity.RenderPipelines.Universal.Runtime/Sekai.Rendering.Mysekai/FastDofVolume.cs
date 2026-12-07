using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Mysekai/FastDof (Mysekai)")]
	public sealed class FastDofVolume : global::UnityEngine.Rendering.VolumeComponent, global::UnityEngine.Rendering.Universal.IPostProcessComponent
	{
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.FloatParameter nearBokehStartDistance = new global::UnityEngine.Rendering.FloatParameter(0f);

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.FloatParameter nearBokehEndDistance = new global::UnityEngine.Rendering.FloatParameter(1f);

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.FloatParameter farBokehStartDistance = new global::UnityEngine.Rendering.FloatParameter(3f);

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.FloatParameter farBokehEndDistance = new global::UnityEngine.Rendering.FloatParameter(5f);

		public global::UnityEngine.Rendering.ClampedFloatParameter bokehRadius = new global::UnityEngine.Rendering.ClampedFloatParameter(2f, 0.01f, 10f);

		public global::UnityEngine.Rendering.MinFloatParameter bokehLuminance = new global::UnityEngine.Rendering.MinFloatParameter(1f, 0.001f);

		private float _prevFarBokehEndDistance;

		private float _prevFarBokehStartDistance;

		private float _prevNearBokehEndDistance;

		private float _prevNearBokehStartDistance;

		public float NearBokehStatDistance => nearBokehStartDistance.value;

		public float NearBokehEndDistance => nearBokehEndDistance.value;

		public float FarBokehStartDistance => farBokehStartDistance.value;

		public float FarBokehEndDistance => farBokehEndDistance.value;

		public FastDofVolume()
		{
			displayName = "FastDof (Mysekai)";
			float value = nearBokehStartDistance.value;
			global::UnityEngine.Rendering.FloatParameter floatParameter = nearBokehEndDistance;
			_prevNearBokehStartDistance = value;
			float value2 = floatParameter.value;
			global::UnityEngine.Rendering.FloatParameter floatParameter2 = farBokehStartDistance;
			_prevNearBokehEndDistance = value2;
			float value3 = floatParameter2.value;
			global::UnityEngine.Rendering.FloatParameter floatParameter3 = farBokehEndDistance;
			_prevFarBokehStartDistance = value3;
			_prevFarBokehEndDistance = floatParameter3.value;
		}

		public bool IsActive()
		{
			return intensity.value > 0f;
		}

		public bool IsTileCompatible()
		{
			return false;
		}

		public void SetDofRangeParameter(float nearStartDistance, float nearEndDistance, float farStartDistance, float farEndDistance)
		{
			nearBokehStartDistance.value = global::System.Math.Max(0f, nearStartDistance);
			global::UnityEngine.Rendering.FloatParameter floatParameter = nearBokehStartDistance;
			nearBokehEndDistance.value = global::System.Math.Max(floatParameter.value + 0.001f, nearEndDistance);
			global::UnityEngine.Rendering.FloatParameter floatParameter2 = farBokehEndDistance;
			farBokehStartDistance.value = global::System.Math.Max(floatParameter2.value + 0.001f, farStartDistance);
			global::UnityEngine.Rendering.FloatParameter floatParameter3 = farBokehStartDistance;
			farBokehEndDistance.value = global::System.Math.Max(floatParameter3.value + 0.001f, farEndDistance);
			float value = nearBokehStartDistance.value;
			global::UnityEngine.Rendering.FloatParameter floatParameter4 = nearBokehEndDistance;
			_prevNearBokehStartDistance = value;
			float value2 = floatParameter4.value;
			global::UnityEngine.Rendering.FloatParameter floatParameter5 = farBokehStartDistance;
			_prevNearBokehEndDistance = value2;
			float value3 = floatParameter5.value;
			global::UnityEngine.Rendering.FloatParameter floatParameter6 = farBokehEndDistance;
			_prevFarBokehStartDistance = value3;
			_prevFarBokehEndDistance = floatParameter6.value;
		}

		private void ClampedFloatParameterWithChanged(float min, float max, global::UnityEngine.Rendering.FloatParameter value, ref float prevValue)
		{
			if (global::System.Math.Abs(prevValue - value.value) > 0.001f)
			{
				value.value = global::System.Math.Max(min, global::System.Math.Min(value.value, max));
				prevValue = value.value;
			}
		}

		public override void Override(global::UnityEngine.Rendering.VolumeComponent state, float interpFactor)
		{
			base.Override(state, interpFactor);
			ClampedFloatParameterWithChanged(0f, nearBokehEndDistance.value + -0.001f, nearBokehStartDistance, ref _prevNearBokehStartDistance);
			ClampedFloatParameterWithChanged(nearBokehStartDistance.value + 0.001f, farBokehStartDistance.value + -0.001f, nearBokehEndDistance, ref _prevNearBokehEndDistance);
			ClampedFloatParameterWithChanged(nearBokehEndDistance.value + 0.001f, farBokehEndDistance.value + -0.001f, farBokehStartDistance, ref _prevFarBokehStartDistance);
			ClampedFloatParameterWithChanged(farBokehStartDistance.value + 0.001f, float.MaxValue, farBokehEndDistance, ref _prevFarBokehEndDistance);
		}
	}
}
