using CriWare;

public class AudioSyncedUnityTimer
{
	private global::CriWare.CriAtomExPlayback playback;

	private long playbackTimeMs = -1L;

	private long debugAudioSyncedTime = -1L;

	private long referenceAudioTimeMs = -1L;

	private float referenceUnityTime = -1f;

	private bool isWaitingForAudioTimeUpdate;

	private const long maximumDiffMs = 62L;

	private const long startTimeForUnityBasedUpdate = 100L;

	public long PlaybackTime => playbackTimeMs;

	public long DebugAudioSyncedTime => debugAudioSyncedTime;

	/// <summary>SekaiSL: the time scale CRI last reported (1 on Windows, where the time is read directly).</summary>
	public static float LastCriScale = 1f;

	/// <summary>SekaiSL: the song time CRI last reported (ms), for the remote's raw live frames.</summary>
	public static long LastCriTime = -1L;

	public AudioSyncedUnityTimer(global::CriWare.CriAtomExPlayback playback)
	{
		this.playback = playback;
	}

	/// <summary>
	/// SekaiSL: the song's speed (BGMPlayer.PrepareIngameSpeed sets it with the time stretch). CRI moves the song time in
	/// blocks (through the stretch at any speed; on Windows even at 1×, where the game read it as it is: steps of up to 70 ms
	/// while frames take 12–20), so a clock that only reads it makes the notes jump. There, and at another speed than 1, the
	/// clock runs on at the song's speed between CRI's updates and eases toward them (<see cref="ExecuteStretched"/>), as the
	/// game's own mobile path below does at 1×.
	/// </summary>
	public static float Speed = 1f;

	private double stretchRefAudio = -1.0;

	private float stretchRefUnity;

	private long stretchLastAudio = long.MinValue;

	private void ExecuteStretched(long audioTime, float unityTime)
	{
		debugAudioSyncedTime = audioTime;
		LastCriTime = audioTime;
		if (audioTime < 0L)
		{
			playbackTimeMs = audioTime;
			return;
		}
		if (stretchRefAudio < 0.0)
		{
			stretchRefAudio = audioTime;
			stretchRefUnity = unityTime;
			stretchLastAudio = audioTime;
			playbackTimeMs = audioTime;
			return;
		}
		double predicted = stretchRefAudio + (unityTime - stretchRefUnity) * 1000.0 * Speed;
		if (audioTime != stretchLastAudio)
		{
			stretchLastAudio = audioTime;
			double error = audioTime - predicted;
			if (global::System.Math.Abs(error) > 150.0)
			{
				// A seek, a resume or a stall: start again from the song's time (even if that is earlier).
				stretchRefAudio = audioTime;
				stretchRefUnity = unityTime;
				playbackTimeMs = audioTime;
				return;
			}
			else
			{
				stretchRefAudio += error * 0.15;
				predicted += error * 0.15;
			}
		}
		long t = (long)predicted;
		playbackTimeMs = t > playbackTimeMs ? t : playbackTimeMs;
	}

	public void Execute(float unityTime)
	{
#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
		ExecuteStretched(playback.GetTimeSyncedWithAudio(), unityTime);
#else
		if (!UnityEngine.Mathf.Approximately(Speed, 1f))
		{
			long stretchedTime = -1L;
			float stretchedScale = 1f;
			playback.GetTimeAndScaleSyncedWithAudio(ref stretchedTime, ref stretchedScale);
			LastCriScale = stretchedScale;
			ExecuteStretched(stretchedTime, unityTime);
			return;
		}
		long playbackTime = -1L;
		float timeScale = 1f;
		playback.GetTimeAndScaleSyncedWithAudio(ref playbackTime, ref timeScale);
		LastCriScale = timeScale; // SekaiSL: seen by the remote live status (does CRI's scale follow the time stretch?)
		LastCriTime = playbackTime;
		debugAudioSyncedTime = playbackTime;
		if (playbackTime > 99L)
		{
			long num = referenceAudioTimeMs;
			if ((ulong)num >> 63 << 63 != 0L)
			{
				referenceAudioTimeMs = playbackTime;
				referenceUnityTime = unityTime;
				num = playbackTime;
			}
			if (isWaitingForAudioTimeUpdate)
			{
				long num2 = playbackTimeMs;
				referenceAudioTimeMs = playbackTime;
				referenceUnityTime = unityTime;
				if (playbackTime > num2)
				{
					playbackTimeMs = playbackTime;
					isWaitingForAudioTimeUpdate = false;
				}
				return;
			}
			float num3 = referenceUnityTime;
			long num4;
			if ((unityTime - num3) * timeScale * 1000f == float.PositiveInfinity)
			{
				num4 = long.MinValue;
			}
			else
			{
				float num5 = (unityTime - num3) * timeScale * 1000f;
				num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
			}
			if (num4 + num - playbackTime < 63L)
			{
				long num6 = playbackTime;
				long num7;
				if ((unityTime - num3) * timeScale * 1000f == float.PositiveInfinity)
				{
					num7 = long.MinValue;
				}
				else
				{
					float num8 = (unityTime - num3) * timeScale * 1000f;
					num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372E+18f)) ? long.MaxValue : ((num8 > -9.223372E+18f) ? ((long)num8) : long.MinValue)));
				}
				if (num6 - (num7 + num) < 63L)
				{
					long num9;
					if ((unityTime - num3) * timeScale * 1000f == float.PositiveInfinity)
					{
						num9 = long.MinValue;
					}
					else
					{
						float num10 = (unityTime - num3) * timeScale * 1000f;
						num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
					}
					playbackTimeMs = num9 + num;
				}
				else
				{
					playbackTimeMs = playbackTime;
					referenceAudioTimeMs = playbackTime;
					referenceUnityTime = unityTime;
				}
			}
			else
			{
				playbackTimeMs = playbackTime + 62L;
				isWaitingForAudioTimeUpdate = true;
			}
		}
		else
		{
			playbackTimeMs = playbackTime;
		}
#endif
	}
}
