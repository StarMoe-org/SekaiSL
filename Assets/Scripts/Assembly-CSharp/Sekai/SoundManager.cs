using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CP;
using CP.CRI;
using CriWare;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai
{
	public class SoundManager : global::CP.CRI.CriCore<global::Sekai.SoundManager>
	{
		public delegate global::CriWare.CriAtomExPlayer AddPlayerHandler(string playerName, bool enableAudioSyncedTimer);

		public delegate void DestroyPlayerHandler(string playerName);

		public enum BundleWorkingStatus
		{
			Ready,
			Working
		}

		public class AcbDataMemoryContainer
		{
			private global::System.Runtime.InteropServices.GCHandle handle;

			public byte[] Data
			{
				get
				{
					byte[] array;
					if (!handle.IsAllocated)
					{
						array = null;
					}
					else
					{
						object target = handle.Target;
						if (target == null)
						{
							return null;
						}
						array = target as byte[];
						if (array == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					return array;
				}
			}

			public AcbDataMemoryContainer(byte[] data)
			{
				handle = global::System.Runtime.InteropServices.GCHandle.Alloc(data, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			}

			public void PinnedMemory(byte[] data)
			{
				handle = global::System.Runtime.InteropServices.GCHandle.Alloc(data, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			}

			public void Destroy()
			{
				handle.Free();
			}
		}

		private const string ACF_FILE_NAME = "ProjectSekai.acf";

		public const float BGM_CROSSFADE_BASIC_TIME = 0.25f;

		internal global::CP.CRI.PlaybackManager playbackManager;

		private AudioSyncedUnityTimer audioSyncedUnityTimer;

		private global::CriWare.CriAtomExPlayer player;

		private BGMPlayer bgmPlayer;

		private SEPlayer soundEffectPlayer;

		private VoicePlayer voicePlayer;

		private float masterVolume;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus> workingBundleLockStatusMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus>();

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.AcbDataMemoryContainer> acbBundleMemoryMap;

		private AcbDataMemoryContainer acfMemContainer;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>> bundleNameCueSheetMap;

		private global::System.Collections.Generic.HashSet<string> unloadIgnoreList = new global::System.Collections.Generic.HashSet<string>();

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, float>> bgmAisacCurrentValue = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, float>>();

		private global::System.Collections.IEnumerator loadSoundCoroutine;

		public global::System.Collections.Generic.Dictionary<int, string> AreaAmbientCueName;

		public const string GayaCueName = "SE_GAYA_NORMAL";

		public const string CheerCueName = "SE_GAYA_CHEER";

		public const string GayaAisacKey = "GAYA_Normal";

		public const string CheerAisacKey = "GAYA_Cheer";

		public const string GayaNormalBuzzAisacKey = "GAYA_Normal_Buzz";

		public const string GayaNormalClapAisacKey = "GAYA_Normal_Clap";

		public const string GayaCheerBuzzAisacKey = "GAYA_Cheer_Buzz";

		public const string GayaCheerClapAisacKey = "GAYA_Cheer_Clap";

		public global::System.Collections.Generic.Dictionary<global::Sekai.AisacKey, string> AisacKeyStrings = new global::System.Collections.Generic.Dictionary<global::Sekai.AisacKey, string>
		{
			{
				AisacKey.gaya_normal,
				"GAYA_Normal"
			},
			{
				AisacKey.gaya_cheer,
				"GAYA_Cheer"
			},
			{
				AisacKey.gaya_normal_buzz,
				"GAYA_Normal_Buzz"
			},
			{
				AisacKey.gaya_normal_clap,
				"GAYA_Normal_Clap"
			},
			{
				AisacKey.gaya_cheer_buzz,
				"GAYA_Cheer_Buzz"
			},
			{
				AisacKey.gaya_cheer_clap,
				"GAYA_Cheer_Clap"
			}
		};

		private global::System.Collections.Generic.Dictionary<string, string> _convertSeTable = new global::System.Collections.Generic.Dictionary<string, string>();

		private global::System.Collections.Generic.Dictionary<string, int> soundBundleRefCounter = new global::System.Collections.Generic.Dictionary<string, int>();

		public bool IsAudioSyncedUnityTimerEnabled => audioSyncedUnityTimer != null;

		public float Interval8Beat => (float)bgmPlayer.Interval8Beat * 0.001f;

		public float Interval4Beat => (float)bgmPlayer.Interval4Beat * 0.001f;

		public float Interval2Beat => (float)bgmPlayer.Interval2Beat * 0.001f;

		public float Interval1Beat => (float)bgmPlayer.Interval1Beat * 0.001f;

		public bool IsPlayingBGM => bgmPlayer.IsPlaying;

		public bool IsPausedBGM => bgmPlayer.IsPaused;

		public bool IsPlayingIngameBGM => bgmPlayer.IsPlayingIngameBGM;

		public bool IsPausedIngameBGM => bgmPlayer.IsPausedIngameBGM;

		public BGMPlayer BGMPlayer => bgmPlayer;

		public SEPlayer SoundEffectPlayer => soundEffectPlayer;

		public bool IsInitialized { get; private set; }

		public override void OnInitialize()
		{
			IsInitialized = false;
			Initialize();
		}

		private global::System.Collections.IEnumerator DelayInitialize()
		{
			while (!global::UnityEngine.Rendering.SplashScreen.isFinished)
			{
				yield return null;
			}
			Initialize();
		}

		private void Initialize()
		{
			Setup("ProjectSekai.acf");
			playbackManager = gameObject.AddComponent<global::CP.CRI.PlaybackManager>();
			acbBundleMemoryMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.AcbDataMemoryContainer>();
			bundleNameCueSheetMap = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>>();
			bgmPlayer = new BGMPlayer(AddPlayerResourcePool, 4);
			soundEffectPlayer = new SEPlayer(AddPlayerResourcePool, 32);
			voicePlayer = new VoicePlayer(AddPlayerResourcePool, 8);
			bgmPlayer.SetReferenceQueSheetDictionary(cueSheetDictionary);
			bgmPlayer.CoroutineExecutor = this;
			soundEffectPlayer.SetReferenceQueSheetDictionary(cueSheetDictionary);
			voicePlayer.SetReferenceQueSheetDictionary(cueSheetDictionary);
			SetupVolume(1f, 1f, 1f, 1f);
			player = new global::CriWare.CriAtomExPlayer(enableAudioSyncedTimer: false);
			AddPlayer(category: string.Empty, player: player);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Load("MenuCommon_Built_in", "MenuCommon_Built_in.acb");
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Load("se_area_ambient_real", "se_area_ambient_real.acb");
			AreaAmbientCueName = new global::System.Collections.Generic.Dictionary<int, string>();
			AreaAmbientCueName.Add(1, "SE_AREA_AMBIENT_001");
			AreaAmbientCueName.Add(2, "SE_AREA_AMBIENT_002");
			AreaAmbientCueName.Add(13, "SE_AREA_AMBIENT_003");
			IsInitialized = true;
		}

		public void SetSeConvertTable(global::System.Collections.Generic.Dictionary<string, string> convertTable)
		{
			_convertSeTable = convertTable;
		}

		public void SetupVolume(float master, float bgm, float se, float voice)
		{
			BGMPlayer bGMPlayer = bgmPlayer;
			masterVolume = master;
			bGMPlayer.SetVolume(bgm, master);
			soundEffectPlayer.SetVolume(se, master);
			voicePlayer.SetVolume(voice, master);
		}

		public void SetBGMVolume(float volume)
		{
			bgmPlayer.SetVolume(volume, masterVolume);
			bgmPlayer.UpdateAll();
		}

		public void SetIngameBGMFadeInTime(int ms)
		{
			bgmPlayer.SetIngamePlayerFadeInTime(ms);
		}

		public void StopIngameBGMWithFade(float fadeTimeSec)
		{
			bgmPlayer.StopIngamePlayerWithFade(fadeTimeSec);
		}

		public bool IsIngameBGMFading()
		{
			return bgmPlayer.IsIngamePlayerFading();
		}

		public float GetCurrentBGMVolume()
		{
			return bgmPlayer.Volume;
		}

		protected global::CriWare.CriAtomExPlayer AddPlayerResourcePool(string playerName, bool enableAudioSyncedTimer)
		{
			player = new global::CriWare.CriAtomExPlayer(enableAudioSyncedTimer);
			AddPlayer(playerName, player);
			return player;
		}

		protected void DestroyPlayerResourcePool(string playerName)
		{
			DestroyPlayer(playerName);
		}

		public override void Load(string cueSheetName, string acbFileName)
		{
			base.Load(cueSheetName, acbFileName);
		}

		public override void Unload(string cueSheetName)
		{
			base.Unload(cueSheetName);
		}

		public uint PlaySE(string cueName)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = soundEffectPlayer.Play(cueName);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public uint PlaySE(string cueName, float vol)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = soundEffectPlayer.Play(cueName, vol);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public uint PlaySE(string cueName, float volume = 1f, float startTime = 0f, int playerIndex = 1)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = soundEffectPlayer.Play(cueName, volume, startTime, playerIndex);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public uint Play3DSE(string cueName, global::CriWare.CriAtomEx3dListener listener, global::UnityEngine.Vector3 position, float volume = 1f, float startTime = 0f)
		{
			global::CriWare.CriAtomExPlayback criAtomExPlayback = default;
			if (ExistsCueName(cueName))
			{
				(global::CriWare.CriAtomExPlayback, global::System.Action) tuple = soundEffectPlayer.PlayForMysekai3D(cueName, position, listener, volume, startTime);
				playbackManager.Add(tuple.Item1, tuple.Item2);
				(criAtomExPlayback, _) = tuple;
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					criAtomExPlayback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					criAtomExPlayback = default;
				}
			}
			return criAtomExPlayback.id;
		}

		public uint FadePlaySE(string cueName, float fadeTime, float vol = 1f)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = soundEffectPlayer.PlayFade(cueName, fadeTime, vol);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public void FadeSEVolume(float fadeTime, float vol = 1f)
		{
			soundEffectPlayer.FadeVolume(fadeTime, vol);
		}

		public uint FadePlaySEOneShot(string cueName, float fadeTime, float volume = 1f)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = soundEffectPlayer.PlayFadeOneShot(cueName, fadeTime, volume);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0}は登録されていません", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0}は登録されていません", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public void FadeStopSE(float fadeTime)
		{
			soundEffectPlayer.StopFade(fadeTime);
		}

		public void SetSoundEffectPlayerVolume(global::CriWare.CriAtomExPlayback playback, int playerIndex, float volume)
		{
			soundEffectPlayer.SetVolumeForSpecificPlayerIndex(playback, playerIndex, volume);
		}

		public uint SamplePlaySE(string cueName, float vol)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = soundEffectPlayer.SamplePlay(cueName, vol);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public uint PlayEnvironmentSE(string cueName, float fadeTime, float volume, int playerIndex = 2)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				soundEffectPlayer.AttachFader(playerIndex);
				playback = soundEffectPlayer.PlayFade(cueName, fadeTime, volume, playerIndex);
				playbackManager.Add(playback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public void StopEnvironmentSE(float fadeTime)
		{
			soundEffectPlayer.StopFade(fadeTime);
		}

		public void PlaySEOneShot(string cueName, int priority = 0)
		{
			try
			{
				if (!ExistsCueName(cueName))
				{
					object[] array = new object[1];
					if (cueName != null)
					{
						array[0] = cueName;
						global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					}
					else
					{
						array[0] = cueName;
						global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					}
				}
				string cueName2 = (_convertSeTable.ContainsKey(cueName) ? _convertSeTable[cueName] : cueName);
				soundEffectPlayer.PlayOneShot(cueName2, priority);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void StopSE(uint id)
		{
			playbackManager.Stop(id);
		}

		public void Stop(uint id, bool requireCallBack)
		{
			playbackManager.Stop(id, requireCallBack);
		}

		public global::CriWare.CriAtomExPlayback? GetPlayback(uint playBackId)
		{
			return playbackManager.Get(playBackId);
		}

		public global::System.Collections.IEnumerator DelayCall(float delayTime, global::System.Action onFinish)
		{
			yield return new global::UnityEngine.WaitForSeconds(delayTime);
			onFinish?.Invoke();
		}

		public uint PlayVoice(string cueName, float volume = 1f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null, global::System.Action onFinish = null, global::System.Action onNotFound = null)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = voicePlayer.Play(cueName, volume, onPlay);
				playbackManager.Add(playback, onFinish);
			}
			else
			{
				global::CP.LogUtility.LogError("{0} は登録されていません。", cueName);
				if (onNotFound == null)
				{
					playback = default;
				}
				else
				{
					onNotFound();
					playback = default;
				}
			}
			return playback.id;
		}

		public uint PlayVoiceFixedVolume(string cueName, float volume = 1f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null, global::System.Action onFinish = null)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = voicePlayer.PlayFixedVolume(cueName, volume, onPlay);
				playbackManager.Add(playback, onFinish);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayVoiceAsync(string cueName, float volume = 1f)
		{
			if (ExistsCueName(cueName))
			{
				(global::CriWare.CriAtomExPlayback, int) tuple = voicePlayer.PlayTuple(cueName, volume);
				int index = tuple.Item2;
				playbackManager.Add(tuple.Item1);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)(voicePlayer.GetPlayer(index).GetStatus() + -3) < 2u);
			}
			else
			{
				global::CP.LogUtility.LogError("{0} は登録されていません。", cueName);
			}
		}

		public uint PlayVoiceForVirtualLive(string cueName, float startTime, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null, global::System.Action onFinish = null)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = voicePlayer.PlayForVirtualLive(cueName, 1f, startTime, onPlay);
				playbackManager.Add(playback, onFinish);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public uint PlayVoiceForMysekai(string cueName, float startTime = 0f, float volume = 1f, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null, global::System.Action onFinish = null, global::System.Action onNotFound = null)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (ExistsCueName(cueName))
			{
				playback = voicePlayer.PlayForMysekai(cueName, volume, startTime, onPlay);
				playbackManager.Add(playback, onFinish);
			}
			else
			{
				global::CP.LogUtility.LogError("ボイスのキュー{0} は登録されていません。", cueName);
				if (onNotFound == null)
				{
					playback = default;
				}
				else
				{
					onNotFound();
					playback = default;
				}
			}
			return playback.id;
		}

		public void StopVoice(uint playbackId)
		{
			if (playbackId != 0)
			{
				playbackManager.Stop(playbackId);
			}
		}

		public BGMPlayer.ChannnelInfo GetBGMInfo()
		{
			return bgmPlayer.GetChannnelInfo(0);
		}

		public string GetCurrentBGMName()
		{
			return bgmPlayer.GetBGMName(0);
		}

		public int GetCurrentBGMStack()
		{
			return bgmPlayer.GetBGMStackCount(0);
		}

		public void ResetOutGameBGMStack()
		{
			bgmPlayer.ResetOutGameStackCount();
		}

		public void SetBGMBlockIndex(uint playbackId, int index)
		{
			playbackManager.SetBlockIndex(playbackId, index);
		}

		public void SetFirstBGMBlockIndex(int index)
		{
			bgmPlayer.SetFirstBlockIndex(0, index);
		}

		public uint PlayBGM(string cueName, float fadeTime = 0.25f, bool isSameBGMRewind = false, global::System.Action callback = null, float startTime = 0f, int priority = 0)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (!isSameBGMRewind && bgmPlayer.GetBGMName(0) == cueName)
			{
				playback = default;
			}
			else if (ExistsCueName(cueName))
			{
				playback = bgmPlayer.PlayCrossFade(0, cueName, fadeTime, startTime, priority);
				playbackManager.Add(playback, callback);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public void SetValueToBGMAISAC(string cueName, string controlName, float value)
		{
			if (ExistsCueName(cueName))
			{
				if (HasChangeBgmAisacValue(cueName, controlName, value))
				{
					bgmPlayer.SetValueToBGMAISAC(0, controlName, value);
				}
				return;
			}
			object[] array = new object[1];
			if (cueName != null)
			{
				array[0] = cueName;
				global::CP.LogUtility.LogError("{0} は登録されていません。", array);
			}
			else
			{
				array[0] = cueName;
				global::CP.LogUtility.LogError("{0} は登録されていません。", array);
			}
		}

		public void FadeValueToBGMAISAC(string cueName, string controlName, float value)
		{
			if (ExistsCueName(cueName))
			{
				int num = global::DG.Tweening.DOTween.Kill(cueName);
				string controlName2 = controlName;
				float value2 = value;
				float aisacValue = 1f;
				if (HasChangeBgmAisacValue(cueName, controlName2, value2))
				{
					global::DG.Tweening.DOTween.To(() => aisacValue - value, (float b) =>
					{
						SoundManager soundManager = this;
						aisacValue = b;
						soundManager.bgmPlayer.SetValueToBGMAISAC(0, controlName, b);
					}, value, 0.2f).SetId(cueName);
				}
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
				}
			}
		}

		private bool HasChangeBgmAisacValue(string cueName, string controlName, float value)
		{
			bool flag = bgmAisacCurrentValue.ContainsKey(cueName);
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, float>> dictionary = bgmAisacCurrentValue;
			if (flag)
			{
				bool flag2 = dictionary[cueName].ContainsKey(controlName);
				global::System.Collections.Generic.Dictionary<string, float> dictionary2 = bgmAisacCurrentValue[cueName];
				if (!flag2)
				{
					dictionary2.Add(controlName, value);
					return true;
				}
				float num = dictionary2[controlName];
				bgmAisacCurrentValue[cueName][controlName] = value;
				return value - num != 0f;
			}
			dictionary.Add(cueName, new global::System.Collections.Generic.Dictionary<string, float>());
			bgmAisacCurrentValue[cueName].Add(controlName, value);
			return true;
		}

		public uint PlayBGMFadeLoop(string cueName, float loopFadeTime = 0.5f, float crossFadeTime = 0.25f, bool isSameBGMRewind = false, global::System.Action callback = null, float startTime = 0f, int priority = 0)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (!isSameBGMRewind && bgmPlayer.GetBGMName(0) == cueName)
			{
				playback = default;
			}
			else if (ExistsCueName(cueName))
			{
				playback = bgmPlayer.PlayCrossFade(0, cueName, crossFadeTime, startTime, priority);
				playbackManager.Add(playback, callback);
				bgmPlayer.StartFadeLoop(0, loopFadeTime);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public void StartBPMHandling(int bpm)
		{
			bgmPlayer.SetupBPMEventHandler(0, bpm);
		}

		public uint PushBGM(string cueName, float fadeTime = 0.25f, bool isSameBGMRewind = false, global::System.Action callback = null, bool isFadeLoop = false, float loopFadeTime = 0.5f)
		{
			global::CriWare.CriAtomExPlayback playback;
			if (!isSameBGMRewind && bgmPlayer.GetBGMName(0) == cueName)
			{
				playback = default;
			}
			else if (ExistsCueName(cueName))
			{
				playback = bgmPlayer.PushPlay(0, cueName, fadeTime, 0f);
				playbackManager.Add(playback, callback);
				if (!isFadeLoop)
				{
					return playback.id;
				}
				bgmPlayer.StartFadeLoop(0, loopFadeTime);
			}
			else
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("{0} は登録されていません。", array);
					playback = default;
				}
			}
			return playback.id;
		}

		public uint PopBGM(float fadeTime = 0.25f, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = bgmPlayer.PopPlay(0, fadeTime);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public uint PrepareIngameBGM(string cueName, float startTime, global::System.Action callback = null, bool loop = false)
		{
			global::CriWare.CriAtomExPlayback playback = bgmPlayer.PrepareForIngame(cueName, startTime, loop);
			playbackManager.Add(playback, callback);
			audioSyncedUnityTimer = new AudioSyncedUnityTimer(playback);
			return playback.id;
		}

		public uint PlayIngameBGM(string cueName, float startTime, global::System.Action callback = null, bool loop = false)
		{
			global::CriWare.CriAtomExPlayback playback = bgmPlayer.PlayForIngame(cueName, startTime, loop);
			playbackManager.Add(playback, callback);
			audioSyncedUnityTimer = new AudioSyncedUnityTimer(playback);
			return playback.id;
		}

		public uint PlayForIngameFadeBGM(string cueName, float fadeTime, float startTime, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = bgmPlayer.PlayForIngameFade(cueName, fadeTime, startTime);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public uint PlayVRBGM(string cueName, float startTime, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = bgmPlayer.PlayForVR(cueName, startTime);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public void SetVolumeSEPlayer(float volume, float masterVolume)
		{
			soundEffectPlayer.SetVolume(volume, masterVolume);
		}

		public uint PlayIngameSE(string cueName)
		{
			global::CriWare.CriAtomExPlayback playback = soundEffectPlayer.PlayForIngame(cueName);
			playbackManager.Add(playback);
			return playback.id;
		}

		public void PlayIngameSEOneShot(string cueName)
		{
			soundEffectPlayer.PlayOneShotForIngame(cueName);
		}

		public void PlayVirtualLiveSEOneShot(string cueName, float startTime)
		{
			soundEffectPlayer.PlayOneShotForVirtualLive(cueName, startTime);
		}

		public uint PlayVirtualLiveSE(string cueName, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = soundEffectPlayer.PlayForVirtualLive(cueName);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public uint PlayVirtualLiveLoopSE(string cueName, float fadeOutTime = 0f, float startTime = 0f, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = soundEffectPlayer.PlayForVirtualLiveLoop(cueName, fadeOutTime, 1f, startTime);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public void StopVirtualLiveLoopSE(float fadeOutTime)
		{
			soundEffectPlayer.StopForVirtualLiveLoop(fadeOutTime);
		}

		public void SetVirtualLiveSeVolume(float volume)
		{
			soundEffectPlayer.SetVirtualLivePlayerVolume(volume);
		}

		public bool IsFadingVirtualLiveLoop()
		{
			return soundEffectPlayer.IsFadingVirtualLiveLoop();
		}

		public uint PlayVirtualLive3DSE(string cueName, global::UnityEngine.Vector3 position, global::CriWare.CriAtomEx3dListener listener, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = soundEffectPlayer.PlayForVirtualLive3D(cueName, position, listener);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public uint PlayVirtualLive3DBGM(string cueName, float startTime, global::UnityEngine.Vector3 position, global::CriWare.CriAtomEx3dListener listener, global::System.Action callback = null)
		{
			global::CriWare.CriAtomExPlayback playback = bgmPlayer.PlayForVirtualLive3D(cueName, startTime, listener, position);
			playbackManager.Add(playback, callback);
			return playback.id;
		}

		public bool PausePlayback(uint id)
		{
			return playbackManager.Pause(id);
		}

		public bool ResumePlayback(uint id)
		{
			return playbackManager.Resume(id);
		}

		public void CleanupVirtualLive3DPlayers()
		{
			soundEffectPlayer.Cleanup3DPlayers();
			bgmPlayer.Cleanup3DPlayer();
		}

		public void UpdateVirtualLiveAisacBgm(string controlName, float value)
		{
			bgmPlayer.UpdateVirtualLiveAisac(controlName, value);
		}

		public void UpdateVirtualLiveAisacSe(string controlName, float value)
		{
			soundEffectPlayer.UpdateVirtualLiveAisac(controlName, value);
		}

		public void UpdateMysekaiAisacSE(string controlName, float value)
		{
			soundEffectPlayer.UpdateMysekaiAisac(controlName, value);
		}

		public void PlayIngameVoiceOneShot(string cueName)
		{
			voicePlayer.PlayOneShotForIngame(cueName);
		}

		public void StopBGM(uint id)
		{
			bgmPlayer.StopFadeLoop();
			playbackManager.Stop(id);
		}

		public void StopBGM(float fadeTime)
		{
			bgmPlayer.StopFadeLoop();
			bgmPlayer.StopBgmFadeOut(0, fadeTime);
		}

		public void StopVRBGM(float fadeTime)
		{
			bgmPlayer.StopBgmFadeOutForVR(fadeTime);
		}

		public void StopAll()
		{
			bgmPlayer.StopFadeLoop();
			playbackManager.StopAll();
		}

		public void StopVoiceAll(bool requreCallback = false)
		{
			voicePlayer.StopAll(requreCallback);
		}

		public void StopSEAll()
		{
			soundEffectPlayer.StopAll();
		}

		public void StopIngame()
		{
			bgmPlayer.StopIngame();
		}

		public void PauseIngame(long time)
		{
			bgmPlayer.PauseIngame(time);
			soundEffectPlayer.PauseIngame();
		}

		public void ResumeIngame(long time)
		{
			bgmPlayer.ResumeIngame(time);
			soundEffectPlayer.ResumeIngame();
		}

		public void ResumeIngameSe()
		{
			soundEffectPlayer.ResumeIngame();
		}

		public void ResumePreparedPlaybackIngame()
		{
			bgmPlayer.ResumePreparedPlaybackIngame();
			soundEffectPlayer.ResumePreparedPlaybackIngame();
		}

		public void PauseVirtualLive()
		{
			bgmPlayer.PauseVirtualLive();
			soundEffectPlayer.PauseVirtualLive();
		}

		public void ResumeVirtualLive()
		{
			bgmPlayer.ResumeVirtualLive();
			soundEffectPlayer.ResumeVirtualLive();
		}

		public void SetAisacVolumeBGM(float value)
		{
			bgmPlayer.AisacVolume = value;
		}

		public void SetCategoryVolume(string categoryName, float volume)
		{
			global::CriWare.CriAtom.SetCategoryVolume(categoryName, volume);
		}

		public void Pause()
		{
			bgmPlayer.Pause();
			soundEffectPlayer.Pause();
		}

		public void Resume()
		{
			bgmPlayer.Resume();
			soundEffectPlayer.Resume();
		}

		public long Time(uint id = 0u)
		{
			global::CriWare.CriAtomExPlayback? criAtomExPlayback = playbackManager.Get(id);
			if (criAtomExPlayback.HasValue)
			{
				return criAtomExPlayback.Value.time;
			}
			return 0L;
		}

		public long GetTime(uint id = 0u)
		{
			global::CriWare.CriAtomExPlayback? criAtomExPlayback = playbackManager.Get(id);
			if (criAtomExPlayback.HasValue)
			{
				return criAtomExPlayback.GetValueOrDefault().GetTime();
			}
			return 0L;
		}

		public long GetTimeSyncedWithAudio(uint id = 0u)
		{
			global::CriWare.CriAtomExPlayback? criAtomExPlayback = playbackManager.Get(id);
			if (criAtomExPlayback.HasValue)
			{
				return criAtomExPlayback.GetValueOrDefault().GetTimeSyncedWithAudio();
			}
			return 0L;
		}

		public long GetAudioSyncedUnityTimer()
		{
			audioSyncedUnityTimer.Execute(UnityEngine.Time.time);
			return audioSyncedUnityTimer.PlaybackTime;
		}

		public bool TryGetAudioSyncedUnityTimer(out long playbackTime)
		{
			playbackTime = 0L;
			AudioSyncedUnityTimer audioSyncedUnityTimer = this.audioSyncedUnityTimer;
			if (audioSyncedUnityTimer != null)
			{
				audioSyncedUnityTimer.Execute(UnityEngine.Time.time);
				playbackTime = this.audioSyncedUnityTimer.PlaybackTime;
			}
			return audioSyncedUnityTimer != null;
		}

		public void SetAudioSyncedUnityTimer(uint id)
		{
			global::CriWare.CriAtomExPlayback? criAtomExPlayback = playbackManager.Get(id);
			if (criAtomExPlayback.HasValue)
			{
				audioSyncedUnityTimer = new AudioSyncedUnityTimer(criAtomExPlayback.Value);
			}
		}

		private new void OnDestroy()
		{
			bgmPlayer?.Destroy();
			soundEffectPlayer?.Destroy();
			voicePlayer?.Destroy();
		}

		public void Register1BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick1Beat += callback;
		}

		public void Unregister1BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick1Beat -= callback;
		}

		public void Register2BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick2Beat += callback;
		}

		public void Unregister2BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick2Beat -= callback;
		}

		public void Register4BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick4Beat += callback;
		}

		public void Unregister4BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick4Beat -= callback;
		}

		public void Register8BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick8Beat += callback;
		}

		public void Unregister8BeatEvent(global::System.Action callback)
		{
			bgmPlayer.OnTick8Beat -= callback;
		}

		protected override void RemoveCueSheet(string cueSheetName)
		{
			base.RemoveCueSheet(cueSheetName);
			try
			{
				if (acbBundleMemoryMap.ContainsKey(cueSheetName))
				{
					acbBundleMemoryMap[cueSheetName].Destroy();
					bool flag = acbBundleMemoryMap.Remove(cueSheetName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void LockWorkingName(string bundleName)
		{
			if (!workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				workingBundleLockStatusMap.Add(bundleName, BundleWorkingStatus.Working);
			}
		}

		private void UnlockWorkingName(string bundleName)
		{
			if (workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				workingBundleLockStatusMap.Remove(bundleName);
			}
		}

		public void UnlockWorkingNameForce()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus> dictionary = workingBundleLockStatusMap;
			if (dictionary == null)
			{
				workingBundleLockStatusMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus>();
				dictionary = workingBundleLockStatusMap;
			}
			dictionary.Clear();
		}

		public global::System.Collections.IEnumerator WaitForLoadSoundBundle(string bundleName, float timeout = 10f)
		{
			if (workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				if (!(UnityEngine.Time.deltaTime + 0f >= timeout))
				{
					yield return null;
				}
				else
				{
					global::CP.LogUtility.LogError("WaitForLoadSoundBundle Timeout:" + timeout);
				}
			}
		}

		public global::System.Collections.IEnumerator WaitForLoadSoundBundle(float timeout = 10f)
		{
			if (workingBundleLockStatusMap.Count >= 1)
			{
				if (!(UnityEngine.Time.deltaTime + 0f >= timeout))
				{
					yield return null;
				}
				else
				{
					global::CP.LogUtility.LogError("WaitForLoadSoundBundle Timeout:" + timeout);
				}
			}
		}

		public void LoadSoundBundleAsync(string bundleName, global::System.Action<bool> onFinished, bool unloadAssetLoader = true)
		{
			loadSoundCoroutine = LoadSoundBundleAsyncCore(bundleName, onFinished, unloadAssetLoader);
			StartCoroutine(loadSoundCoroutine);
		}

		public void StopLoadSound()
		{
			if (!global::CP.GameObjectUtility.IsNull(loadSoundCoroutine))
			{
				StopCoroutine(loadSoundCoroutine);
				loadSoundCoroutine = null;
			}
		}

		public global::System.Collections.IEnumerator LoadSoundBundleAsyncCore(string bundleName, global::System.Action<bool> onFinished = null, bool unloadAssetLoader = true)
		{
			if (workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				global::CP.LogUtility.LogError("作業ロック中は処理不可:" + bundleName);
			}
			else
			{
				LockWorkingName(bundleName);
				AssetBundleLoader soundAssetLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, null);
				yield return StartCoroutine(soundAssetLoader.WaitForLoadedAssetBundle());
				AssetBundleLoader assetBundleLoader = soundAssetLoader;
				if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError("SoundManager LoadSoundBundleAsync Error:" + bundleName);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(soundAssetLoader);
				}
				else
				{
					assetBundleLoader.AB.LoadAllAssets();
					SoundBundleBuildData buildData = soundAssetLoader.LoadResource<SoundBundleBuildData>("SoundBundleBuildData");
					if (!(buildData == null))
					{
						SoundBundleBuildData soundBundleBuildData = buildData;
						bool result = true;
						if (!string.IsNullOrEmpty(soundBundleBuildData.AcfFile))
						{
							global::UnityEngine.TextAsset acf = soundAssetLoader.LoadResource<global::UnityEngine.TextAsset>(buildData.AcfFile);
							if (acf != null)
							{
								if (bgmPlayer.IsPlaying)
								{
									StopBGM(0.125f);
									yield return new global::UnityEngine.WaitForSeconds(0.125f);
								}
								acfMemContainer?.Destroy();
								global::CriWare.CriAtomEx.UnregisterAcf();
								acfMemContainer = new AcbDataMemoryContainer(acf.bytes);
								global::CriWare.CriAtomEx.RegisterAcf(acfMemContainer.Data);
							}
							else
							{
								global::CP.LogUtility.LogError("ACF loadError:" + buildData.AcfFile);
								result = false;
							}
						}
						LoadAcbFromAssetLoader(bundleName, soundAssetLoader, buildData);
						if (unloadAssetLoader)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(soundAssetLoader);
						}
						UnlockWorkingName(bundleName);
						global::CP.SystemUtility.SafeCallback(onFinished, result);
						loadSoundCoroutine = null;
						yield break;
					}
					global::CP.LogUtility.LogError("buildData not found:" + bundleName);
				}
				UnlockWorkingName(bundleName);
			}
			global::CP.SystemUtility.SafeCallback(onFinished, false);
		}

		public bool LoadSoundBundleRefCount(string bundleName, bool unloadAssetLoader = true)
		{
			if (!soundBundleRefCounter.ContainsKey(bundleName))
			{
				soundBundleRefCounter.Add(bundleName, 0);
			}
			global::System.Collections.Generic.Dictionary<string, int> dictionary = soundBundleRefCounter;
			dictionary[bundleName] += 1;
			if (bundleNameCueSheetMap.ContainsKey(bundleName))
			{
				return true;
			}
			return LoadSoundBundle(bundleName, unloadAssetLoader);
		}

		public void UnloadSoundBundleRefCount(string bundleName)
		{
			if (soundBundleRefCounter.ContainsKey(bundleName))
			{
				global::System.Collections.Generic.Dictionary<string, int> dictionary = soundBundleRefCounter;
				int num = dictionary[bundleName];
				dictionary[bundleName] = num + -1;
				if (num + -1 <= 0)
				{
					UnloadSoundBundle(bundleName);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("参照カウンタを持たない設定のAssetBundleをDisposeしようとしています");
			}
		}

		public bool LoadSoundBundle(string bundleName, bool unloadAssetLoader = true)
		{
			if (global::Sekai.SLPlayer.SLSongAudio.TryLoad(bundleName, out bool loaded))
			{
				return loaded; // SekaiSL: an own song
			}
			if (!workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				if (assetBundleLoader != null)
				{
					SoundBundleBuildData soundBundleBuildData = assetBundleLoader.LoadResource<SoundBundleBuildData>("SoundBundleBuildData");
					if (soundBundleBuildData == null)
					{
						global::CP.LogUtility.LogError("buildData not found:" + bundleName);
						return false;
					}
					if (!string.IsNullOrEmpty(soundBundleBuildData.AcfFile))
					{
						global::UnityEngine.TextAsset textAsset = assetBundleLoader.LoadResource<global::UnityEngine.TextAsset>(soundBundleBuildData.AcfFile);
						if (textAsset != null)
						{
							if (bgmPlayer.IsPlaying)
							{
								StopBGM(0f);
							}
							acfMemContainer?.Destroy();
							global::CriWare.CriAtomEx.UnregisterAcf();
							acfMemContainer = new AcbDataMemoryContainer(textAsset.bytes);
							bool flag = global::CriWare.CriAtomEx.RegisterAcf(acfMemContainer.Data);
						}
						else
						{
							global::CP.LogUtility.LogError("ACF loadError:" + soundBundleBuildData.AcfFile);
						}
					}
					LoadAcbFromAssetLoader(bundleName, assetBundleLoader, soundBundleBuildData);
					if (unloadAssetLoader)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleLoader);
						return true;
					}
					return true;
				}
				global::CP.LogUtility.LogError("SoundManager LoadSoundBundleAsync Error:" + bundleName);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose((AssetLoader)null, true);
				return false;
			}
			global::CP.LogUtility.LogError("作業ロック中は処理不可:" + bundleName);
			return false;
		}

		public SoundBundleBuildData GetSoundBundleBuildData(string bundleName)
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
			if (assetBundleLoader != null)
			{
				return assetBundleLoader.LoadResource<SoundBundleBuildData>("SoundBundleBuildData");
			}
			global::CP.LogUtility.LogError("SoundManager LoadSoundBundleAsync Error:" + bundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose((AssetLoader)null, true);
			return null;
		}

		public bool IsMuted(SoundDefine.SeCategoryType category)
		{
			return global::CriWare.CriAtomExCategory.IsMuted(category.ToString());
		}

		public float GetVolume(SoundDefine.SeCategoryType category)
		{
			return global::CriWare.CriAtomExCategory.GetVolume(category.ToString());
		}

		private void LoadAcbFromAssetLoader(string bundleName, AssetBundleLoader soundAssetLoader, SoundBundleBuildData buildData)
		{
			SoundBundleData[] acbFiles = buildData.AcbFiles;
			if (acbFiles == null || acbFiles.Length == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			SoundBundleData[] acbFiles2 = buildData.AcbFiles;
			if (acbFiles2.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SoundBundleData soundBundleData = acbFiles2[(nint)num];
					SoundBundleData.FormatType format = soundBundleData.Format;
					global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.AcbDataMemoryContainer> dictionary;
					if (format != SoundBundleData.FormatType.Split)
					{
						if (format != SoundBundleData.FormatType.Normal)
						{
							list.Add(soundBundleData.CueSheetName);
							goto IL_0505;
						}
						global::UnityEngine.TextAsset textAsset = soundAssetLoader.LoadResource<global::UnityEngine.TextAsset>(soundBundleData.AssetBundleFileName);
						if (textAsset == null)
						{
							goto IL_0505;
						}
						if (acbBundleMemoryMap.ContainsKey(soundBundleData.CueSheetName))
						{
							RemoveCueSheet(soundBundleData.CueSheetName);
						}
						AcbDataMemoryContainer value = new AcbDataMemoryContainer(textAsset.bytes);
						acbBundleMemoryMap.Add(soundBundleData.CueSheetName, value);
						dictionary = acbBundleMemoryMap;
					}
					else
					{
						global::System.Collections.Generic.List<global::UnityEngine.TextAsset> list2 = new global::System.Collections.Generic.List<global::UnityEngine.TextAsset>();
						byte[] array;
						if (soundBundleData.SpilitFileNum >= 1)
						{
							int num3 = 0;
							int num4 = 0;
							int num5;
							while (true)
							{
								global::UnityEngine.TextAsset textAsset2 = soundAssetLoader.LoadResource<global::UnityEngine.TextAsset>(string.Format(soundBundleData.AssetBundleFileName, num3 + 1));
								num5 = textAsset2.bytes.Length;
								list2.Add(textAsset2);
								if (num3 + 1 >= soundBundleData.SpilitFileNum)
								{
									break;
								}
								num3++;
								num4 += num5;
							}
							array = new byte[num4 + num5];
						}
						else
						{
							array = new byte[0];
						}
						global::System.Collections.Generic.List<global::UnityEngine.TextAsset>.Enumerator enumerator = list2.GetEnumerator();
						int num6 = 0;
						try
						{
							while (enumerator.MoveNext())
							{
								global::UnityEngine.TextAsset current = enumerator.Current;
								int num7 = current.bytes.Length;
								global::System.Array.Copy(current.bytes, 0L, array, (uint)num6, num7);
								num6 += num7;
							}
						}
						finally
						{
							enumerator.Dispose();
						}
						if (acbBundleMemoryMap.ContainsKey(soundBundleData.CueSheetName))
						{
							RemoveCueSheet(soundBundleData.CueSheetName);
						}
						AcbDataMemoryContainer value2 = new AcbDataMemoryContainer(array);
						acbBundleMemoryMap.Add(soundBundleData.CueSheetName, value2);
						int count = list2.Count;
						list2.Clear();
						dictionary = acbBundleMemoryMap;
					}
					string cueSheetName = soundBundleData.CueSheetName;
					AddCueSheet(cueSheetName, dictionary[cueSheetName].Data);
					list.Add(soundBundleData.CueSheetName);
					IL_0505:
					if (num2 + 1 >= acbFiles2.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			bool flag = bundleNameCueSheetMap.ContainsKey(bundleName);
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>> dictionary2 = bundleNameCueSheetMap;
			if (flag)
			{
				dictionary2[bundleName] = list;
			}
			else
			{
				dictionary2.Add(bundleName, list);
			}
		}

		public string[] GetCueSheetArray(string bundleName)
		{
			if (bundleNameCueSheetMap.ContainsKey(bundleName))
			{
				return bundleNameCueSheetMap[bundleName].ToArray();
			}
			return null;
		}

		public void AddUnloadIgnoreSoundBundle(string bundleName)
		{
			if (!unloadIgnoreList.Contains(bundleName))
			{
				unloadIgnoreList.Add(bundleName);
			}
		}

		public void RemoveUnloadIgnoreSoundBundle(string bundleName)
		{
			if (unloadIgnoreList.Contains(bundleName))
			{
				unloadIgnoreList.Remove(bundleName);
			}
		}

		public void ClearUnloadIgnoreSoundBundle()
		{
			unloadIgnoreList.Clear();
		}

		public void UnloadSoundBundle(string bundleName, bool unloadAssetLoader, bool unloadLoadedAsset = false)
		{
			if (!unloadIgnoreList.Contains(bundleName))
			{
				UnloadSoundBundle(bundleName);
				if (unloadAssetLoader)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(bundleName, unloadLoadedAsset);
				}
			}
		}

		public void UnloadSoundBundle(string bundleName)
		{
			if (!bundleNameCueSheetMap.ContainsKey(bundleName) || unloadIgnoreList.Contains(bundleName))
			{
				return;
			}
			foreach (string item in bundleNameCueSheetMap[bundleName])
			{
				RemoveCueSheet(item);
			}
			bool flag = bundleNameCueSheetMap.Remove(bundleName);
		}

		public void UnloadSoundBundleAll()
		{
			string[] array = bundleNameCueSheetMap.Keys.ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					UnloadSoundBundle(array[(nint)num], unloadAssetLoader: true);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			soundBundleRefCounter.Clear();
			bgmPlayer.ResetOutGameStackCount();
		}

		public void UnloadSoundBundle(string bundleName, float delay)
		{
			StartCoroutine(UnloadSoundBundleDelay(bundleName, delay));
		}

		private global::System.Collections.IEnumerator UnloadSoundBundleDelay(string bundleName, float delay)
		{
			yield return StartCoroutine(global::CP.SystemUtility.WaitForSeconds(delay));
			UnloadSoundBundle(bundleName);
		}

		public bool IsLoadedSoundBundle(string bundleName)
		{
			return bundleNameCueSheetMap.ContainsKey(bundleName);
		}

		public long GetCueLength(string cueName)
		{
			if (cueSheetDictionary.ContainsKey(cueName))
			{
				global::CP.CRI.CueInfo cueInfo = cueSheetDictionary[cueName];
				if (cueInfo != null)
				{
					return cueInfo.AtomExInfo.length;
				}
			}
			object[] array = new object[1];
			if (cueName != null)
			{
				array[0] = cueName;
				global::CP.LogUtility.LogError("該当のCueが存在しません. {0}", array);
				return 0L;
			}
			array[0] = cueName;
			global::CP.LogUtility.LogError("該当のCueが存在しません. {0}", array);
			return 0L;
		}
	}
}
