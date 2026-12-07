using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Timeline
{
	public class SectionPauseBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (global::UnityEngine.Application.isPlaying && !(Director == null))
			{
				Director.Pause();
			}
		}
	}
}
