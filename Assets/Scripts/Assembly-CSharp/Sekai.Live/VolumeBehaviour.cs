using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Sekai.Live
{
	[global::System.SerializableAttribute]
	public class VolumeBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Rendering.VolumeProfile profile;

		public int layer;

		private global::UnityEngine.Rendering.Volume volume;

		private bool hasVolume;

		public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
		{
			if (this.volume == null)
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = $"Volume{gameObject.GetInstanceID()}";
				gameObject.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				this.volume = gameObject.AddComponent<global::UnityEngine.Rendering.Volume>();
				global::UnityEngine.Rendering.Volume volume = this.volume;
				volume.weight = 0f;
				volume.isGlobal = true;
				volume.priority = 1f;
			}
			hasVolume = true;
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			if (volume != null)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(volume.gameObject);
			}
			hasVolume = false;
		}

		public void SetWeight(float weight)
		{
			if (hasVolume)
			{
				volume.weight = weight;
			}
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (hasVolume)
			{
				volume.profile = profile;
				volume.gameObject.layer = layer;
			}
		}
	}
}
