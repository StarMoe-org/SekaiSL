using System;
using UnityEngine.Playables;

namespace Sekai.Live
{
	[global::System.SerializableAttribute]
	public class VolumeMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			int inputCount = playable.GetInputCount();
			if (inputCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				float inputWeight = playable.GetInputWeight(num);
				((global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Live.VolumeBehaviour>)playable.GetInput(num)).GetBehaviour().SetWeight(inputWeight);
				if (inputCount == num + 1)
				{
					break;
				}
				num++;
			}
		}
	}
}
