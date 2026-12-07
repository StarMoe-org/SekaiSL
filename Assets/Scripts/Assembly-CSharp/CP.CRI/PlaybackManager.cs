using System;
using System.Collections.Generic;
using CriWare;
using UnityEngine;

namespace CP.CRI
{
	public class PlaybackManager : global::UnityEngine.MonoBehaviour
	{
		private struct CriPlayback
		{
			public global::CriWare.CriAtomExPlayback Playback { get; private set; }

			public global::System.Action Callback { get; private set; }

			public CriPlayback(global::CriWare.CriAtomExPlayback playback, global::System.Action callback)
			{
				Playback = playback;
				Callback = callback;
			}
		}

		private static global::System.Collections.Generic.List<global::CP.CRI.PlaybackManager.CriPlayback> playbackList = new global::System.Collections.Generic.List<global::CP.CRI.PlaybackManager.CriPlayback>();

		public void Add(global::CriWare.CriAtomExPlayback playback, global::System.Action callback = null)
		{
			playbackList.Add(new CriPlayback(playback, callback));
		}

		public global::CriWare.CriAtomExPlayback? Get(uint id)
		{
			int num = 0;
			global::CriWare.CriAtomExPlayback? criAtomExPlayback;
			while (true)
			{
				if (num < playbackList.Count)
				{
					CriPlayback criPlayback = playbackList[num];
					if (criPlayback.Playback.id != id)
					{
						num++;
						continue;
					}
					criAtomExPlayback = null;
					criAtomExPlayback = criPlayback.Playback;
					break;
				}
				criAtomExPlayback = null;
				break;
			}
			return criAtomExPlayback;
		}

		public bool Stop(uint id)
		{
			int num = 0;
			int count;
			while (true)
			{
				count = playbackList.Count;
				if (num >= count)
				{
					break;
				}
				if (playbackList[num].Playback.id != id)
				{
					num++;
					continue;
				}
				new global::CriWare.CriAtomExPlayback(id).Stop();
				break;
			}
			return num < count;
		}

		public bool Stop(uint id, bool noticeCallback)
		{
			int num = 0;
			int count;
			while (true)
			{
				count = playbackList.Count;
				if (num >= count)
				{
					break;
				}
				CriPlayback criPlayback = playbackList[num];
				if (criPlayback.Playback.id != id)
				{
					num++;
					continue;
				}
				playbackList.RemoveAt(num);
				if (!noticeCallback)
				{
					global::CP.SystemUtility.SafeCallback(criPlayback.Callback);
				}
				new global::CriWare.CriAtomExPlayback(id).Stop();
				break;
			}
			return num < count;
		}

		public void StopAll(bool noticeCallback = false)
		{
			int num = 0;
			global::System.Collections.Generic.List<global::CP.CRI.PlaybackManager.CriPlayback> list;
			global::System.Collections.Generic.List<global::CP.CRI.PlaybackManager.CriPlayback> list2;
			while (true)
			{
				list = playbackList;
				int count = list.Count;
				list2 = playbackList;
				if (num >= count)
				{
					break;
				}
				CriPlayback criPlayback = list2[num];
				criPlayback.Playback.Stop();
				if (noticeCallback)
				{
					global::CP.SystemUtility.SafeCallback(criPlayback.Callback);
				}
				num++;
			}
			int count2 = list2.Count;
			list.Clear();
		}

		public bool Pause(uint id)
		{
			int num = 0;
			int count;
			while (true)
			{
				count = playbackList.Count;
				if (num >= count)
				{
					break;
				}
				if (playbackList[num].Playback.id != id)
				{
					num++;
					continue;
				}
				new global::CriWare.CriAtomExPlayback(id).Pause();
				break;
			}
			return num < count;
		}

		public bool Resume(uint id)
		{
			int num = 0;
			int count;
			while (true)
			{
				count = playbackList.Count;
				if (num >= count)
				{
					break;
				}
				if (playbackList[num].Playback.id != id)
				{
					num++;
					continue;
				}
				new global::CriWare.CriAtomExPlayback(id).Resume(global::CriWare.CriAtomEx.ResumeMode.PausedPlayback);
				break;
			}
			return num < count;
		}

		private void Update()
		{
			for (int num = 0; num < playbackList.Count; num++)
			{
				CriPlayback criPlayback = playbackList[num];
				if (criPlayback.Playback.status == global::CriWare.CriAtomExPlayback.Status.Removed)
				{
					playbackList.RemoveAt(num);
					global::CP.SystemUtility.SafeCallback(criPlayback.Callback);
					num += -1;
				}
			}
		}

		public void StopAll()
		{
			for (int num = 0; num < playbackList.Count; num++)
			{
				if (playbackList[num].Playback.GetStatus() != global::CriWare.CriAtomExPlayback.Status.Removed)
				{
					playbackList[num].Playback.Stop();
				}
			}
		}

		public void SetBlockIndex(uint id, int index)
		{
			int num = 0;
			while (true)
			{
				if (num >= playbackList.Count)
				{
					return;
				}
				if (playbackList[num].Playback.id == id)
				{
					break;
				}
				num++;
			}
			new global::CriWare.CriAtomExPlayback(id).SetNextBlockIndex(index);
		}
	}
}
