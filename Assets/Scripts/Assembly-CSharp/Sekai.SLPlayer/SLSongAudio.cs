using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using CriWare;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The sound of the player's own songs (SLSongs). A song's file is decoded by Unity once and kept as CRI ADX, which the
	/// game's ingame player then plays from memory in place of a cue: the clock, the speed and the volumes stay the game's.
	/// </summary>
	public static class SLSongAudio
	{
		private const int MaxRate = 48000;
		private const float MaxSeconds = 20 * 60;

		private sealed class Sound
		{
			public string Name;
			public IntPtr Data;
			public int Bytes, Channels, Rate;
			public long Milliseconds;
		}

		/// <summary>The loaded songs, the last one used at the end. CRI plays from this memory, so the one before stays too.</summary>
		private static readonly List<Sound> loaded = new List<Sound>();

		/// <summary>Turns a song file into ADX after <paramref name="lead"/> seconds of silence; the file's own length in seconds.</summary>
		public static async UniTask<float> ConvertAsync(string source, string target, float lead, Action<float> progress, CancellationToken ct)
		{
			AudioType type = TypeOf(source);
			using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(new Uri(source).AbsoluteUri, type))
			{
				var handler = (DownloadHandlerAudioClip)request.downloadHandler;
				handler.streamAudio = false;
				handler.compressed = false;
				UnityWebRequestAsyncOperation op = request.SendWebRequest();
				while (!op.isDone) await UniTask.Yield(PlayerLoopTiming.Update, ct);
				if (request.result != UnityWebRequest.Result.Success)
				{
					// The request's own (English) text stays in the log. Not through ReSekaiErrors: for a local file it says
					// "Cannot connect to destination host", which would be told as a network problem.
					Debug.LogWarning("[SekaiSL] audio " + source + ": " + request.error);
					throw new SLCharts.ImportException("无法读取音频文件，请确认文件存在且为 mp3、ogg 或 wav 格式");
				}
				AudioClip clip = handler.audioClip;
				if (clip == null) throw new SLCharts.ImportException("无法读取音频");
				try
				{
					while (clip.loadState == AudioDataLoadState.Loading) await UniTask.Yield(PlayerLoopTiming.Update, ct);
					if (clip.samples <= 0 || clip.channels <= 0 || clip.frequency < 8000) throw new SLCharts.ImportException("无法读取音频，请换用 mp3、ogg 或 wav 格式后重试");
					if (clip.length > MaxSeconds) throw new SLCharts.ImportException("音频太长（最多 20 分钟）");
					byte[] adx = await EncodeAsync(clip, lead, progress, ct);
					File.WriteAllBytes(target + ".tmp", adx);
					if (File.Exists(target)) File.Delete(target);
					File.Move(target + ".tmp", target);
					return clip.length;
				}
				finally
				{
					UnityEngine.Object.Destroy(clip);
				}
			}
		}

		private static AudioType TypeOf(string path)
		{
			var head = new byte[16];
			using (FileStream f = File.OpenRead(path)) f.Read(head, 0, head.Length);
			SLPack.Media m = SLPack.Sniff(head);
			switch (m)
			{
			case SLPack.Media.Mp3: return AudioType.MPEG;
			case SLPack.Media.Ogg: return AudioType.OGGVORBIS;
			case SLPack.Media.Wav: return AudioType.WAV;
			default: throw new SLCharts.ImportException(Unreadable(m));
			}
		}

		public static string Unreadable(SLPack.Media m) =>
			"无法读取" + (m == SLPack.Media.M4a ? " m4a 音频" : m == SLPack.Media.Flac ? " flac 音频" : "此格式的音频") + "，请换用 mp3、ogg 或 wav 格式后重试";

		private static async UniTask<byte[]> EncodeAsync(AudioClip clip, float lead, Action<float> progress, CancellationToken ct)
		{
			int from = clip.channels, to = Math.Min(2, from);
			// Above what the game's voices play (96, 192 kHz …): every few samples become their average.
			int step = (clip.frequency + MaxRate - 1) / MaxRate;
			int rate = clip.frequency / step;
			var adx = new SLAdx(to, rate);
			adx.Silence((long)Math.Round(lead * rate));
			int block = rate / 2 * step, at = 0;
			var read = new float[block * from];
			var write = new float[block / step * to];
			float shown = Time.realtimeSinceStartup;
			while (at < clip.samples)
			{
				int n = Math.Min(block, clip.samples - at);
				if (n < block) read = new float[n * from];
				if (!clip.GetData(read, at)) throw new SLCharts.ImportException("无法读取音频");
				int count = n / step;
				for (int i = 0; i < count; i++)
				{
					for (int c = 0; c < to; c++)
					{
						float v = 0f;
						for (int k = 0; k < step; k++) v += read[(i * step + k) * from + c];
						write[i * to + c] = v / step;
					}
				}
				adx.Add(write, count * to);
				at += n;
				if (Time.realtimeSinceStartup - shown < 0.02f) continue;
				progress?.Invoke(at / (float)clip.samples);
				await UniTask.Yield(PlayerLoopTiming.Update, ct);
				shown = Time.realtimeSinceStartup;
			}
			return adx.Finish();
		}

		// ------------------------------------------------------------------ playing

		/// <summary>The own song a sound bundle or a cue name stands for (its asset name), or null.</summary>
		private static SLSong Own(string name)
		{
			if (string.IsNullOrEmpty(name)) return null;
			return SLSongs.FindByAsset(name.Substring(name.LastIndexOf('/') + 1));
		}

		/// <summary>In place of SoundManager.LoadSoundBundle: false when the bundle is the game's.</summary>
		public static bool TryLoad(string bundle, out bool ok)
		{
			SLSong song = Own(bundle);
			ok = song != null && Load(song) != null;
			return song != null;
		}

		private static Sound Load(SLSong song)
		{
			Sound s = loaded.Find(x => x.Name == song.Asset);
			if (s != null)
			{
				loaded.Remove(s);
				loaded.Add(s);
				return s;
			}
			try
			{
				byte[] d = File.ReadAllBytes(song.SoundPath);
				if (!SLAdx.Info(d, out int channels, out int rate, out long samples)) throw new InvalidDataException(song.SoundPath);
				s = new Sound { Name = song.Asset, Bytes = d.Length, Channels = channels, Rate = rate, Milliseconds = samples * 1000L / rate, Data = Marshal.AllocHGlobal(d.Length) };
				Marshal.Copy(d, 0, s.Data, d.Length);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
			while (loaded.Count > 1)
			{
				Marshal.FreeHGlobal(loaded[0].Data);
				loaded.RemoveAt(0);
			}
			loaded.Add(s);
			return s;
		}

		/// <summary>The song's sound changed or is gone.</summary>
		public static void Forget(SLSong song)
		{
			Sound s = loaded.Find(x => x.Name == song.Asset);
			if (s == null) return;
			if (CP.SingletonMonoBehaviour<SoundManager>.ExistsInstance) CP.SingletonMonoBehaviour<SoundManager>.Instance.StopIngame();
			// CRI may still read it for a moment: it goes when the next songs load.
			s.Name = null;
		}

		/// <summary>How long an own song plays (ms); null for the game's.</summary>
		public static long? LengthMs(string cue)
		{
			SLSong song = Own(cue);
			return song == null ? (long?)null : Load(song)?.Milliseconds ?? 0L;
		}

		/// <summary>Sets the player up for an own song, as CriCorePlayer does for a cue; false when the cue is the game's.</summary>
		public static bool Set(CriAtomExPlayer player, string cue, float volume, float startTime, bool loop)
		{
			SLSong song = Own(cue);
			Sound s = song == null ? null : Load(song);
			if (s == null) return false;
			player.SetVolume(volume);
			player.SetData(s.Data, s.Bytes);
			player.SetFormat(CriAtomEx.Format.ADX);
			player.SetNumChannels(s.Channels);
			player.SetSamplingRate(s.Rate);
			player.Loop(loop);
			player.SetStartTime((long)(Math.Max(0f, startTime) * 1000f));
			return true;
		}
	}
}
