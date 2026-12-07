#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;
using CriWare.CriMana;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Mana
{
	public abstract class CriManaClipBase : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		private struct MovieInfoStruct
		{
			public uint width;

			public uint height;

			public uint dispWidth;

			public uint dispHeight;

			public uint framerateN;

			public uint framerateD;

			public uint totalFrames;

			public global::CriWare.CriMana.CodecType _codecType;

			public global::CriWare.CriMana.CodecType _alphaCodecType;
		}

		public readonly global::System.Guid guid = global::System.Guid.NewGuid();

		public bool m_loopWithinClip;

		public bool m_useOnMemoryPlayback;

		public global::System.Runtime.InteropServices.GCHandle gcHandle;

		[global::UnityEngine.SerializeField]
		private double m_movieFrameRate;

		[global::UnityEngine.SerializeField]
		private double m_clipDuration;

		public float m_fadeinDuration;

		public global::UnityEngine.AnimationCurve m_fadeinCurve = global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public float m_fadeoutDuration;

		public global::UnityEngine.AnimationCurve m_fadeoutCurve = global::UnityEngine.AnimationCurve.Linear(0f, 1f, 1f, 0f);

		public bool m_fadeAudio = true;

		[global::System.NonSerializedAttribute]
		public global::UnityEngine.Timeline.TimelineClip m_clip;

		public CriManaBehaviour m_manaBehaviour = new CriManaBehaviour();

		private MovieInfoStruct? m_movieInfoStruct;

		public abstract string MoviePath { get; }

		public abstract byte[] MovieData { get; }

		public abstract string MovieName { get; }

		public abstract int DataId { get; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Looping;

		public bool IsMovieInfoReady => ((MovieInfoStruct?)m_movieInfoStruct).HasValue;

		public override double duration
		{
			get
			{
				double clipDuration = m_clipDuration;
				return (!(clipDuration > 0.0)) ? 10.0 : clipDuration;
			}
		}

		private MovieInfoStruct? StructToMovieInfo(global::CriWare.CriMana.MovieInfo movieInfo)
		{
			MovieInfoStruct? result;
			if (movieInfo != null)
			{
				uint width = movieInfo.width;
				uint height = movieInfo.height;
				uint dispWidth = movieInfo.dispWidth;
				uint dispHeight = movieInfo.dispHeight;
				uint framerateN = movieInfo.framerateN;
				uint framerateD = movieInfo.framerateD;
				uint totalFrames = movieInfo.totalFrames;
				global::CriWare.CriMana.CodecType codecType = movieInfo.codecType;
				global::CriWare.CriMana.CodecType alphaCodecType = movieInfo.alphaCodecType;
				result = null;
				result = new MovieInfoStruct
				{
					width = width,
					height = height,
					dispWidth = dispWidth,
					dispHeight = dispHeight,
					framerateN = framerateN,
					framerateD = framerateD,
					totalFrames = totalFrames,
					_codecType = codecType,
					_alphaCodecType = alphaCodecType
				};
			}
			else
			{
				result = null;
			}
			return result;
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::CriWare.CriTimeline.Mana.CriManaBehaviour>.Create(graph, m_manaBehaviour);
		}

		public void ReplaceMovieInfo(global::CriWare.CriMana.MovieInfo movieInfo)
		{
			MovieInfoStruct? movieInfoStruct = StructToMovieInfo(movieInfo);
			if (movieInfo != null && !movieInfoStruct.Equals(m_movieInfoStruct))
			{
				m_movieInfoStruct = movieInfoStruct;
				MovieInfoStruct value = m_movieInfoStruct.Value;
				MovieInfoStruct value2 = m_movieInfoStruct.Value;
				m_movieFrameRate = (double)value.framerateN / (double)value2.framerateD;
				MovieInfoStruct value3 = m_movieInfoStruct.Value;
				MovieInfoStruct value4 = m_movieInfoStruct.Value;
				m_clipDuration = (double)value3.totalFrames * 1000.0 / (double)value4.framerateN;
			}
		}

		public bool IsSameMovie(global::CriWare.CriMana.MovieInfo movieInfo)
		{
			bool hasValue = ((MovieInfoStruct?)m_movieInfoStruct).HasValue;
			if (movieInfo == null)
			{
				return false;
			}
			if (!hasValue)
			{
				return false;
			}
			return StructToMovieInfo(movieInfo).Equals(m_movieInfoStruct);
		}

		public int GetSeekFrame(double seekTimeSec, bool loop)
		{
			if (((MovieInfoStruct?)m_movieInfoStruct).HasValue)
			{
				double movieFrameRate = m_movieFrameRate;
				double num = ((!loop) ? global::System.Math.Min(movieFrameRate * seekTimeSec, m_movieInfoStruct.Value.totalFrames + uint.MaxValue) : global::ReSekai.Decompiler.NativeImports.fmod(movieFrameRate * seekTimeSec, m_movieInfoStruct.Value.totalFrames));
				int result;
				if (num == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num2 = num;
					result = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
			return 0;
		}
	}
}

#endif
