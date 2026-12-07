using System;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public class OutGameBGMController
	{
		public enum Status
		{
			None,
			Ready,
			Loading
		}

		public class BgmData
		{
			public string AssetBundleName { get; set; }

			public string BGMFileName { get; set; }
		}

		private const int POOL_MAX = 3;

		private string[] soundBundles;

		private int nextIndex;

		private int currentIndex;

		private int prevIndex;

		private BgmData reserveData;

		private Status status;

		public float FadeTime { get; set; }

		public float LoopFadeTime { get; set; }

		public bool IsLoading => status == Status.Loading;

		public bool IsPaused => global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsPausedBGM;

		public OutGameBGMController(int poolMax = 3)
		{
			soundBundles = new string[poolMax];
			reserveData = null;
			status = Status.None;
			FadeTime = 0.25f;
			LoopFadeTime = 1f;
			Initialize();
		}

		private void Initialize()
		{
			ClearSoundBundles();
			int num = soundBundles.Length;
			currentIndex = 0;
			prevIndex = num + -1;
			uint num2 = 1u;
			int num3 = 1;
			int num4 = num;
			int num5 = num3;
			nextIndex = (int)num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * num;
			status = Status.Ready;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopLoadSound();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnlockWorkingNameForce();
		}

		public void LoadAndPlayAsync(string assetBundleName, string bgmName, bool isFadeLoop = true, float startTime = 0f, int priority = 0)
		{
			if (status == Status.Loading)
			{
				reserveData = new BgmData();
				reserveData.AssetBundleName = assetBundleName;
				reserveData.BGMFileName = bgmName;
				return;
			}
			reserveData = null;
			if (Exists(assetBundleName))
			{
				PlayBGM(bgmName, isFadeLoop, startTime, priority);
				return;
			}
			string text = soundBundles[prevIndex];
			if (!string.IsNullOrEmpty(text))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(text);
				soundBundles[prevIndex] = string.Empty;
			}
			int num = nextIndex;
			int num2 = currentIndex;
			string[] array = soundBundles;
			currentIndex = num;
			prevIndex = num2;
			int num3 = array.Length;
			status = Status.Loading;
			int num4 = num + 1;
			int num5 = num + 1;
			int num6 = num3;
			int num7 = num5;
			nextIndex = num4 - num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			} * num3;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleAsync(assetBundleName, (bool isSucccess) =>
			{
				if (isSucccess)
				{
					PlayBGM(bgmName, isFadeLoop, startTime, priority);
					OutGameBGMController outGameBGMController = this;
					outGameBGMController.soundBundles[outGameBGMController.currentIndex] = assetBundleName;
				}
				OutGameBGMController outGameBGMController2 = this;
				BgmData bgmData = outGameBGMController2.reserveData;
				outGameBGMController2.status = Status.Ready;
				if (bgmData != null)
				{
					outGameBGMController2.LoadAndPlayAsync(bgmData.AssetBundleName, bgmData.BGMFileName, isFadeLoop, startTime);
				}
			}, unloadAssetLoader: false);
		}

		public void LoadAndPlay(string assetBundleName, string bgmName, bool isFadeLoop = true, int priority = 0)
		{
			string text = assetBundleName;
			string text2 = bgmName;
			float startTime = priority;
			while (status != Status.Loading)
			{
				reserveData = null;
				if (!Exists(text))
				{
					string text3 = soundBundles[prevIndex];
					if (!string.IsNullOrEmpty(text3))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(text3);
						soundBundles[prevIndex] = string.Empty;
					}
					int num = nextIndex;
					int num2 = currentIndex;
					string[] array = soundBundles;
					currentIndex = num;
					prevIndex = num2;
					int num3 = array.Length;
					status = Status.Loading;
					int num4 = num + 1;
					int num5 = num + 1;
					int num6 = num3;
					int num7 = num5;
					nextIndex = num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} * num3;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(text) || global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(text, unloadAssetLoader: false))
					{
						PlayBGM(text2, isFadeLoop, startTime);
						soundBundles[currentIndex] = text;
					}
					BgmData bgmData = reserveData;
					status = Status.Ready;
					if (bgmData == null)
					{
						return;
					}
					text = bgmData.AssetBundleName;
					text2 = bgmData.BGMFileName;
					startTime = 0f;
					continue;
				}
				PlayBGM(text2, isFadeLoop, startTime);
				return;
			}
			reserveData = new BgmData();
			reserveData.AssetBundleName = text;
			reserveData.BGMFileName = text2;
		}

		private void PlayBGM(string bgmName, bool isFadeLoop, float startTime = 0f, int priority = 0)
		{
			SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			if (isFadeLoop)
			{
				instance.PlayBGMFadeLoop(crossFadeTime: FadeTime, cueName: bgmName, loopFadeTime: LoopFadeTime, isSameBGMRewind: false, callback: null, startTime: startTime);
				return;
			}
			instance.PlayBGM(bgmName, FadeTime, isSameBGMRewind: false, null, startTime, priority);
		}

		public void PauseBGM()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Pause();
		}

		public void ResumeBGM()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Resume();
		}

		public void UnloadAll()
		{
			string[] array = soundBundles;
			long num = 4L;
			while (num + -4L < array.Length)
			{
				if (!string.IsNullOrEmpty(array[(nint)(num + -4L)]))
				{
					SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					string[] array2 = soundBundles;
					if ((uint)(num + -4L) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					instance.UnloadSoundBundle(array2[(nint)(num + -4L)]);
				}
				array = soundBundles;
				num++;
			}
			Initialize();
		}

		public void UnloadAll(string ignoreBundleName)
		{
			string[] array = soundBundles;
			long num = 4L;
			int num2 = 4;
			long num3 = 0L;
			while (true)
			{
				if (num + -4L >= array.Length)
				{
					return;
				}
				if (!string.IsNullOrEmpty(array[(nint)(num + -4L)]))
				{
					if (soundBundles[(nint)(num + -4L)] == ignoreBundleName)
					{
						int num4 = currentIndex;
						string[] array2 = soundBundles;
						currentIndex = num2 + -4;
						prevIndex = num4;
						int num5 = array2.Length;
						int num6 = num2 + -3;
						int num7 = num2 + -3;
						int num8 = num5;
						int num9 = num7;
						nextIndex = num6 - num8 switch
						{
							0 => 0, 
							-1 => -num9, 
							_ => num9 / num8, 
						} * num5;
					}
					else
					{
						SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
						string[] array3 = soundBundles;
						if ((uint)(num + -4L) >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (instance is null)
						{
							throw new global::System.NullReferenceException();
						}
						instance.UnloadSoundBundle(array3[(nint)(num + -4L)]);
						string[] array4 = soundBundles;
						if ((uint)(num + -4L) >= (uint)array4.Length)
						{
							break;
						}
						array4[(nint)num3] = string.Empty;
					}
				}
				array = soundBundles;
				num++;
				num2++;
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void ClearSoundBundles()
		{
			string[] array = soundBundles;
			for (long num = 0L; num < array.Length; num++)
			{
				array[(nint)num] = string.Empty;
				array = soundBundles;
			}
		}

		private bool Exists(string assetBundleName)
		{
			string[] array = soundBundles;
			long num = 0L;
			int num2;
			while (true)
			{
				num2 = array.Length;
				if (num >= num2)
				{
					break;
				}
				if (!(array[(nint)num] != assetBundleName))
				{
					return num < num2;
				}
				array = soundBundles;
				num++;
			}
			return num < num2;
		}

		private void CalcNextIndex()
		{
			string[] array = soundBundles;
			int num = currentIndex;
			int num2 = array.Length;
			int num3 = num + 1;
			int num4 = num + 1;
			int num5 = num2;
			int num6 = num4;
			nextIndex = num3 - num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			} * num2;
		}

		public string GetCurrentBGMAssetBundleName()
		{
			if (!soundBundles.IsNullOrEmpty())
			{
				string[] array = soundBundles;
				int num = currentIndex;
				if (num >= array.Length)
				{
					return string.Empty;
				}
				return array[num];
			}
			return string.Empty;
		}

		public bool IsPlayingBGM(string assetBundleName, string bgmName)
		{
			if (!string.IsNullOrEmpty(assetBundleName))
			{
				if (string.IsNullOrEmpty(bgmName))
				{
					return false;
				}
				if (!(global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.GetBGMName(0) == bgmName))
				{
					return false;
				}
				return GetCurrentBGMAssetBundleName() == assetBundleName;
			}
			return false;
		}
	}
}
