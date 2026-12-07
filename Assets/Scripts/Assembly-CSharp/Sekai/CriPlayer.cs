using System;
using CP;
using CP.CRI;
using CriWare;

namespace Sekai
{
	public class CriPlayer : global::CP.CRI.CriCorePlayer
	{
		protected float playerVolume;

		protected int playerPoolSize;

		protected int playbackPoolSize;

		protected global::CriWare.CriAtomExPlayer[] players;

		protected global::CriWare.CriAtomExPlayback[] playbacks;

		private string playerPrefixName;

		protected internal int playerIndexNext;

		protected internal int playbackIndexNext;

		public float Volume { get; set; }

		public float PlayerVolume => playerVolume;

		public CriPlayer(SoundManager.AddPlayerHandler addPlayerCallback, string playerPrefixName, int playerPoolSize, int playbackPoolSize)
		{
			this.playerPoolSize = playerPoolSize;
			this.playbackPoolSize = playbackPoolSize;
			this.playerPrefixName = playerPrefixName;
			CreatePlayer(addPlayerCallback, playerPrefixName);
			playbacks = new global::CriWare.CriAtomExPlayback[playbackPoolSize];
			if (playbackPoolSize < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				playbacks[(nint)num] = default;
				if ((uint)playbackPoolSize == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		protected virtual void CreatePlayer(SoundManager.AddPlayerHandler addPlayerCallback, string playerPrefixName)
		{
			players = new global::CriWare.CriAtomExPlayer[playerPoolSize];
			if (playerPoolSize < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::CriWare.CriAtomExPlayer[] array = players;
				global::CriWare.CriAtomExPlayer criAtomExPlayer = addPlayerCallback(playerPrefixName + num, enableAudioSyncedTimer: false);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (criAtomExPlayer != null)
				{
					object obj = criAtomExPlayer;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num2] = criAtomExPlayer;
				int num3 = playerPoolSize;
				if (num + 1 >= num3)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public virtual void Initialize()
		{
		}

		public void SetVolume(float volume, float masterVolume)
		{
			int num = playerPoolSize;
			Volume = volume;
			playerVolume = volume * masterVolume;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				players[(nint)num2].SetVolume(playerVolume);
				if (num3 + 1 >= playerPoolSize)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public void UpdateAll()
		{
			if (playerPoolSize < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				players[(nint)num].UpdateAll();
				if (num2 + 1 >= playerPoolSize)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Destroy(SoundManager.DestroyPlayerHandler destroyPlayerCallback)
		{
			if (playerPoolSize >= 1)
			{
				int num = 0;
				while (true)
				{
					destroyPlayerCallback(playerPrefixName + num);
					int num2 = playerPoolSize;
					if (num + 1 >= num2)
					{
						break;
					}
					num++;
				}
				playbacks = null;
			}
			else
			{
				playbacks = null;
			}
		}

		public virtual int GetPlayerIndex()
		{
			global::CriWare.CriAtomExPlayer[] array = players;
			int num = playerIndexNext;
			int num2 = array.Length;
			int num3 = num + 1;
			int num4 = num + 1;
			int num5 = num2;
			int num6 = num4;
			playerIndexNext = num3 - num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			} * num2;
			int num7 = num + 1;
			int num8 = num + 1;
			int num9 = num2;
			int num10 = num8;
			if ((uint)(num7 - num9 switch
			{
				0 => 0, 
				-1 => -num10, 
				_ => num10 / num9, 
			} * num2) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num11 = num + 1;
			int num12 = num + 1;
			int num13 = num2;
			int num14 = num12;
			if (array[num11 - num13 switch
			{
				0 => 0, 
				-1 => -num14, 
				_ => num14 / num13, 
			} * num2].GetStatus() == global::CriWare.CriAtomExPlayer.Status.Playing)
			{
				global::CriWare.CriAtomExPlayer[] array2 = players;
				int num15 = -1;
				while (true)
				{
					int num16 = array2.Length;
					if (num15 + 1 >= num16)
					{
						break;
					}
					int num17 = playerIndexNext;
					int num18 = num17 + 1;
					int num19 = num17 + 1;
					int num20 = num16;
					int num21 = num19;
					playerIndexNext = num18 - num20 switch
					{
						0 => 0, 
						-1 => -num21, 
						_ => num21 / num20, 
					} * num16;
					int num22 = num17 + 1;
					int num23 = num17 + 1;
					int num24 = num16;
					int num25 = num23;
					if ((uint)(num22 - num24 switch
					{
						0 => 0, 
						-1 => -num25, 
						_ => num25 / num24, 
					} * num16) >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::CriWare.CriAtomExPlayer[] array3 = array2;
					int num26 = num17 + 1;
					int num27 = num17 + 1;
					int num28 = num16;
					int num29 = num27;
					if (array3[num26 - num28 switch
					{
						0 => 0, 
						-1 => -num29, 
						_ => num29 / num28, 
					} * num16].GetStatus() != global::CriWare.CriAtomExPlayer.Status.Playing)
					{
						return playerIndexNext;
					}
					array2 = players;
					num15++;
				}
				object[] array4 = new object[1];
				string name = GetType().Name;
				if (name != null)
				{
					array4[0] = name;
					global::CP.LogUtility.LogError("player is overflow {0}", array4);
				}
				else
				{
					array4[0] = name;
					global::CP.LogUtility.LogError("player is overflow {0}", array4);
				}
			}
			return playerIndexNext;
		}

		public global::CriWare.CriAtomExPlayer GetPlayer(int index)
		{
			return players[index];
		}

		public int GetPlaybackIndex()
		{
			global::CriWare.CriAtomExPlayback[] array = playbacks;
			int num = playbackIndexNext;
			int num2 = array.Length;
			int num3 = num + 1;
			int num4 = num + 1;
			int num5 = num2;
			int num6 = num4;
			playbackIndexNext = num3 - num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			} * num2;
			int num7 = num + 1;
			int num8 = num + 1;
			int num9 = num2;
			int num10 = num8;
			if ((uint)(num7 - num9 switch
			{
				0 => 0, 
				-1 => -num10, 
				_ => num10 / num9, 
			} * num2) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num11 = num + 1;
			int num12 = num + 1;
			int num13 = num2;
			int num14 = num12;
			if (((global::CriWare.CriAtomExPlayback)array[num11 - num13 switch
			{
				0 => 0, 
				-1 => -num14, 
				_ => num14 / num13, 
			} * num2]).GetStatus() != global::CriWare.CriAtomExPlayback.Status.Removed)
			{
				global::CriWare.CriAtomExPlayback[] array2 = playbacks;
				int num15 = -1;
				while (true)
				{
					int num16 = array2.Length;
					if (num15 + 1 >= num16)
					{
						break;
					}
					int num17 = playbackIndexNext;
					int num18 = num17 + 1;
					int num19 = num17 + 1;
					int num20 = num16;
					int num21 = num19;
					playbackIndexNext = num18 - num20 switch
					{
						0 => 0, 
						-1 => -num21, 
						_ => num21 / num20, 
					} * num16;
					int num22 = num17 + 1;
					int num23 = num17 + 1;
					int num24 = num16;
					int num25 = num23;
					if ((uint)(num22 - num24 switch
					{
						0 => 0, 
						-1 => -num25, 
						_ => num25 / num24, 
					} * num16) >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::CriWare.CriAtomExPlayback[] array3 = array2;
					int num26 = num17 + 1;
					int num27 = num17 + 1;
					int num28 = num16;
					int num29 = num27;
					if (((global::CriWare.CriAtomExPlayback)array3[num26 - num28 switch
					{
						0 => 0, 
						-1 => -num29, 
						_ => num29 / num28, 
					} * num16]).GetStatus() == global::CriWare.CriAtomExPlayback.Status.Removed)
					{
						return playbackIndexNext;
					}
					array2 = playbacks;
					num15++;
				}
				object[] array4 = new object[1];
				string name = GetType().Name;
				if (name != null)
				{
					array4[0] = name;
					global::CP.LogUtility.LogError("playback is overflow {0}", array4);
				}
				else
				{
					array4[0] = name;
					global::CP.LogUtility.LogError("playback is overflow {0}", array4);
				}
			}
			return playbackIndexNext;
		}

		public virtual void Destroy()
		{
		}
	}
}
