using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	public class TimelineClip : ICurvesOwner, global::UnityEngine.ISerializationCallbackReceiver
	{
		private enum Versions
		{
			Initial,
			ClipInFromGlobalToLocal
		}

		private static class TimelineClipUpgrade
		{
			public static void UpgradeClipInFromGlobalToLocal(TimelineClip clip)
			{
				double clipIn = clip.m_ClipIn;
				if (clipIn > 0.0)
				{
					double timeScale = clip.m_TimeScale;
					if (timeScale > 1.401298464324817E-45)
					{
						clip.m_ClipIn = clipIn * timeScale;
					}
				}
			}
		}

		public enum ClipExtrapolation
		{
			None,
			Hold,
			Loop,
			PingPong,
			Continue
		}

		public enum BlendCurveMode
		{
			Auto,
			Manual
		}

		private const int k_LatestVersion = 1;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int m_Version;

		public static readonly ClipCaps kDefaultClipCaps = ClipCaps.Blending;

		public static readonly float kDefaultClipDurationInSeconds = 5f;

		public static readonly double kTimeScaleMin = 0.001;

		public static readonly double kTimeScaleMax = 1000.0;

		internal static readonly string kDefaultCurvesName = "Clip Parameters";

		internal static readonly double kMinDuration = 1.0 / 60.0;

		internal static readonly double kMaxTimeValue = 1000000.0;

		[global::UnityEngine.SerializeField]
		private double m_Start;

		[global::UnityEngine.SerializeField]
		private double m_ClipIn;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Object m_Asset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_HackDuration")]
		private double m_Duration;

		[global::UnityEngine.SerializeField]
		private double m_TimeScale = 1.0;

		[global::UnityEngine.SerializeField]
		private TrackAsset m_ParentTrack;

		[global::UnityEngine.SerializeField]
		private double m_EaseInDuration;

		[global::UnityEngine.SerializeField]
		private double m_EaseOutDuration;

		[global::UnityEngine.SerializeField]
		private double m_BlendInDuration = -1.0;

		[global::UnityEngine.SerializeField]
		private double m_BlendOutDuration = -1.0;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve m_MixInCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve m_MixOutCurve;

		[global::UnityEngine.SerializeField]
		private BlendCurveMode m_BlendInCurveMode;

		[global::UnityEngine.SerializeField]
		private BlendCurveMode m_BlendOutCurveMode;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> m_ExposedParameterNames;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationClip m_AnimationCurves;

		[global::UnityEngine.SerializeField]
		private bool m_Recordable;

		[global::UnityEngine.SerializeField]
		private ClipExtrapolation m_PostExtrapolationMode;

		[global::UnityEngine.SerializeField]
		private ClipExtrapolation m_PreExtrapolationMode;

		[global::UnityEngine.SerializeField]
		private double m_PostExtrapolationTime;

		[global::UnityEngine.SerializeField]
		private double m_PreExtrapolationTime;

		[global::UnityEngine.SerializeField]
		private string m_DisplayName;

		public bool hasPreExtrapolation
		{
			get
			{
				if (m_PreExtrapolationMode != ClipExtrapolation.None)
				{
					return m_PreExtrapolationTime > 0.0;
				}
				return false;
			}
		}

		public bool hasPostExtrapolation
		{
			get
			{
				if (m_PostExtrapolationMode != ClipExtrapolation.None)
				{
					return m_PostExtrapolationTime > 0.0;
				}
				return false;
			}
		}

		public double timeScale
		{
			get
			{
				if ((((uint)clipCaps >> 3) & 1) << 3 == 0)
				{
					return 1.0;
				}
				return global::System.Math.Max(kTimeScaleMin, global::System.Math.Min(m_TimeScale, kTimeScaleMax));
			}
			set
			{
				m_TimeScale = (((((uint)clipCaps >> 3) & 1) << 3 != 0) ? global::System.Math.Max(kTimeScaleMin, global::System.Math.Min(value, kTimeScaleMax)) : 1.0);
			}
		}

		public double start
		{
			get
			{
				return m_Start;
			}
			set
			{
				double num = global::System.Math.Max(SanitizeTimeValue(value, m_Start), 0.0);
				if (m_ParentTrack != null)
				{
					if (m_Start == num)
					{
						m_Start = num;
						return;
					}
					m_ParentTrack.OnClipMove();
				}
				m_Start = num;
			}
		}

		public double duration
		{
			get
			{
				return m_Duration;
			}
			set
			{
				m_Duration = global::System.Math.Max(SanitizeTimeValue(value, m_Duration), double.Epsilon);
			}
		}

		public double end => m_Start + m_Duration;

		public double clipIn
		{
			get
			{
				if ((((uint)clipCaps >> 2) & 1) << 2 == 0)
				{
					return 0.0;
				}
				return m_ClipIn;
			}
			set
			{
				m_ClipIn = (((((uint)clipCaps >> 2) & 1) << 2 != 0) ? global::System.Math.Max(global::System.Math.Min(SanitizeTimeValue(value, m_ClipIn), kMaxTimeValue), 0.0) : 0.0);
			}
		}

		public string displayName
		{
			get
			{
				return m_DisplayName;
			}
			set
			{
				m_DisplayName = value;
			}
		}

		public double clipAssetDuration
		{
			get
			{
				if (m_Asset is global::UnityEngine.Playables.IPlayableAsset playableAsset)
				{
					return playableAsset.duration;
				}
				return double.MaxValue;
			}
		}

		public global::UnityEngine.AnimationClip curves
		{
			get
			{
				return m_AnimationCurves;
			}
			internal set
			{
				m_AnimationCurves = value;
			}
		}

		string ICurvesOwner.defaultCurvesName => kDefaultCurvesName;

		public bool hasCurves
		{
			get
			{
				if (m_AnimationCurves != null)
				{
					return !m_AnimationCurves.empty;
				}
				return false;
			}
		}

		public global::UnityEngine.Object asset
		{
			get
			{
				return m_Asset;
			}
			set
			{
				m_Asset = value;
			}
		}

		global::UnityEngine.Object ICurvesOwner.assetOwner => m_ParentTrack;

		TrackAsset ICurvesOwner.targetTrack => m_ParentTrack;

		[global::System.ObsoleteAttribute("underlyingAsset property is obsolete. Use asset property instead", true)]
		public global::UnityEngine.Object underlyingAsset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[global::System.ObsoleteAttribute("parentTrack is deprecated and will be removed in a future release. Use GetParentTrack() and TimelineClipExtensions::MoveToTrack() or TimelineClipExtensions::TryMoveToTrack() instead.", false)]
		public TrackAsset parentTrack
		{
			get
			{
				return m_ParentTrack;
			}
			set
			{
				SetParentTrack_Internal(value);
			}
		}

		public double easeInDuration
		{
			get
			{
				double num;
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					num = m_Duration;
				}
				else
				{
					double num2 = m_BlendOutDuration;
					num = m_Duration;
					if (num2 > 0.0)
					{
						num -= num2;
					}
				}
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					return 0.0;
				}
				return global::System.Math.Min(global::System.Math.Max(m_EaseInDuration, 0.0), num);
			}
			set
			{
				double num;
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					num = m_Duration;
				}
				else
				{
					double num2 = m_BlendOutDuration;
					num = m_Duration;
					if (num2 > 0.0)
					{
						num -= num2;
					}
				}
				m_EaseInDuration = (((((uint)clipCaps >> 4) & 1) << 4 != 0) ? global::System.Math.Max(0.0, global::System.Math.Min(SanitizeTimeValue(value, m_EaseInDuration), num)) : 0.0);
			}
		}

		public double easeOutDuration
		{
			get
			{
				double num;
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					num = m_Duration;
				}
				else
				{
					double num2 = m_BlendInDuration;
					num = m_Duration;
					if (num2 > 0.0)
					{
						num -= num2;
					}
				}
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					return 0.0;
				}
				return global::System.Math.Min(global::System.Math.Max(m_EaseOutDuration, 0.0), num);
			}
			set
			{
				double num;
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					num = m_Duration;
				}
				else
				{
					double num2 = m_BlendInDuration;
					num = m_Duration;
					if (num2 > 0.0)
					{
						num -= num2;
					}
				}
				m_EaseOutDuration = (((((uint)clipCaps >> 4) & 1) << 4 != 0) ? global::System.Math.Max(0.0, global::System.Math.Min(SanitizeTimeValue(value, m_EaseOutDuration), num)) : 0.0);
			}
		}

		[global::System.ObsoleteAttribute("Use easeOutTime instead (UnityUpgradable) -> easeOutTime", true)]
		public double eastOutTime => m_Duration - easeOutDuration + m_Start;

		public double easeOutTime => m_Duration - easeOutDuration + m_Start;

		public double blendInDuration
		{
			get
			{
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					return 0.0;
				}
				return m_BlendInDuration;
			}
			set
			{
				m_BlendInDuration = (((((uint)clipCaps >> 4) & 1) << 4 != 0) ? SanitizeTimeValue(value, m_BlendInDuration) : 0.0);
			}
		}

		public double blendOutDuration
		{
			get
			{
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					return 0.0;
				}
				return m_BlendOutDuration;
			}
			set
			{
				m_BlendOutDuration = (((((uint)clipCaps >> 4) & 1) << 4 != 0) ? SanitizeTimeValue(value, m_BlendOutDuration) : 0.0);
			}
		}

		public BlendCurveMode blendInCurveMode
		{
			get
			{
				return m_BlendInCurveMode;
			}
			set
			{
				m_BlendInCurveMode = value;
			}
		}

		public BlendCurveMode blendOutCurveMode
		{
			get
			{
				return m_BlendOutCurveMode;
			}
			set
			{
				m_BlendOutCurveMode = value;
			}
		}

		public bool hasBlendIn
		{
			get
			{
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					return false;
				}
				return m_BlendInDuration > 0.0;
			}
		}

		public bool hasBlendOut
		{
			get
			{
				if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
				{
					return false;
				}
				return m_BlendOutDuration > 0.0;
			}
		}

		public global::UnityEngine.AnimationCurve mixInCurve
		{
			get
			{
				global::UnityEngine.AnimationCurve animationCurve = m_MixInCurve;
				if (animationCurve != null)
				{
					if (animationCurve.length <= 1)
					{
						m_MixInCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
					}
				}
				else
				{
					m_MixInCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
				}
				return m_MixInCurve;
			}
			set
			{
				m_MixInCurve = value;
			}
		}

		public float mixInPercentage => (float)(mixInDuration / m_Duration);

		public double mixInDuration
		{
			get
			{
				if ((((uint)clipCaps >> 4) & 1) << 4 != 0)
				{
					if (!(m_BlendInDuration > 0.0))
					{
						return easeInDuration;
					}
					if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
					{
						return 0.0;
					}
					return m_BlendInDuration;
				}
				return easeInDuration;
			}
		}

		public global::UnityEngine.AnimationCurve mixOutCurve
		{
			get
			{
				global::UnityEngine.AnimationCurve animationCurve = m_MixOutCurve;
				if (animationCurve != null)
				{
					if (animationCurve.length <= 1)
					{
						m_MixOutCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
					}
				}
				else
				{
					m_MixOutCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
				}
				return m_MixOutCurve;
			}
			set
			{
				m_MixOutCurve = value;
			}
		}

		public double mixOutTime => m_Duration - mixOutDuration + m_Start;

		public double mixOutDuration
		{
			get
			{
				if ((((uint)clipCaps >> 4) & 1) << 4 != 0)
				{
					if (!(m_BlendOutDuration > 0.0))
					{
						return easeOutDuration;
					}
					if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
					{
						return 0.0;
					}
					return m_BlendOutDuration;
				}
				return easeOutDuration;
			}
		}

		public float mixOutPercentage => (float)(mixOutDuration / m_Duration);

		public bool recordable
		{
			get
			{
				return m_Recordable;
			}
			internal set
			{
				m_Recordable = value;
			}
		}

		[global::System.ObsoleteAttribute("exposedParameter is deprecated and will be removed in a future release", true)]
		public global::System.Collections.Generic.List<string> exposedParameters
		{
			get
			{
				global::System.Collections.Generic.List<string> list = m_ExposedParameterNames;
				if (list == null)
				{
					list = (m_ExposedParameterNames = new global::System.Collections.Generic.List<string>());
				}
				return list;
			}
		}

		public ClipCaps clipCaps
		{
			get
			{
				if (m_Asset is ITimelineClipAsset timelineClipAsset)
				{
					return timelineClipAsset.clipCaps;
				}
				return kDefaultClipCaps;
			}
		}

		public global::UnityEngine.AnimationClip animationClip
		{
			get
			{
				if (m_Asset == null)
				{
					return null;
				}
				global::UnityEngine.Object obj = m_Asset;
				AnimationPlayableAsset animationPlayableAsset = ((obj is null) ? null : (obj as AnimationPlayableAsset));
				if (!(animationPlayableAsset != null))
				{
					return null;
				}
				return animationPlayableAsset.clip;
			}
		}

		public ClipExtrapolation postExtrapolationMode
		{
			get
			{
				if ((((uint)clipCaps >> 1) & 1) << 1 == 0)
				{
					return ClipExtrapolation.None;
				}
				return m_PostExtrapolationMode;
			}
			internal set
			{
				m_PostExtrapolationMode = (ClipExtrapolation)((int)value & ((int)((((uint)clipCaps >> 1) & 1) << 31) >> 31));
			}
		}

		public ClipExtrapolation preExtrapolationMode
		{
			get
			{
				if ((((uint)clipCaps >> 1) & 1) << 1 == 0)
				{
					return ClipExtrapolation.None;
				}
				return m_PreExtrapolationMode;
			}
			internal set
			{
				m_PreExtrapolationMode = (ClipExtrapolation)((int)value & ((int)((((uint)clipCaps >> 1) & 1) << 31) >> 31));
			}
		}

		public double extrapolatedStart
		{
			get
			{
				ClipExtrapolation clipExtrapolation = m_PreExtrapolationMode;
				double num = m_Start;
				if (clipExtrapolation != ClipExtrapolation.None)
				{
					num -= m_PreExtrapolationTime;
				}
				return num;
			}
		}

		public double extrapolatedDuration
		{
			get
			{
				ClipExtrapolation clipExtrapolation = m_PostExtrapolationMode;
				double num = m_Duration;
				if (clipExtrapolation != ClipExtrapolation.None)
				{
					num += global::System.Math.Min(m_PostExtrapolationTime, kMaxTimeValue);
				}
				if (m_PreExtrapolationMode != ClipExtrapolation.None)
				{
					num += m_PreExtrapolationTime;
				}
				return num;
			}
		}

		private void UpgradeToLatestVersion()
		{
			if (m_Version > 0)
			{
				return;
			}
			double num = m_ClipIn;
			if (num > 0.0)
			{
				double num2 = m_TimeScale;
				if (num2 > 1.401298464324817E-45)
				{
					m_ClipIn = num * num2;
				}
			}
		}

		internal TimelineClip(TrackAsset parent)
		{
			SetParentTrack_Internal(parent);
		}

		public TrackAsset GetParentTrack()
		{
			return m_ParentTrack;
		}

		internal void SetParentTrack_Internal(TrackAsset newParentTrack)
		{
			if (!(m_ParentTrack == newParentTrack))
			{
				if (m_ParentTrack != null)
				{
					m_ParentTrack.RemoveClip(this);
				}
				m_ParentTrack = newParentTrack;
				if (m_ParentTrack != null)
				{
					m_ParentTrack.AddClip(this);
				}
			}
		}

		internal int Hash()
		{
			double num = m_Start;
			double num2 = m_ClipIn;
			double num3 = m_Duration;
			double num4 = m_TimeScale;
			return HashUtility.CombineHash(h5: ((int)m_PreExtrapolationMode).GetHashCode(), h6: ((int)m_PostExtrapolationMode).GetHashCode(), h1: (int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num)) >> 52) & 0x7FFL) << 52 != 0L) ? num : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num) >> 52) & 0x7FFL) << 52))) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num)) >> 52) & 0x7FFL) << 52 != 0L) ? num : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num) >> 52) & 0x7FFL) << 52))) & 0xFFFFFFFFL), h2: (int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num3)) >> 52) & 0x7FFL) << 52 != 0L) ? num3 : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num3) >> 52) & 0x7FFL) << 52))) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num3)) >> 52) & 0x7FFL) << 52 != 0L) ? num3 : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num3) >> 52) & 0x7FFL) << 52))) & 0xFFFFFFFFL), h3: (int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num4)) >> 52) & 0x7FFL) << 52 != 0L) ? num4 : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num4) >> 52) & 0x7FFL) << 52))) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num4)) >> 52) & 0x7FFL) << 52 != 0L) ? num4 : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num4) >> 52) & 0x7FFL) << 52))) & 0xFFFFFFFFL), h4: (int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num2)) >> 52) & 0x7FFL) << 52 != 0L) ? num2 : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num2) >> 52) & 0x7FFL) << 52))) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num2)) >> 52) & 0x7FFL) << 52 != 0L) ? num2 : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num2) >> 52) & 0x7FFL) << 52))) & 0xFFFFFFFFL));
		}

		public float EvaluateMixOut(double time)
		{
			if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
			{
				return 1f;
			}
			if (!(mixOutDuration > (double)global::UnityEngine.Mathf.Epsilon))
			{
				return 1f;
			}
			double num = m_Duration;
			double num2 = mixOutDuration;
			double num3 = m_Start;
			double num4 = mixOutDuration;
			float num5 = mixOutCurve.Evaluate((float)(time - (num - num2 + num3)) / (float)num4);
			if (num5 < 0f)
			{
				return 0f;
			}
			float num6 = 1f;
			float num7 = num5;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			return (num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))));
		}

		public float EvaluateMixIn(double time)
		{
			if ((((uint)clipCaps >> 4) & 1) << 4 == 0)
			{
				return 1f;
			}
			if (!(mixInDuration > (double)global::UnityEngine.Mathf.Epsilon))
			{
				return 1f;
			}
			double num = m_Start;
			double num2 = mixInDuration;
			float num3 = mixInCurve.Evaluate((float)(time - num) / (float)num2);
			if (num3 < 0f)
			{
				return 0f;
			}
			float num4 = 1f;
			float num5 = num3;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			return (num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5)))));
		}

		private static global::UnityEngine.AnimationCurve GetDefaultMixInCurve()
		{
			return global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		}

		private static global::UnityEngine.AnimationCurve GetDefaultMixOutCurve()
		{
			return global::UnityEngine.AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
		}

		public double ToLocalTime(double time)
		{
			if (time < 0.0)
			{
				return time;
			}
			double num;
			if (IsPreExtrapolatedTime(time))
			{
				num = GetExtrapolatedTime(time - m_Start, m_PreExtrapolationMode, m_Duration);
			}
			else
			{
				bool flag = IsPostExtrapolatedTime(time);
				double num2 = m_Start;
				num = ((!flag) ? (time - num2) : GetExtrapolatedTime(time - num2, m_PostExtrapolationMode, m_Duration));
			}
			return num * timeScale + (((((uint)clipCaps >> 2) & 1) << 2 != 0) ? m_ClipIn : 0.0);
		}

		public double ToLocalTimeUnbound(double time)
		{
			return (time - m_Start) * timeScale + (((((uint)clipCaps >> 2) & 1) << 2 != 0) ? m_ClipIn : 0.0);
		}

		internal double FromLocalTimeUnbound(double time)
		{
			double num = (((((uint)clipCaps >> 2) & 1) << 2 != 0) ? m_ClipIn : 0.0);
			double num2 = timeScale;
			double num3 = m_Start;
			return (time - num) / num2 + num3;
		}

		private static double SanitizeTimeValue(double value, double defaultValue)
		{
			if ((ulong)(uint)((int)(~(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 52) & 0x7FFL)) & 0x7FF) << 52 == 0L)
			{
				global::UnityEngine.Debug.LogError("Invalid time value assigned");
				return defaultValue;
			}
			double num = kMaxTimeValue;
			return global::System.Math.Max(-num, global::System.Math.Min(num, value));
		}

		internal void SetPostExtrapolationTime(double time)
		{
			m_PostExtrapolationTime = time;
		}

		internal void SetPreExtrapolationTime(double time)
		{
			m_PreExtrapolationTime = time;
		}

		public bool IsExtrapolatedTime(double sequenceTime)
		{
			if (IsPreExtrapolatedTime(sequenceTime))
			{
				return true;
			}
			return IsPostExtrapolatedTime(sequenceTime);
		}

		public bool IsPreExtrapolatedTime(double sequenceTime)
		{
			if ((((uint)clipCaps >> 1) & 1) << 1 != 0)
			{
				if (m_PreExtrapolationMode == ClipExtrapolation.None)
				{
					return false;
				}
				double num = m_Start;
				if (!(num > sequenceTime))
				{
					return false;
				}
				return num - m_PreExtrapolationTime <= sequenceTime;
			}
			return false;
		}

		public bool IsPostExtrapolatedTime(double sequenceTime)
		{
			if ((((uint)clipCaps >> 1) & 1) << 1 != 0)
			{
				if (m_PostExtrapolationMode == ClipExtrapolation.None)
				{
					return false;
				}
				double num = m_Start;
				double num2 = m_Duration;
				if (!(num + num2 < sequenceTime))
				{
					return false;
				}
				return sequenceTime - (num + num2) < m_PostExtrapolationTime;
			}
			return false;
		}

		private static double GetExtrapolatedTime(double time, ClipExtrapolation mode, double duration)
		{
			if (duration == 0.0)
			{
				return 0.0;
			}
			switch (mode)
			{
			default:
				return time;
			case ClipExtrapolation.Loop:
				if (!(time < 0.0))
				{
					if (!(time > duration))
					{
						return time;
					}
					return global::ReSekai.Decompiler.NativeImports.fmod(time, duration);
				}
				return duration - global::ReSekai.Decompiler.NativeImports.fmod(-time, duration);
			case ClipExtrapolation.PingPong:
				return duration - global::System.Math.Abs(((!(time < 0.0)) ? global::ReSekai.Decompiler.NativeImports.fmod(time, duration + duration) : (duration + duration - global::ReSekai.Decompiler.NativeImports.fmod(-time, duration + duration))) - duration);
			case ClipExtrapolation.Hold:
				if (time < 0.0)
				{
					return 0.0;
				}
				if (!(time > duration))
				{
					return time;
				}
				return duration;
			}
		}

		public void CreateCurves(string curvesClipName)
		{
			if (!(m_AnimationCurves != null))
			{
				m_AnimationCurves = TimelineCreateUtilities.CreateAnimationClipForTrack(string.IsNullOrEmpty(curvesClipName) ? kDefaultCurvesName : curvesClipName, m_ParentTrack, isLegacy: true);
			}
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			m_Version = 1;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (m_Version > 0)
			{
				return;
			}
			double num = m_ClipIn;
			if (num > 0.0)
			{
				double num2 = m_TimeScale;
				if (num2 > 1.401298464324817E-45)
				{
					m_ClipIn = num * num2;
				}
			}
		}

		public override string ToString()
		{
			object[] array = new object[5]
			{
				m_DisplayName,
				m_Start,
				m_Start + m_Duration,
				((((uint)clipCaps >> 2) & 1) << 2 != 0) ? m_ClipIn : 0.0,
				null
			};
			TrackAsset trackAsset = m_ParentTrack;
			if (trackAsset is not null)
			{
				array[4] = trackAsset;
				return global::UnityEngine.UnityString.Format("{0} ({1:F2}, {2:F2}):{3:F2} | {4}", array);
			}
			array[4] = trackAsset;
			return global::UnityEngine.UnityString.Format("{0} ({1:F2}, {2:F2}):{3:F2} | {4}", array);
		}

		public void ConformEaseValues()
		{
			double num = m_EaseInDuration;
			double num2 = m_EaseOutDuration;
			if (num + num2 > m_Duration)
			{
				double num3 = CalculateEasingRatio(num, num2);
				double num4 = m_Duration;
				m_EaseInDuration = num3 * num4;
				m_EaseOutDuration = num4 * (1.0 - num3);
			}
		}

		private static double CalculateEasingRatio(double easeIn, double easeOut)
		{
			double kTimeEpsilon = TimeUtility.kTimeEpsilon;
			if (global::System.Math.Abs(easeIn - easeOut) < kTimeEpsilon)
			{
				return 0.5;
			}
			if (easeIn == 0.0)
			{
				return 0.0;
			}
			if (easeOut == 0.0)
			{
				return 1.0;
			}
			return easeIn / (easeIn + easeOut);
		}

		private void UpdateDirty(double oldValue, double newValue)
		{
		}
	}
}
