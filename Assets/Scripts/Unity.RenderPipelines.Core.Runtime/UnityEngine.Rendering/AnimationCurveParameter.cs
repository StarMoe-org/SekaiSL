using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class AnimationCurveParameter : VolumeParameter<global::UnityEngine.AnimationCurve>
	{
		public AnimationCurveParameter(global::UnityEngine.AnimationCurve value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override void Interp(global::UnityEngine.AnimationCurve lhsCurve, global::UnityEngine.AnimationCurve rhsCurve, float t)
		{
			m_Value = lhsCurve;
			KeyframeUtility.InterpAnimationCurve(ref m_Value, rhsCurve, t);
		}

		public override void SetValue(VolumeParameter parameter)
		{
			AnimationCurveParameter animationCurveParameter = (AnimationCurveParameter)parameter;
			m_Value.CopyFrom(animationCurveParameter.m_Value);
		}

		public override object Clone()
		{
			return new AnimationCurveParameter(new global::UnityEngine.AnimationCurve(GetValue<global::UnityEngine.AnimationCurve>().keys), overrideState);
		}

		public override int GetHashCode()
		{
			int hashCode = overrideState.GetHashCode();
			return value.GetHashCode() + hashCode * 23;
		}
	}
}
