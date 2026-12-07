using System;
using System.Collections.Generic;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[TrackBindingType(typeof(global::UnityEngine.AudioSource))]
	[TrackClipType(typeof(AudioPlayableAsset), false)]
	public class AudioTrack : TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private AudioMixerProperties m_TrackProperties = new AudioMixerProperties();

		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs
		{
			get
			{
				AudioTrack audioTrack = this;
				yield return global::UnityEngine.Audio.AudioPlayableBinding.Create(audioTrack.name, audioTrack);
			}
		}

		public TimelineClip CreateClip(global::UnityEngine.AudioClip clip)
		{
			TimelineClip timelineClip;
			if (clip == null)
			{
				timelineClip = null;
			}
			else
			{
				timelineClip = CreateDefaultClip();
				global::UnityEngine.Object asset = timelineClip.asset;
				AudioPlayableAsset audioPlayableAsset = ((asset is null) ? null : (asset as AudioPlayableAsset));
				if (audioPlayableAsset != null)
				{
					audioPlayableAsset.clip = clip;
				}
				timelineClip.duration = clip.length;
				timelineClip.displayName = clip.name;
			}
			return timelineClip;
		}

		internal override global::UnityEngine.Playables.Playable CompileClips(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree)
		{
			global::UnityEngine.Audio.AudioMixerPlayable audioMixerPlayable = global::UnityEngine.Audio.AudioMixerPlayable.Create(graph, timelineClips.Count);
			if (hasCurves)
			{
				audioMixerPlayable.GetHandle().SetScriptInstance(m_TrackProperties.Clone());
			}
			int num = 0;
			global::UnityEngine.Playables.PlayableGraph graph2 = graph;
			while (num < timelineClips.Count)
			{
				TimelineClip timelineClip = timelineClips[num];
				global::UnityEngine.Object asset = timelineClip.asset;
				global::UnityEngine.Playables.PlayableAsset playableAsset = ((asset is null || !(asset is global::UnityEngine.Playables.PlayableAsset)) ? null : (asset as global::UnityEngine.Playables.PlayableAsset));
				if (!(playableAsset == null))
				{
					global::UnityEngine.Object asset2 = timelineClip.asset;
					AudioPlayableAsset audioPlayableAsset = ((asset2 is null || !(asset2 is AudioPlayableAsset)) ? null : (asset2 as AudioPlayableAsset));
					float num2 = ((audioPlayableAsset != null) ? audioPlayableAsset.bufferingTime : 0.1f);
					global::UnityEngine.Playables.Playable playable = playableAsset.CreatePlayable(graph2, go);
					if (playable.IsValid())
					{
						if (playable.IsPlayableOfType<global::UnityEngine.Audio.AudioClipPlayable>())
						{
							global::UnityEngine.Audio.AudioClipPlayable audioClipPlayable = (global::UnityEngine.Audio.AudioClipPlayable)playable;
							AudioClipProperties audioClipProperties = audioClipPlayable.GetHandle().GetObject<AudioClipProperties>();
							float volume = m_TrackProperties.volume;
							float volume2 = audioClipProperties.volume;
							float volume3;
							if (!(volume * volume2 < 0f))
							{
								float num3 = volume * volume2;
								float num4 = 1f;
								float num5 = num3;
								uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
								uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
								volume3 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
							}
							else
							{
								volume3 = 0f;
							}
							audioClipPlayable.SetVolume(volume3);
							float stereoPan = m_TrackProperties.stereoPan;
							float stereoPan2;
							if (!(stereoPan < -1f))
							{
								float num8 = 1f;
								float num9 = stereoPan;
								uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
								uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
								stereoPan2 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
							}
							else
							{
								stereoPan2 = -1f;
							}
							audioClipPlayable.SetStereoPan(stereoPan2);
							float spatialBlend = m_TrackProperties.spatialBlend;
							float spatialBlend2;
							if (!(spatialBlend < 0f))
							{
								float num12 = 1f;
								float num13 = spatialBlend;
								uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
								uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
								spatialBlend2 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
							}
							else
							{
								spatialBlend2 = 0f;
							}
							audioClipPlayable.SetSpatialBlend(spatialBlend2);
						}
						tree.Add(new ScheduleRuntimeClip(parentMixer: audioMixerPlayable, clip: timelineClip, clipPlayable: playable, startDelay: num2));
						bool flag = graph2.Connect(playable, 0, audioMixerPlayable, num);
						global::UnityEngine.Playables.PlayableExtensions.SetSpeed(value: timelineClip.timeScale, playable: playable);
						global::UnityEngine.Playables.PlayableExtensions.SetDuration(value: timelineClip.extrapolatedDuration, playable: playable);
						audioMixerPlayable.SetInputWeight(playable, 1f);
					}
				}
				num++;
			}
			ConfigureTrackAnimation(tree, go, audioMixerPlayable);
			return audioMixerPlayable;
		}

		private void OnValidate()
		{
			AudioMixerProperties trackProperties = m_TrackProperties;
			float volume = trackProperties.volume;
			float stereoPan = trackProperties.stereoPan;
			float spatialBlend = trackProperties.spatialBlend;
			float volume2;
			if (!(volume < 0f))
			{
				float num = 1f;
				float num2 = volume;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				volume2 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				volume2 = 0f;
			}
			trackProperties.volume = volume2;
			float stereoPan2;
			if (!(stereoPan < -1f))
			{
				float num5 = 1f;
				float num6 = stereoPan;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				stereoPan2 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
			}
			else
			{
				stereoPan2 = -1f;
			}
			trackProperties.stereoPan = stereoPan2;
			float spatialBlend2;
			if (!(spatialBlend < 0f))
			{
				float num9 = 1f;
				float num10 = spatialBlend;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				spatialBlend2 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
			}
			else
			{
				spatialBlend2 = 0f;
			}
			trackProperties.spatialBlend = spatialBlend2;
		}
	}
}
