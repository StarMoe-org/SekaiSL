using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public interface IPostEffectMixerBehaviour<in TTrack, TParamType> where TTrack : IPostEffectTrack<TParamType> where TParamType : global::System.Enum
	{
		void Setup(global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips, IPostEffect target, TTrack track);
	}
}
