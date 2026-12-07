using System;
using CriWare;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class SEPlayer : CriPlayer
	{
		private const int VR_SE_PLAYER3D_SIZE = 12;

		private const int SE_PLAYER_SIZE = 18;

		private const int INGAME_PLAYER_INDEX = 0;

		public const int OUTGAME_NORMAL_PLAYER_INDEX = 1;

		public const int OUTGAME_FADE_PLAYER_INDEX = 2;

		private const int VR_PLAYER_INDEX = 3;

		private const int VR_LOOP_PLAYER_INDEX = 4;

		private const int SAMPLE_PLAYER_INDEX = 5;

		public const int MYSEKAI_SOUNDOBJECT_PLAYER_INDEX = 6;

		public const int MYSEKAI_ENVIRONMENT_PLAYER_INDEX = 7;

		private global::CriWare.CriAtomExPlayer ingamePlayer;

		private global::CriWare.CriAtomExPlayer vrPlayer;

		private global::CriWare.CriAtomExPlayer vrLoopPlayer;

		private int player3dIndexNext;

		private global::DG.Tweening.Tweener seVolumeTweener;

		public float FadePlayerVolume
		{
			get
			{
				return players[2].GetParameterFloat32(global::CriWare.CriAtomEx.Parameter.Volume);
			}
			set
			{
				players[2].SetVolume(playerVolume * value);
				players[2].UpdateAll();
			}
		}

		public SEPlayer(SoundManager.AddPlayerHandler addPlayerCallback, int playbackPoolSize)
			: base(addPlayerCallback, typeof(SEPlayer).ToString(), 18, playbackPoolSize)
		{
			Initialize();
		}

		public override void Initialize()
		{
			ingamePlayer = players[0];
			vrPlayer = players[3];
			vrLoopPlayer = players[4];
			ingamePlayer.SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Native);
			players[1].SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
			players[2].SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
			vrPlayer.SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
			long num = 10L;
			while (true)
			{
				players[(nint)(num + -4L)].SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
				if (num + 1L == 22L)
				{
					break;
				}
				num++;
			}
			vrLoopPlayer.AttachFader();
			players[2].AttachFader();
		}

		public global::CriWare.CriAtomExPlayback PlayForIngame(string cueName, float volume = 1f, float startTime = 0f)
		{
			int playbackIndex = GetPlaybackIndex();
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = ingamePlayer;
			playbacks[playbackIndex] = PlayCore(player, cueName, num * volume, startTime);
			return playbacks[playbackIndex];
		}

		public void PlayOneShotForVirtualLive(string cueName, float startTime = 0f)
		{
			PlayCoreSimple(vrPlayer, cueName, startTime);
		}

		public global::CriWare.CriAtomExPlayback PlayForVirtualLive(string cueName, float volume = 1f, float startTime = 0f)
		{
			int playbackIndex = GetPlaybackIndex();
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = vrPlayer;
			playbacks[playbackIndex] = PlayCore(player, cueName, num * volume, startTime);
			return playbacks[playbackIndex];
		}

		public global::CriWare.CriAtomExPlayback PlayForVirtualLiveLoop(string cueName, float fadeOutTime = 0f, float volume = 1f, float startTime = 0f)
		{
			int playbackIndex = GetPlaybackIndex();
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = vrLoopPlayer;
			playbacks[playbackIndex] = PlayCoreFade(player, cueName, fadeOutTime, 0f, num * volume, startTime);
			return playbacks[playbackIndex];
		}

		public void StopForVirtualLiveLoop(float fadeOutTime = 0f)
		{
			StopCoreFade(vrLoopPlayer, fadeOutTime);
		}

		public void SetVirtualLivePlayerVolume(float volume)
		{
			vrPlayer.SetVolume(volume);
			vrLoopPlayer.SetVolume(volume);
		}

		public bool IsFadingVirtualLiveLoop()
		{
			return vrLoopPlayer.IsFading();
		}

		public global::CriWare.CriAtomExPlayback PlayForVirtualLive3D(string cueName, global::UnityEngine.Vector3 position, global::CriWare.CriAtomEx3dListener listener, float volume = 1f, float startTime = 0f)
		{
			global::CriWare.CriAtomExPlayer player3D = GetPlayer3D();
			global::CriWare.CriAtomEx3dSource criAtomEx3dSource = new global::CriWare.CriAtomEx3dSource();
			criAtomEx3dSource.SetPosition(position.x, position.y, position.z);
			criAtomEx3dSource.Update();
			player3D.SetPanType(global::CriWare.CriAtomEx.PanType.Pos3d);
			player3D.Set3dSource(criAtomEx3dSource);
			player3D.Set3dListener(listener);
			int playbackIndex = GetPlaybackIndex();
			float num = playerVolume;
			playbacks[playbackIndex] = PlayCore(player3D, cueName, num * volume, startTime);
			return playbacks[playbackIndex];
		}

		public (global::CriWare.CriAtomExPlayback, global::System.Action) PlayForMysekai3D(string cueName, global::UnityEngine.Vector3 position, global::CriWare.CriAtomEx3dListener listener, float volume = 1f, float startTime = 0f)
		{
			global::CriWare.CriAtomExPlayer player = GetPlayer3D();
			global::CriWare.CriAtomEx3dSource source = new global::CriWare.CriAtomEx3dSource();
			source.SetPosition(position.x, position.y, position.z);
			source.Update();
			player.SetPanType(global::CriWare.CriAtomEx.PanType.Pos3d);
			player.Set3dSource(source);
			player.Set3dListener(listener);
			int playbackIndex = GetPlaybackIndex();
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player2 = player;
			playbacks[playbackIndex] = PlayCore(player2, cueName, num * volume, startTime);
			global::CriWare.CriAtomExPlayback item = playbacks[playbackIndex];
			global::System.Action item2 = CallBack;
			(global::CriWare.CriAtomExPlayback, global::System.Action) tuple = default;
			return (item, item2);
			void CallBack()
			{
				player.ResetParameters();
				player.Stop();
				source.Dispose();
				player.Set3dSource(null);
			}
		}

		public void UpdateVirtualLiveAisac(string controlName, float value)
		{
			vrPlayer.SetAisacControl(controlName, value);
			vrPlayer.UpdateAll();
			vrLoopPlayer.SetAisacControl(controlName, value);
			vrLoopPlayer.UpdateAll();
		}

		public void PlayOneShotForIngame(string cueName)
		{
			PlayCoreSimple(ingamePlayer, cueName);
		}

		public global::CriWare.CriAtomExPlayer PlayOneShotForIngame(string cueName, float startTime)
		{
			PlayCoreSimple(ingamePlayer, cueName, startTime);
			return ingamePlayer;
		}

		public global::CriWare.CriAtomExPlayback Play(string cueName, float volume = 1f, float startTime = 0f, int playerIndex = 1)
		{
			int playbackIndex = GetPlaybackIndex();
			global::CriWare.CriAtomExPlayer[] array = players;
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = array[playerIndex];
			playbacks[playbackIndex] = PlayCore(player, cueName, num * volume, startTime);
			return playbacks[playbackIndex];
		}

		public global::CriWare.CriAtomExPlayback SamplePlay(string cueName, float volume = 1f)
		{
			int playbackIndex = GetPlaybackIndex();
			global::CriWare.CriAtomExPlayer player = players[5];
			playbacks[playbackIndex] = PlayCore(player, cueName, volume, 0f);
			return playbacks[playbackIndex];
		}

		public global::CriWare.CriAtomExPlayback PlayFade(string cueName, float fadeTime = 0.25f, float volume = 1f, int playerIndex = 2)
		{
			int playbackIndex = GetPlaybackIndex();
			global::CriWare.CriAtomExPlayer[] array = players;
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = array[playerIndex];
			playbacks[playbackIndex] = PlayCoreFade(player, cueName, fadeTime, num * volume, 0f);
			return playbacks[playbackIndex];
		}

		public void AttachFader(int playerIndex = 2)
		{
			players[playerIndex].AttachFader();
		}

		public void FadeVolume(float fadeTime = 0.25f, float volume = 1f)
		{
			seVolumeTweener.SafeKill(callOnComplete: false);
			seVolumeTweener = global::DG.Tweening.DOTween.To(() => FadePlayerVolume, (float vol) =>
			{
				FadePlayerVolume = vol;
			}, volume, fadeTime);
		}

		public global::CriWare.CriAtomExPlayback PlayFadeOneShot(string cueName, float fadeTime = 0.25f, float volume = 1f)
		{
			int playbackIndex = GetPlaybackIndex();
			global::CriWare.CriAtomExPlayer[] array = players;
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = array[2];
			playbacks[playbackIndex] = PlayCoreFadeOneShot(player, cueName, fadeTime, num * volume, 0f);
			return playbacks[playbackIndex];
		}

		public void StopFade(float fadeTime = 0.25f)
		{
			int playbackIndex = GetPlaybackIndex();
			StopCoreFade(players[2], fadeTime);
		}

		public void PlayOneShot(string cueName, int priority = 0)
		{
			PlayCoreSimple(players[1], cueName, priority);
		}

		public void StopAll()
		{
			global::CriWare.CriAtomExPlayback[] array = playbacks;
			long num = 0L;
			while (true)
			{
				int num2 = array.Length;
				if (num >= num2)
				{
					break;
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)num].GetStatus() != global::CriWare.CriAtomExPlayback.Status.Removed)
				{
					global::CriWare.CriAtomExPlayback[] array2 = playbacks;
					if ((uint)num >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num].Stop();
				}
				array = playbacks;
				num++;
			}
			global::CriWare.CriAtomExPlayer[] array3 = players;
			int num3 = 4;
			long num4 = 4L;
			while (true)
			{
				int num5 = array3.Length;
				if (num3 + -4 >= num5)
				{
					return;
				}
				if ((uint)(num3 + -4) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array3[(nint)(num4 + -4L)].GetStatus() != global::CriWare.CriAtomExPlayer.Status.Stop)
				{
					global::CriWare.CriAtomExPlayer[] array4 = players;
					if ((uint)(num3 + -4) >= (uint)array4.Length)
					{
						break;
					}
					array4[(nint)(num4 + -4L)].Stop();
				}
				array3 = players;
				num3++;
				num4++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void PauseIngame()
		{
			ingamePlayer.Pause();
		}

		public void ResumeIngame()
		{
			ingamePlayer.Resume(global::CriWare.CriAtomEx.ResumeMode.AllPlayback);
		}

		public void ResumePreparedPlaybackIngame()
		{
			ingamePlayer.Resume(global::CriWare.CriAtomEx.ResumeMode.AllPlayback);
		}

		public void PauseVirtualLive()
		{
			vrPlayer.Pause();
		}

		public void ResumeVirtualLive()
		{
			vrPlayer.Resume(global::CriWare.CriAtomEx.ResumeMode.PausedPlayback);
		}

		public void Pause()
		{
			players[2].Pause();
		}

		public void SetVolumeForSpecificPlayerIndex(global::CriWare.CriAtomExPlayback playback, int playerIndex, float value)
		{
			players[playerIndex].SetVolume(value);
			players[playerIndex].Update(playback);
		}

		public void Resume()
		{
			players[2].Resume(global::CriWare.CriAtomEx.ResumeMode.PausedPlayback);
		}

		public global::CriWare.CriAtomExPlayer GetPlayer3D()
		{
			int num = player3dIndexNext + 1;
			num -= ((int)(((long)((ulong)(num * 715827883L) >> 33 << 33) >> 33) & 0xFFFFFFFFL) + (int)((ulong)(num * 715827883L) >> 63)) * 12;
			global::CriWare.CriAtomExPlayer[] array = players;
			player3dIndexNext = num;
			if ((uint)(num + 6) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::CriWare.CriAtomExPlayer criAtomExPlayer = array[(nint)(((num & 0x1FFFFFFFFFFFFFFFL) + 6L) & 0x1FFFFFFFFFFFFFFFL)];
			if (criAtomExPlayer.GetStatus() == global::CriWare.CriAtomExPlayer.Status.Playing)
			{
				int num2 = 11;
				while (true)
				{
					int num3 = player3dIndexNext + 1;
					num3 -= ((int)(((long)((ulong)(num3 * 715827883L) >> 33 << 33) >> 33) & 0xFFFFFFFFL) + (int)((ulong)(num3 * 715827883L) >> 63)) * 12;
					global::CriWare.CriAtomExPlayer[] array2 = players;
					player3dIndexNext = num3;
					if ((uint)(num3 + 6) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					criAtomExPlayer = array2[(nint)(((num3 & 0x1FFFFFFFFFFFFFFFL) + 6L) & 0x1FFFFFFFFFFFFFFFL)];
					if (criAtomExPlayer.GetStatus() != global::CriWare.CriAtomExPlayer.Status.Playing)
					{
						return criAtomExPlayer;
					}
					if (num2 == 0)
					{
						break;
					}
					num2 += -1;
				}
				return criAtomExPlayer;
			}
			return criAtomExPlayer;
		}

		public void Cleanup3DPlayers()
		{
			long num = 10L;
			while (true)
			{
				global::CriWare.CriAtomExPlayer criAtomExPlayer = players[(nint)(num + -4L)];
				criAtomExPlayer.Set3dSource(null);
				criAtomExPlayer.Set3dListener(null);
				if (num + 1L == 22L)
				{
					break;
				}
				num++;
			}
		}

		public void UpdateMysekaiAisac(string controlName, float value)
		{
			players[1].SetAisacControl(controlName, value);
			players[1].UpdateAll();
		}
	}
}
