using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class MainCameraUvScrollMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<MainCameraUvScrollParamType>, MainCameraUvScrollParamType>
	{
		private MainCameraUvScrollClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<MainCameraUvScrollClip>().ToArray();
				global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(m_Clips.Select((MainCameraUvScrollClip c) => c.ScrollOffset).ToArray(), clips);
			}
			else
			{
				m_Clips = null;
			}
		}

		protected override void DisablePostEffect(IPostEffect target, MainCameraUvScrollParamType paramType)
		{
			if (paramType == MainCameraUvScrollParamType.MainCameraUvScroll)
			{
				target.SetMainCameraUvScrollOffset(global::UnityEngine.Vector2.zero);
				target.SetMainCameraUvScrollWrapMode(MainCameraUvScrollWrapMode.Clamp);
				target.SetMainCameraUvScrollApplyToScreenPos(enable: false);
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, MainCameraUvScrollParamType paramType)
		{
			if ((uint)currentClipIndex >> 31 << 31 != 0)
			{
				return;
			}
			MainCameraUvScrollClip[] clips = m_Clips;
			if (clips == null)
			{
				return;
			}
			int num = clips.Length;
			if (num > currentClipIndex)
			{
				if ((uint)currentClipIndex >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (paramType == MainCameraUvScrollParamType.MainCameraUvScroll)
				{
					MainCameraUvScrollClip mainCameraUvScrollClip = clips[currentClipIndex];
					target.SetMainCameraUvScrollOffset(mainCameraUvScrollClip.ScrollOffset.CalcBlend(timelineTimeStamp));
					target.SetMainCameraUvScrollWrapMode(mainCameraUvScrollClip.WrapMode.Param);
					target.SetMainCameraUvScrollApplyToScreenPos(mainCameraUvScrollClip.ApplyToScreenPos.Param);
				}
			}
		}
	}
}
