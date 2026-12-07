using System;
using CP;
using CP.CRI;
using CriWare;

namespace Sekai
{
	public class VoicePlayer : CriPlayer
	{
		private const int OUTGAME_PLAYER_SIZE = 4;

		private const int INGAME_PLAYER_SIZE = 1;

		private const int VR_PLAYER_SIZE = 8;

		private const int VOICE_PLAYER_SIZE = 13;

		private global::CriWare.CriAtomExPlayer ingamePlayer;

		private global::CriWare.CriAtomExOutputAnalyzer[] analyzers;

		private global::CriWare.CriAtomExPlayer[] virtualLivePlayers;

		private global::CriWare.CriAtomExOutputAnalyzer[] virtualLiveAnalyzers;

		private int virtualLivePlayerIndex;

		public VoicePlayer(SoundManager.AddPlayerHandler addPlayerCallback, int playbackPoolSize)
			: base(addPlayerCallback, typeof(VoicePlayer).ToString(), 13, playbackPoolSize)
		{
			Initialize();
		}

		public override void Initialize()
		{
			analyzers = new global::CriWare.CriAtomExOutputAnalyzer[4];
			long num = -4L;
			long num2 = 0L;
			while (true)
			{
				global::CriWare.CriAtomExOutputAnalyzer criAtomExOutputAnalyzer = new global::CriWare.CriAtomExOutputAnalyzer(new global::CriWare.CriAtomExOutputAnalyzer.Config
				{
					enableLevelmeter = true
				});
				global::CriWare.CriAtomExPlayer[] array = players;
				if ((uint)(num + 4L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool flag = criAtomExOutputAnalyzer.AttachExPlayer(array[(nint)num2]);
				global::CriWare.CriAtomExOutputAnalyzer[] array2 = analyzers;
				object obj = criAtomExOutputAnalyzer;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					break;
				}
				if ((uint)(num + 4L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2] = criAtomExOutputAnalyzer;
				global::CriWare.CriAtomExPlayer[] array3 = players;
				if ((uint)(num + 4L) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[(nint)num2].SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
				if ((ulong)num < ulong.MaxValue)
				{
					num++;
					num2++;
					continue;
				}
				virtualLiveAnalyzers = new global::CriWare.CriAtomExOutputAnalyzer[8];
				virtualLivePlayers = new global::CriWare.CriAtomExPlayer[8];
				long num3 = 0L;
				while (true)
				{
					global::CriWare.CriAtomExOutputAnalyzer criAtomExOutputAnalyzer2 = new global::CriWare.CriAtomExOutputAnalyzer(new global::CriWare.CriAtomExOutputAnalyzer.Config
					{
						enableLevelmeter = true
					});
					global::CriWare.CriAtomExPlayer[] array4 = players;
					if ((uint)(num3 + 4L) >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag2 = criAtomExOutputAnalyzer2.AttachExPlayer(array4[(nint)(num3 + 4L)]);
					global::CriWare.CriAtomExPlayer[] array5 = players;
					if ((uint)(num3 + 4L) >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::CriWare.CriAtomExPlayer[] array6 = virtualLivePlayers;
					if (array6 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::CriWare.CriAtomExPlayer criAtomExPlayer = array5[(nint)(num3 + 4L)];
					if (criAtomExPlayer != null)
					{
						object obj2 = criAtomExPlayer;
						if (((!array6.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array6[(nint)num3] = criAtomExPlayer;
					global::CriWare.CriAtomExOutputAnalyzer[] array7 = virtualLiveAnalyzers;
					object obj3 = criAtomExOutputAnalyzer2;
					if (((!array7.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array7[(nint)num3] = criAtomExOutputAnalyzer2;
					virtualLivePlayers[(nint)num3].SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
					if (num3 * 8L + 72L == 128L)
					{
						break;
					}
					num3++;
				}
				ingamePlayer = players[12];
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public global::CriWare.CriAtomExPlayback Play(string cueName, float volume = 1f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			int playbackIndex = GetPlaybackIndex();
			int playerIndex = GetPlayerIndex();
			global::CriWare.CriAtomExPlayer[] array = players;
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = array[playerIndex];
			playbacks[playbackIndex] = PlayCore(player, cueName, num * volume, 0f);
			global::CP.SystemUtility.SafeCallback(onPlay, analyzers[playerIndex]);
			return playbacks[playbackIndex];
		}

		public global::CriWare.CriAtomExPlayback PlayFixedVolume(string cueName, float volume = 1f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			int playbackIndex = GetPlaybackIndex();
			int playerIndex = GetPlayerIndex();
			global::CriWare.CriAtomExPlayer player = players[playerIndex];
			playbacks[playbackIndex] = PlayCore(player, cueName, volume, 0f);
			global::CP.SystemUtility.SafeCallback(onPlay, analyzers[playerIndex]);
			return playbacks[playbackIndex];
		}

		public (global::CriWare.CriAtomExPlayback, int) PlayTuple(string cueName, float volume = 1f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			int playbackIndex = GetPlaybackIndex();
			int playerIndex = GetPlayerIndex();
			global::CriWare.CriAtomExPlayer[] array = players;
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = array[playerIndex];
			playbacks[playbackIndex] = PlayCore(player, cueName, num * volume, 0f);
			global::CP.SystemUtility.SafeCallback(onPlay, analyzers[playerIndex]);
			global::CriWare.CriAtomExPlayback item = playbacks[playbackIndex];
			(global::CriWare.CriAtomExPlayback, int) tuple = default;
			return (item, playerIndex);
		}

		public void PlayOneShotForIngame(string cueName)
		{
			PlayCoreSimple(ingamePlayer, cueName);
		}

		public global::CriWare.CriAtomExPlayback PlayForVirtualLive(string cueName, float volume = 1f, float startTime = 0f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			int playbackIndex = GetPlaybackIndex();
			int vRPlayerIndex = GetVRPlayerIndex();
			global::CriWare.CriAtomExPlayer player = virtualLivePlayers[vRPlayerIndex];
			playbacks[playbackIndex] = PlayCore(player, cueName, volume, startTime);
			global::CP.SystemUtility.SafeCallback(onPlay, virtualLiveAnalyzers[vRPlayerIndex]);
			return playbacks[playbackIndex];
		}

		public global::CriWare.CriAtomExPlayback PlayForMysekai(string cueName, float volume = 1f, float startTime = 0f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			int playbackIndex = GetPlaybackIndex();
			int playerIndex = GetPlayerIndex();
			global::CriWare.CriAtomExPlayer[] array = players;
			float num = playerVolume;
			global::CriWare.CriAtomExPlayer player = array[playerIndex];
			playbacks[playbackIndex] = PlayCore(player, cueName, num * volume, startTime);
			global::CP.SystemUtility.SafeCallback(onPlay, analyzers[playerIndex]);
			return playbacks[playbackIndex];
		}

		public void StopAll(bool requreCallback = false)
		{
			global::CriWare.CriAtomExPlayback[] array = playbacks;
			long num = 0L;
			while (true)
			{
				int num2 = array.Length;
				if (num >= num2)
				{
					return;
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)num].GetStatus() != global::CriWare.CriAtomExPlayback.Status.Removed)
				{
					SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					global::CriWare.CriAtomExPlayback[] array2 = playbacks;
					if ((uint)num >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::CP.CRI.PlaybackManager playbackManager = instance.playbackManager;
					if (playbackManager is null)
					{
						break;
					}
					bool flag = playbackManager.Stop(((global::CriWare.CriAtomExPlayback)array2[(nint)num]).id, requreCallback);
				}
				array = playbacks;
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		public override int GetPlayerIndex()
		{
			int num = playerIndexNext;
			global::CriWare.CriAtomExPlayer[] array = players;
			playerIndexNext = num + 1 - (int)((uint)((num + 1 >= 0) ? (num + 1) : (num + 4)) >> 2 << 2);
			if (array[num + 1 - (int)((uint)((num + 1 >= 0) ? (num + 1) : (num + 4)) >> 2 << 2)].GetStatus() == global::CriWare.CriAtomExPlayer.Status.Playing)
			{
				global::CriWare.CriAtomExPlayer[] array2 = players;
				int num2 = -1;
				while (num2 + 1 < array2.Length)
				{
					int num3 = playerIndexNext;
					playerIndexNext = num3 + 1 - (int)((uint)((num3 + 1 >= 0) ? (num3 + 1) : (num3 + 4)) >> 2 << 2);
					if (array2[num3 + 1 - (int)((uint)((num3 + 1 >= 0) ? (num3 + 1) : (num3 + 4)) >> 2 << 2)].GetStatus() != global::CriWare.CriAtomExPlayer.Status.Playing)
					{
						return playerIndexNext;
					}
					array2 = players;
					num2++;
				}
				object[] array3 = new object[1];
				string name = GetType().Name;
				if (name != null)
				{
					array3[0] = name;
					global::CP.LogUtility.LogError("player is overflow {0}", array3);
				}
				else
				{
					array3[0] = name;
					global::CP.LogUtility.LogError("player is overflow {0}", array3);
				}
			}
			return playerIndexNext;
		}

		private int GetVRPlayerIndex()
		{
			global::CriWare.CriAtomExPlayer[] array = players;
			int num = -1;
			while (num + 1 < array.Length)
			{
				int num2 = virtualLivePlayerIndex;
				global::CriWare.CriAtomExPlayer[] array2 = virtualLivePlayers;
				virtualLivePlayerIndex = num2 + 1 - (int)((uint)((num2 + 1 >= 0) ? (num2 + 1) : (num2 + 8)) >> 3 << 3);
				if (array2[num2 + 1 - (int)((uint)((num2 + 1 >= 0) ? (num2 + 1) : (num2 + 8)) >> 3 << 3)].GetStatus() == global::CriWare.CriAtomExPlayer.Status.Playing)
				{
					array = players;
					num++;
					continue;
				}
				return virtualLivePlayerIndex;
			}
			global::CP.LogUtility.LogError("player is overflow {0}", GetType().Name);
			int num3 = virtualLivePlayerIndex;
			virtualLivePlayerIndex = num3 + 1;
			return num3 + 1;
		}

		public override void Destroy()
		{
			global::CriWare.CriAtomExOutputAnalyzer[] array = analyzers;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2].DetachExPlayer();
				global::CriWare.CriAtomExOutputAnalyzer[] array2 = analyzers;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2].Dispose();
				global::CriWare.CriAtomExOutputAnalyzer[] array3 = analyzers;
				if ((uint)num >= (uint)array3.Length)
				{
					break;
				}
				array3[(nint)num2] = null;
				array = analyzers;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
