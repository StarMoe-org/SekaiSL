using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Rendering.Components;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class EnablePostEffectToCameraDecorationMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> _clips;

		public void Setup(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clips)
		{
			_clips = clips;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			global::Sekai.Rendering.Components.EnablePostEffectToCameraDecoration.EnablePostEffect = GetClip(playable.GetTime()) != null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clips = _clips;
			if (clips != null)
			{
				foreach (global::UnityEngine.Timeline.TimelineClip item in clips)
				{
					if (item.start <= time && item.end > time)
					{
						return item;
					}
				}
				return null;
			}
			return null;
		}
	}
}
