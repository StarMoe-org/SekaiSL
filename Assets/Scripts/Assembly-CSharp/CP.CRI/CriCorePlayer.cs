using System.Collections.Generic;
using CriWare;

namespace CP.CRI
{
	public class CriCorePlayer
	{
		private global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo> cueSheetDictionary;

		public bool HasCueSheet(string name)
		{
			CueInfo value;
			return cueSheetDictionary.TryGetValue(name, out value) && value != null;
		}

		public void SetReferenceQueSheetDictionary(global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo> dic)
		{
			cueSheetDictionary = dic;
		}

		protected CueInfo GetCueInfo(string cueName)
		{
			global::System.Collections.Generic.Dictionary<string, global::CP.CRI.CueInfo> dictionary = cueSheetDictionary;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(cueName))
				{
					return null;
				}
				return cueSheetDictionary[cueName];
			}
			return null;
		}

		protected global::CriWare.CriAtomExPlayback PlayCoreFade(global::CriWare.CriAtomExPlayer player, string cueName, float fadeOutTime, float fadeInTime, float volume, float startTime, int priority = 0)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				player.SetVolume(volume);
				player.SetCue(value.CueSheet.acb, value.AtomExInfo.name);
				player.SetVoicePriority(priority);
				player.Loop(sw: true);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				int fadeInTime2;
				if (fadeInTime * 1000f == float.PositiveInfinity)
				{
					fadeInTime2 = int.MinValue;
				}
				else
				{
					float num2 = fadeInTime * 1000f;
					fadeInTime2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				player.SetFadeInTime(fadeInTime2);
				int fadeOutTime2;
				if (fadeOutTime * 1000f == float.PositiveInfinity)
				{
					fadeOutTime2 = int.MinValue;
				}
				else
				{
					float num3 = fadeOutTime * 1000f;
					fadeOutTime2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				player.SetFadeOutTime(fadeOutTime2);
				return player.Start();
			}
			global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			return default;
		}

		protected global::CriWare.CriAtomExPlayback PlayCoreFade(global::CriWare.CriAtomExPlayer player, string cueName, float fadeTime, float volume, float startTime, int priority = 0)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				player.SetVolume(volume);
				player.SetCue(value.CueSheet.acb, value.AtomExInfo.name);
				player.SetVoicePriority(priority);
				player.Loop(sw: true);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				int fadeInTime;
				if (fadeTime * 1000f == float.PositiveInfinity)
				{
					fadeInTime = int.MinValue;
				}
				else
				{
					float num2 = fadeTime * 1000f;
					fadeInTime = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				player.SetFadeInTime(fadeInTime);
				int fadeOutTime;
				if (fadeTime * 1000f == float.PositiveInfinity)
				{
					fadeOutTime = int.MinValue;
				}
				else
				{
					float num3 = fadeTime * 1000f;
					fadeOutTime = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				player.SetFadeOutTime(fadeOutTime);
				return player.Start();
			}
			global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			return default;
		}

		protected void AttachFader(global::CriWare.CriAtomExPlayer player)
		{
			player.AttachFader();
		}

		protected global::CriWare.CriAtomExPlayback PlayCoreFadeOneShot(global::CriWare.CriAtomExPlayer player, string cueName, float fadeTime, float volume, float startTime)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				player.SetVolume(volume);
				player.SetCue(value.CueSheet.acb, value.AtomExInfo.name);
				player.Loop(sw: false);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				int fadeInTime;
				if (fadeTime * 1000f == float.PositiveInfinity)
				{
					fadeInTime = int.MinValue;
				}
				else
				{
					float num2 = fadeTime * 1000f;
					fadeInTime = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				player.SetFadeInTime(fadeInTime);
				int fadeOutTime;
				if (fadeTime * 1000f == float.PositiveInfinity)
				{
					fadeOutTime = int.MinValue;
				}
				else
				{
					float num3 = fadeTime * 1000f;
					fadeOutTime = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				player.SetFadeOutTime(fadeOutTime);
				return player.Start();
			}
			global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			return default;
		}

		protected void StopCoreFade(global::CriWare.CriAtomExPlayer player, float fadeTime)
		{
			int fadeOutTime;
			if (fadeTime * 1000f == float.PositiveInfinity)
			{
				fadeOutTime = int.MinValue;
			}
			else
			{
				float num = fadeTime * 1000f;
				fadeOutTime = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			player.SetFadeOutTime(fadeOutTime);
			player.Stop();
		}

		protected global::CriWare.CriAtomExPlayback PrepareCore(global::CriWare.CriAtomExPlayer player, string cueName, float volume, float startTime, bool loop = false)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				player.SetVolume(volume);
				player.SetCue(value.CueSheet.acb, value.AtomExInfo.name);
				player.Loop(loop);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				return player.Prepare();
			}
			global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			return default;
		}

		protected global::CriWare.CriAtomExPlayback PlayCore(global::CriWare.CriAtomExPlayer player, string cueName, float volume, float startTime, bool loop = false)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				player.SetVolume(volume);
				player.SetCue(value.CueSheet.acb, value.AtomExInfo.name);
				player.Loop(loop);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				return player.Start();
			}
			global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			return default;
		}

		protected void PlayCoreWithoutPlayback(global::CriWare.CriAtomExPlayer player, string cueName, float volume, float startTime)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				player.SetVolume(volume);
				player.SetCue(value.CueSheet.acb, value.AtomExInfo.name);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				uint num2 = CriAtomExPlayerExtentions.criAtomExPlayer_Start(player.nativeHandle);
			}
			else
			{
				global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			}
		}

		protected void PlayCoreSimple(global::CriWare.CriAtomExPlayer player, string cueName, int priority = 0)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				global::CriWare.CriAtomCueSheet cueSheet = value.CueSheet;
				player.SetCue(cueSheet.acb, value.AtomExInfo.name);
				player.SetVoicePriority(priority);
				uint num = CriAtomExPlayerExtentions.criAtomExPlayer_Start(player.nativeHandle);
			}
			else
			{
				global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			}
		}

		protected void PlayCoreSimple(global::CriWare.CriAtomExPlayer player, string cueName, float startTime)
		{
			if (cueSheetDictionary.TryGetValue(cueName, out var value))
			{
				global::CriWare.CriAtomCueSheet cueSheet = value.CueSheet;
				player.SetCue(cueSheet.acb, value.AtomExInfo.name);
				long startTime2;
				if (startTime * 1000f == float.PositiveInfinity)
				{
					startTime2 = -2147483648L;
				}
				else
				{
					float num = startTime * 1000f;
					startTime2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player.SetStartTime(startTime2);
				uint num2 = CriAtomExPlayerExtentions.criAtomExPlayer_Start(player.nativeHandle);
			}
			else
			{
				global::CP.LogUtility.LogError("サウンドのキュー情報が見つかりません[" + cueName + "]");
			}
		}
	}
}
