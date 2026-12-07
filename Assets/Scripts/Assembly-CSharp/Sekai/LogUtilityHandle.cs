using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class LogUtilityHandle
	{
		private static float lastSoundPlayTime = -1f;

		private const float SOUND_PLAY_INTERVAL = 0.01f;

		public static void HandleLogError(string formatMessage, params object[] args)
		{
		}

		public static void HandleLogErrorReport(global::CP.LogReportType type, string formatMessage)
		{
		}

		public static void HandleExceptionError(global::System.Exception exception)
		{
		}

		public static void HandleException(string logString, string stackTrace, global::UnityEngine.LogType type)
		{
			PlayHandleExceptionSE(type);
		}

		public static void PlayHandleExceptionSE(global::UnityEngine.LogType type)
		{
			if (!global::UnityEngine.Application.isPlaying || !EnvironmentConfig.EnableErrorSound)
			{
				return;
			}
			float time = global::UnityEngine.Time.time;
			if (!(time - lastSoundPlayTime < 0.01f) && (type | global::UnityEngine.LogType.Exception) == global::UnityEngine.LogType.Exception)
			{
				lastSoundPlayTime = time;
				SoundManager instance;
				string cueName;
				switch (type)
				{
				default:
					return;
				case global::UnityEngine.LogType.Exception:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					cueName = "STAR_SE_BELL_SAD";
					break;
				case global::UnityEngine.LogType.Error:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					cueName = "STAR_SE_PROGRAM_ERROR";
					break;
				}
				instance.PlaySEOneShot(cueName);
			}
		}
	}
}
