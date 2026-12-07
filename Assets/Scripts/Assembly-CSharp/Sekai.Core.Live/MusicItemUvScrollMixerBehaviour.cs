using System;
using System.Linq;
using Sekai.Extensions;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class MusicItemUvScrollMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.MusicItemModel targetMusicItemModel;

		private MusicItemUvScrollClip[] clips;

		public void Initialize(global::Sekai.Core.MusicItemModel musicItemModel, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetMusicItemModel = musicItemModel;
			if (clips != null)
			{
				this.clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<MusicItemUvScrollClip>().ToArray();
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (!(targetMusicItemModel == null) && !clips.IsNullOrEmpty())
			{
				int currentClipIndex = playable.GetCurrentClipIndex();
				if ((uint)currentClipIndex >> 31 << 31 == 0)
				{
					SetUVScaleAndOffset(clips[currentClipIndex]);
				}
				else
				{
					targetMusicItemModel.SetUVScaleAndOffset(global::UnityEngine.Vector2.one, global::UnityEngine.Vector2.zero);
				}
			}
		}

		private void SetUVScaleAndOffset(MusicItemUvScrollClip clip)
		{
			targetMusicItemModel.SetUVScaleAndOffset(offset: clip.UvOffset, scale: clip.UvScale);
		}
	}
}
