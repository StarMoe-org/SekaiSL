using CP;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Timeline
{
	public class SectionStopBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public ISectionStopReceiver Receiver { get; set; }

		public string OwnerName { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (global::UnityEngine.Application.isPlaying)
			{
				ISectionStopReceiver sectionStopReceiver = Receiver;
				if (sectionStopReceiver != null)
				{
					sectionStopReceiver.RequestSectionStop();
				}
				else
				{
					global::CP.LogUtility.LogError("停止クリップの受け取り手(ISectionStopReceiverの実装)が見つからないため停止できません : owner=" + OwnerName);
				}
			}
		}
	}
}
