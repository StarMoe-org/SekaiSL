using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class ChromaticAberrationMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<ChromaticAberrationParamType>, ChromaticAberrationParamType>
	{
		private ChromaticAberrationClip[] _clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			_clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<ChromaticAberrationClip>().ToArray();
			global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends = _clips.Select((ChromaticAberrationClip c) => c.OffsetR).ToArray();
			global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends2 = _clips.Select((ChromaticAberrationClip c) => c.OffsetG).ToArray();
			global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends3 = _clips.Select((ChromaticAberrationClip c) => c.OffsetB).ToArray();
			bool flag = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends, clips);
			bool flag2 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends2, clips);
			bool flag3 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends3, clips);
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends4 = _clips.Select((ChromaticAberrationClip c) => c.ScaleR).ToArray();
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends5 = _clips.Select((ChromaticAberrationClip c) => c.ScaleG).ToArray();
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends6 = _clips.Select((ChromaticAberrationClip c) => c.ScaleB).ToArray();
			bool flag4 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends4, clips);
			bool flag5 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends5, clips);
			global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends6, clips);
		}

		protected override void DisablePostEffect(IPostEffect target, ChromaticAberrationParamType paramType)
		{
			switch (paramType)
			{
			case ChromaticAberrationParamType.FullScreen:
				target.SetChromaticAberrationParamType(0);
				target.SetChromaticAberrationOffsetR(global::UnityEngine.Vector2.zero);
				target.SetChromaticAberrationOffsetG(global::UnityEngine.Vector2.zero);
				target.SetChromaticAberrationOffsetB(global::UnityEngine.Vector2.zero);
				break;
			case ChromaticAberrationParamType.Lateral:
				target.SetChromaticAberrationParamType(1);
				target.SetChromaticAberrationSceleRgb(global::UnityEngine.Vector3.zero);
				break;
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, ChromaticAberrationParamType paramType)
		{
			ChromaticAberrationClip chromaticAberrationClip = _clips[currentClipIndex];
			switch (paramType)
			{
			case ChromaticAberrationParamType.FullScreen:
			{
				target.SetChromaticAberrationParamType(0);
				global::UnityEngine.Vector2 vector = chromaticAberrationClip.OffsetR.CalcBlend(timelineTimeStamp);
				target.SetChromaticAberrationOffsetR(new global::UnityEngine.Vector2
				{
					x = vector.x * 0.1f,
					y = vector.y * 0.1f
				});
				global::UnityEngine.Vector2 vector2 = chromaticAberrationClip.OffsetG.CalcBlend(timelineTimeStamp);
				target.SetChromaticAberrationOffsetG(new global::UnityEngine.Vector2
				{
					x = vector2.x * 0.1f,
					y = vector2.y * 0.1f
				});
				global::UnityEngine.Vector2 vector3 = chromaticAberrationClip.OffsetB.CalcBlend(timelineTimeStamp);
				target.SetChromaticAberrationOffsetB(new global::UnityEngine.Vector2
				{
					x = vector3.x * 0.1f,
					y = vector3.y * 0.1f
				});
				target.SetChromaticAberrationSceleRgb(global::UnityEngine.Vector3.zero);
				break;
			}
			case ChromaticAberrationParamType.Lateral:
			{
				target.SetChromaticAberrationParamType(1);
				target.SetChromaticAberrationOffsetR(global::UnityEngine.Vector2.zero);
				target.SetChromaticAberrationOffsetG(global::UnityEngine.Vector2.zero);
				target.SetChromaticAberrationOffsetB(global::UnityEngine.Vector2.zero);
				float x = chromaticAberrationClip.ScaleR.CalcBlend(timelineTimeStamp);
				float y = chromaticAberrationClip.ScaleG.CalcBlend(timelineTimeStamp);
				float z = chromaticAberrationClip.ScaleB.CalcBlend(timelineTimeStamp);
				target.SetChromaticAberrationSceleRgb(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				break;
			}
			}
		}
	}
}
