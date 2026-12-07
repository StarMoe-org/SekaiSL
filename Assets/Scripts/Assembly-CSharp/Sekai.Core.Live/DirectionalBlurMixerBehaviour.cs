using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class DirectionalBlurMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<DirectionalBlurParamType>, DirectionalBlurParamType>
	{
		private DirectionalBlurClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<DirectionalBlurClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = m_Clips.Select((DirectionalBlurClip c) => c.DirectionalBlurStrength).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = m_Clips.Select((DirectionalBlurClip c) => c.DirectionalBlurDirection).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends3 = m_Clips.Select((DirectionalBlurClip c) => c.RadialBlurStrength).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends4 = m_Clips.Select((DirectionalBlurClip c) => c.RadialBlurCenterPosition).ToArray();
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends3, clips);
				global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends4, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, DirectionalBlurParamType paramType)
		{
			switch (paramType)
			{
			case DirectionalBlurParamType.DirectionalBlur:
				target.SetDirectionalBlurParamType(0);
				target.SetDirectionalBlurStrength(0f);
				target.SetDirectionalBlurDirection(0f);
				break;
			case DirectionalBlurParamType.RadialBlur:
				target.SetDirectionalBlurParamType(1);
				target.SetRadialBlurStrength(0f);
				target.SetRadialBlurCenterPosition(global::UnityEngine.Vector2.zero);
				break;
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, DirectionalBlurParamType paramType)
		{
			DirectionalBlurClip directionalBlurClip = m_Clips[currentClipIndex];
			switch (paramType)
			{
			case DirectionalBlurParamType.DirectionalBlur:
				target.SetDirectionalBlurParamType(0);
				target.SetDirectionalBlurStrength(directionalBlurClip.DirectionalBlurStrength.CalcBlend(timelineTimeStamp));
				target.SetDirectionalBlurDirection(directionalBlurClip.DirectionalBlurDirection.CalcBlend(timelineTimeStamp));
				break;
			case DirectionalBlurParamType.RadialBlur:
				target.SetDirectionalBlurParamType(1);
				target.SetRadialBlurStrength(directionalBlurClip.RadialBlurStrength.CalcBlend(timelineTimeStamp));
				target.SetRadialBlurCenterPosition(directionalBlurClip.RadialBlurCenterPosition.CalcBlend(timelineTimeStamp));
				break;
			}
		}
	}
}
