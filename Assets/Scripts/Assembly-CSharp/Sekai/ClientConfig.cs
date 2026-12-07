using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public static class ClientConfig
	{
		public static class Advertisement
		{
			public static int LoadRetryDelayMaxExponent
			{
				get
				{
					if (IntConfigs.TryGetValue(108, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(108)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class Archive
		{
			public static float CardViewPinchOutMaxScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(56, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(56)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CardViewPinchOutMinScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(57, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(57)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float ArchiveStampPinchOutMaxScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(58, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(58)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float ArchiveStampPinchOutMinScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(59, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(59)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class Area
		{
			public static int WorldMapBgmAreaId
			{
				get
				{
					if (IntConfigs.TryGetValue(43, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(43)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class AssetBundle
		{
			public static string AssetBundleCompareType
			{
				get
				{
					if (StringConfigs.TryGetValue(47, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(47)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string SecondaryDownloadTarget
			{
				get
				{
					if (StringConfigs.TryGetValue(150, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(150)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static bool IsSecondaryDownload
			{
				get
				{
					if (BoolConfigs.TryGetValue(164, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(164)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}
		}

		public static class CheerfulCarnival
		{
			public static int MatchingScaleUpSecond
			{
				get
				{
					if (IntConfigs.TryGetValue(52, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(52)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MoveSameTeamMatchCount
			{
				get
				{
					if (IntConfigs.TryGetValue(53, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(53)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static bool CheerfulUdpOptionsEnabled
			{
				get
				{
					if (BoolConfigs.TryGetValue(216, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(216)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}

			public static float LivePhaseTransitionTimeout
			{
				get
				{
					if (FloatConfigs.TryGetValue(219, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(219)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class Contact
		{
			public static string SupportFormAddress
			{
				get
				{
					if (StringConfigs.TryGetValue(115, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(115)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string SupportInheritFormAddress
			{
				get
				{
					if (StringConfigs.TryGetValue(116, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(116)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string SupportMessageFormAddress
			{
				get
				{
					if (StringConfigs.TryGetValue(117, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(117)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}
		}

		public static class CultureInfo
		{
			public static string CultureInfoType
			{
				get
				{
					if (StringConfigs.TryGetValue(51, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(51)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}
		}

		public static class Diarkis
		{
			public static int RequestTimeStampCount
			{
				get
				{
					if (IntConfigs.TryGetValue(41, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(41)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int WaitFrameCountPerTimeStampRequest
			{
				get
				{
					if (IntConfigs.TryGetValue(42, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(42)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class FreeLive
		{
			public static int TutorialSlideShowLevel
			{
				get
				{
					if (IntConfigs.TryGetValue(8, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(8)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class Gacha
		{
			public static float DefaultGachaBonusPointRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(113, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(113)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PaidGachaBonusPointRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(114, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(114)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static bool ShowsCustomProfileCollectionAnnotation
			{
				get
				{
					if (BoolConfigs.TryGetValue(159, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(159)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}
		}

		public static class Inventory
		{
			public static float PamphletPinchOutMaxScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(48, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(48)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PamphletPinchOutMinScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(50, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(50)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class Live
		{
			public static float SpriteAnchorSizeOffset
			{
				get
				{
					if (FloatConfigs.TryGetValue(34, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(34)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int InvalidateOnlineLiveDelayTimeMs
			{
				get
				{
					if (IntConfigs.TryGetValue(44, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(44)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CustomNoteSkinCount
			{
				get
				{
					if (IntConfigs.TryGetValue(79, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(79)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int AnotherCutInUnlockMasterRank
			{
				get
				{
					if (IntConfigs.TryGetValue(82, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(82)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int DifferentTypeBonusCount1Rate
			{
				get
				{
					if (IntConfigs.TryGetValue(83, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(83)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int DifferentTypeBonusCount2Rate
			{
				get
				{
					if (IntConfigs.TryGetValue(84, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(84)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int DifferentTypeBonusCount3Rate
			{
				get
				{
					if (IntConfigs.TryGetValue(85, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(85)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int DifferentTypeBonusCount4Rate
			{
				get
				{
					if (IntConfigs.TryGetValue(86, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(86)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int DifferentTypeBonusCount5Rate
			{
				get
				{
					if (IntConfigs.TryGetValue(87, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(87)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CustomNoteSeCount
			{
				get
				{
					if (IntConfigs.TryGetValue(80, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(80)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NoteLineSplitMeshCount
			{
				get
				{
					if (IntConfigs.TryGetValue(209, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(209)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NoteLinePoolMultiplier
			{
				get
				{
					if (IntConfigs.TryGetValue(211, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(211)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class Live2D
		{
			public static bool ValidMaskTextureRepair
			{
				get
				{
					if (BoolConfigs.TryGetValue(204, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(204)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}
		}

		public static class MultiLive
		{
			public static float ResultAutoDisconnectTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(60, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(60)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float AutoDisconnectTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(70, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(70)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int EnabledAutoDisconnectCountDownTimer
			{
				get
				{
					if (IntConfigs.TryGetValue(71, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(71)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MultiLiveRoomTTL
			{
				get
				{
					if (IntConfigs.TryGetValue(181, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(181)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CustomLiveRoomTTL
			{
				get
				{
					if (IntConfigs.TryGetValue(182, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(182)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static bool EnabledCountDownFallbackTimer
			{
				get
				{
					if (BoolConfigs.TryGetValue(227, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(227)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}

			public static float CountDownFallbackTimerMarginSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(228, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(228)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class MusicCacheNum
		{
			public static int MusicCacheNum1
			{
				get
				{
					if (IntConfigs.TryGetValue(138, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(138)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MusicCacheNum2
			{
				get
				{
					if (IntConfigs.TryGetValue(139, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(139)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MusicCacheNum3
			{
				get
				{
					if (IntConfigs.TryGetValue(140, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(140)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class MusicScoreMaker
		{
			public static int AutoSaveMusicScoreLimit
			{
				get
				{
					if (IntConfigs.TryGetValue(185, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(185)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LevelDesignRangeEndNumerator
			{
				get
				{
					if (IntConfigs.TryGetValue(186, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(186)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LevelDesignRangeEndDenominator
			{
				get
				{
					if (IntConfigs.TryGetValue(187, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(187)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float LevelDesignRatioEasy
			{
				get
				{
					if (FloatConfigs.TryGetValue(188, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(188)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float LevelDesignRatioNormal
			{
				get
				{
					if (FloatConfigs.TryGetValue(189, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(189)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float LevelDesignRatioHard
			{
				get
				{
					if (FloatConfigs.TryGetValue(190, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(190)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float LevelDesignRatioExpert
			{
				get
				{
					if (FloatConfigs.TryGetValue(191, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(191)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int LevelDesignRangeEndOffset
			{
				get
				{
					if (IntConfigs.TryGetValue(192, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(192)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LevelDesignRangeStartNumerator
			{
				get
				{
					if (IntConfigs.TryGetValue(193, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(193)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LevelDesignRangeStartDenominator
			{
				get
				{
					if (IntConfigs.TryGetValue(194, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(194)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LevelDesignRangeStartOffset
			{
				get
				{
					if (IntConfigs.TryGetValue(195, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(195)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float JudgmentNoteGapThresholdSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(196, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(196)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float JudgmentNoteGapExcludeMarginSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(197, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(197)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NoteDensityWindowSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(198, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(198)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int NoteDensityThresholdCount
			{
				get
				{
					if (IntConfigs.TryGetValue(199, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(199)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int ComboCountMaximum
			{
				get
				{
					if (IntConfigs.TryGetValue(200, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(200)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float ScoreCalculateFactor
			{
				get
				{
					if (FloatConfigs.TryGetValue(201, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(201)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int MusicScoreIdMinLength
			{
				get
				{
					if (IntConfigs.TryGetValue(202, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(202)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MusicScoreIdMaxLength
			{
				get
				{
					if (IntConfigs.TryGetValue(203, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(203)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int ComboCountMinimumValue
			{
				get
				{
					if (IntConfigs.TryGetValue(205, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(205)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float NoteChangeRateThreshold
			{
				get
				{
					if (FloatConfigs.TryGetValue(206, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(206)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int NoteTicksTolerance
			{
				get
				{
					if (IntConfigs.TryGetValue(207, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(207)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int TapNotesMinimumCount
			{
				get
				{
					if (IntConfigs.TryGetValue(208, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(208)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NoteLineSplitMeshCount
			{
				get
				{
					if (IntConfigs.TryGetValue(210, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(210)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NoteLinePoolMultiplier
			{
				get
				{
					if (IntConfigs.TryGetValue(212, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(212)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LongNoteLinePoolCount
			{
				get
				{
					if (IntConfigs.TryGetValue(213, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(213)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float LongNoteSegmentLength
			{
				get
				{
					if (FloatConfigs.TryGetValue(214, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(214)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int LongNoteMeshOverflowThreshold
			{
				get
				{
					if (IntConfigs.TryGetValue(215, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(215)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class Mysekai
		{
			public static float FieldCameraConfigAddDistanceRatio
			{
				get
				{
					if (FloatConfigs.TryGetValue(65, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(65)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float FieldCameraConfigMoveLookAtRatio
			{
				get
				{
					if (FloatConfigs.TryGetValue(66, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(66)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float SiteTransitionApexHeight
			{
				get
				{
					if (FloatConfigs.TryGetValue(67, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(67)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float SiteTransitionMoveSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(68, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(68)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int InvisibleGridCount
			{
				get
				{
					if (IntConfigs.TryGetValue(69, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(69)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float MysekaiHarvestObjectPunchX
			{
				get
				{
					if (FloatConfigs.TryGetValue(74, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(74)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float MysekaiHarvestObjectPunchDuration
			{
				get
				{
					if (FloatConfigs.TryGetValue(75, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(75)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int MysekaiHarvestObjectPunchVibrato
			{
				get
				{
					if (IntConfigs.TryGetValue(76, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(76)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float MysekaiNormalMoveScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(77, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(77)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float MysekaiHarvestMoveScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(78, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(78)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float HarvestAPIInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(81, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(81)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float ToolAlertRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(88, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(88)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DropItemApproachSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(89, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(89)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DropItemApproachDistance
			{
				get
				{
					if (FloatConfigs.TryGetValue(90, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(90)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float BoostStaminaAnimationSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(91, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(91)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float StaminaUIAnimationAwaitTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(92, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(92)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int FixtureTagMaxListCellCount
			{
				get
				{
					if (IntConfigs.TryGetValue(94, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(94)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float MysekaiDashSpeedRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(95, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(95)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int PhotoShotHideAreaTileCount
			{
				get
				{
					if (IntConfigs.TryGetValue(96, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(96)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float PhotoShotCameraMoveScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(97, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(97)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static string DefaultMyRoomAssetBundleName
			{
				get
				{
					if (StringConfigs.TryGetValue(98, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(98)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string MyRoomFloorAssetName
			{
				get
				{
					if (StringConfigs.TryGetValue(99, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(99)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string MyRoomWallAppearanceAssetName
			{
				get
				{
					if (StringConfigs.TryGetValue(100, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(100)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static float PhotoAlbumPreviewMinPinchScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(101, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(101)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PhotoAlbumPreviewMaxPinchScale
			{
				get
				{
					if (FloatConfigs.TryGetValue(102, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(102)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PhotoAlbumPreviewPinchScaleOffsetRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(103, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(103)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCTalkRadius
			{
				get
				{
					if (FloatConfigs.TryGetValue(104, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(104)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int MyRoomDefaultFloorAppearanceId
			{
				get
				{
					if (IntConfigs.TryGetValue(105, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(105)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MyRoomDefaultWallAppearanceId
			{
				get
				{
					if (IntConfigs.TryGetValue(106, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(106)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CommunicationWhileDoingWaitTime
			{
				get
				{
					if (IntConfigs.TryGetValue(107, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(107)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NPCAvatarAITalkTypeCommonWeight
			{
				get
				{
					if (IntConfigs.TryGetValue(109, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(109)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NPCAvatarAITalkTypeCommonFixtureWeight
			{
				get
				{
					if (IntConfigs.TryGetValue(110, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(110)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NPCAvatarAITalkTypeCommunicationWhileDoingWaitWeight
			{
				get
				{
					if (IntConfigs.TryGetValue(111, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(111)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int NPCAvatarAITalkTypeNoneTalkWeight
			{
				get
				{
					if (IntConfigs.TryGetValue(112, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(112)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int DefaultHouseFixtureId
			{
				get
				{
					if (IntConfigs.TryGetValue(118, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(118)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int HighPriorityReactionPercent
			{
				get
				{
					if (IntConfigs.TryGetValue(119, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(119)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float PaperAirplaneToTreasureBoxChangeTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(120, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(120)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CharacterCommunicationRefreshTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(121, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(121)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CharacterCommunicationDistance
			{
				get
				{
					if (FloatConfigs.TryGetValue(122, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(122)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CharacterChangeSiteIntervalSecond
			{
				get
				{
					if (FloatConfigs.TryGetValue(123, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(123)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CharacterChangeSiteRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(124, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(124)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int MissionGoods
			{
				get
				{
					if (IntConfigs.TryGetValue(126, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(126)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MissionCanvas
			{
				get
				{
					if (IntConfigs.TryGetValue(127, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(127)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MissionSecretShop
			{
				get
				{
					if (IntConfigs.TryGetValue(128, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(128)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MissionPhoto
			{
				get
				{
					if (IntConfigs.TryGetValue(129, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(129)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float HarvestObjectScaleMin
			{
				get
				{
					if (FloatConfigs.TryGetValue(130, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(130)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float HarvestObjectScaneMax
			{
				get
				{
					if (FloatConfigs.TryGetValue(131, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(131)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float HarvestCameraShake
			{
				get
				{
					if (FloatConfigs.TryGetValue(133, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(133)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CharacterOverlapTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(134, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(134)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float CharacterOverlapDistance
			{
				get
				{
					if (FloatConfigs.TryGetValue(135, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(135)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int GuestLeaveTimer
			{
				get
				{
					if (IntConfigs.TryGetValue(136, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(136)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static string MyRoomDoorAppearanceAssetName
			{
				get
				{
					if (StringConfigs.TryGetValue(137, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(137)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static float NPCMoveRestDistance
			{
				get
				{
					if (FloatConfigs.TryGetValue(141, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(141)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryFixtureTalkPercent
			{
				get
				{
					if (FloatConfigs.TryGetValue(142, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(142)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryNoneTalkFixtureActionPercent
			{
				get
				{
					if (FloatConfigs.TryGetValue(143, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(143)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryTalk1Wight
			{
				get
				{
					if (FloatConfigs.TryGetValue(144, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(144)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryTalk2Wight
			{
				get
				{
					if (FloatConfigs.TryGetValue(145, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(145)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryTalk3Wight
			{
				get
				{
					if (FloatConfigs.TryGetValue(146, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(146)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryTalk4Wight
			{
				get
				{
					if (FloatConfigs.TryGetValue(147, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(147)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryAlreadyReadFixtureTalkPercentWhenHasNotRead
			{
				get
				{
					if (FloatConfigs.TryGetValue(148, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(148)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float NPCLotteryAlreadyReadFixtureTalkPercent
			{
				get
				{
					if (FloatConfigs.TryGetValue(149, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(149)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float SearchRandomPositionContinueRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(151, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(151)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int CharacterRandomMoveMinDistance
			{
				get
				{
					if (IntConfigs.TryGetValue(152, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(152)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float CharacterFixtureMoveOffset
			{
				get
				{
					if (FloatConfigs.TryGetValue(153, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(153)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int CharacterRandomMoveMaxDistance
			{
				get
				{
					if (IntConfigs.TryGetValue(154, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(154)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CharacterRandomMoveMinDistanceInRoom
			{
				get
				{
					if (IntConfigs.TryGetValue(155, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(155)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CharacterRandomMoveMaxDistanceInRoom
			{
				get
				{
					if (IntConfigs.TryGetValue(156, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(156)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int CharacterGateActionElapsedTime
			{
				get
				{
					if (IntConfigs.TryGetValue(157, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(157)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MissionSketch
			{
				get
				{
					if (IntConfigs.TryGetValue(158, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(158)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int ConvertStartConfirmRemainingDaysUntilPassExpirationWarning
			{
				get
				{
					if (IntConfigs.TryGetValue(160, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(160)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int TextureMipmapStreamingMemoryBudgetLowDevice
			{
				get
				{
					if (IntConfigs.TryGetValue(161, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(161)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int TextureMipmapStreamingMemoryBudgetMiddleDevice
			{
				get
				{
					if (IntConfigs.TryGetValue(162, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(162)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int MysekaiHousingCompetitionForceLotteryCoolTimeSeconds
			{
				get
				{
					if (IntConfigs.TryGetValue(163, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(163)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float MinBirthdayDeliveryCostCountPerSecond
			{
				get
				{
					if (FloatConfigs.TryGetValue(166, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(166)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float MaxBirthdayDeliveryCostCountPerSecond
			{
				get
				{
					if (FloatConfigs.TryGetValue(167, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(167)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float BirthdayDeliveryCostCountAcceleration
			{
				get
				{
					if (FloatConfigs.TryGetValue(168, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(168)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DeliveryGatherAPIInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(169, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(169)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int DeliveryPhenomenaId
			{
				get
				{
					if (IntConfigs.TryGetValue(170, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(170)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static string DeliveryPhenomenaAssetBundleName
			{
				get
				{
					if (StringConfigs.TryGetValue(171, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(171)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static float DeliveryPlaceAnimationSeparateTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(172, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(172)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DeliveryHonorRewardDialogShowTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(173, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(173)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int MaxSiteLoadCount
			{
				get
				{
					if (IntConfigs.TryGetValue(174, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(174)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float DeliveryHonorRewardCameraDistance
			{
				get
				{
					if (FloatConfigs.TryGetValue(175, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(175)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int HarvestDropDelayItemCount
			{
				get
				{
					if (IntConfigs.TryGetValue(176, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(176)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int BirthdayDeliveryStartWaitFrame
			{
				get
				{
					if (IntConfigs.TryGetValue(177, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(177)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float BulkHarvestChargeTimeRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(220, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(220)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float BulkHarvestChargeTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(222, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(222)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float ShowBulkHarvestRewardDialogTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(223, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(223)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static string BulkHarvestRewardAcbFileName
			{
				get
				{
					if (StringConfigs.TryGetValue(224, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(224)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string BulkHarvestRewardCueFileName
			{
				get
				{
					if (StringConfigs.TryGetValue(225, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(225)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static float PlayBulkHarvestRewardSETime
			{
				get
				{
					if (FloatConfigs.TryGetValue(226, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(226)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class RankLive
		{
			public static float MatchLoadingBeltSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(28, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(28)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int FixOpponentTimer
			{
				get
				{
					if (IntConfigs.TryGetValue(29, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(29)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int FixOpponentTimerWarning
			{
				get
				{
					if (IntConfigs.TryGetValue(30, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(30)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LiveMaxGaugeScore
			{
				get
				{
					if (IntConfigs.TryGetValue(31, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(31)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LiveHalfGaugeScore
			{
				get
				{
					if (IntConfigs.TryGetValue(32, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(32)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float LiveSuperLeadEffectRatio
			{
				get
				{
					if (FloatConfigs.TryGetValue(33, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(33)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float LiveUpdateDiffScoreWaitTimeSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(35, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(35)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int ShouldReliableSendPlayerInfoCount
			{
				get
				{
					if (IntConfigs.TryGetValue(36, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(36)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float CheckSendPlayerInfoPerSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(37, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(37)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int FinalConfirmationTimer
			{
				get
				{
					if (IntConfigs.TryGetValue(38, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(38)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int FinalConfirmationWarnTimer
			{
				get
				{
					if (IntConfigs.TryGetValue(39, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(39)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float LiveSendPlayerInfoIntervalSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(40, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(40)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float MatchingControllerHeatBeatRate
			{
				get
				{
					if (FloatConfigs.TryGetValue(45, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(45)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class RankMatch
		{
			public static float MoveOrScaleUpDurationInSec
			{
				get
				{
					if (FloatConfigs.TryGetValue(23, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(23)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class Resource
		{
			public static int SpecialSkillPracticeTicketId
			{
				get
				{
					if (IntConfigs.TryGetValue(132, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(132)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class Scenario
		{
			public static int LoadCharacterPoolSize
			{
				get
				{
					if (IntConfigs.TryGetValue(55, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(55)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int LeaveCharacterEpisodeId
			{
				get
				{
					if (IntConfigs.TryGetValue(125, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(125)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static bool IsMemoryLeakFixEnabled
			{
				get
				{
					if (BoolConfigs.TryGetValue(217, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(217)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}
		}

		public static class Shop
		{
			public static int ShopColorfulPassTier1TabItemId
			{
				get
				{
					if (IntConfigs.TryGetValue(61, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(61)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int ShopColorfulPassTier2TabItemId
			{
				get
				{
					if (IntConfigs.TryGetValue(62, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(62)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int ShopColorfulPassTier3TabItemId
			{
				get
				{
					if (IntConfigs.TryGetValue(63, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(63)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static string CrystalShopExternalLinkURL
			{
				get
				{
					if (StringConfigs.TryGetValue(165, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(165)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static bool IsValidOfficialStoreLinkForiOS
			{
				get
				{
					if (BoolConfigs.TryGetValue(178, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(178)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}

			public static bool IsValidOfficialStoreLinkForAndroid
			{
				get
				{
					if (BoolConfigs.TryGetValue(179, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(179)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}

			public static int OfficialStoreHomeBannerId
			{
				get
				{
					if (IntConfigs.TryGetValue(180, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(180)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static bool IsValidOfficialStoreLinkForHomeBanneriOS
			{
				get
				{
					if (BoolConfigs.TryGetValue(183, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(183)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}

			public static bool IsValidOfficialStoreLinkForHomeBannerAndroid
			{
				get
				{
					if (BoolConfigs.TryGetValue(184, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(184)に該当するConfigがBoolConfigs内に見つかりません");
					return false;
				}
			}
		}

		public static class SoloLive
		{
			public static float ShuffleSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(12, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(12)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float ShuffleStopSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(13, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(13)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float ShuffleTimeout
			{
				get
				{
					if (FloatConfigs.TryGetValue(19, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(19)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class StreamingLive
		{
			public static float DuckingThresholdDB
			{
				get
				{
					if (FloatConfigs.TryGetValue(3, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(3)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DuckingReleaseCalcTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(4, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(4)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DuckingStartFadeTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(5, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(5)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DuckingReleaseFadeTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(6, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(6)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float DuckingAfterVolume
			{
				get
				{
					if (FloatConfigs.TryGetValue(7, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(7)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int PenlightTalkStampViewRate
			{
				get
				{
					if (IntConfigs.TryGetValue(11, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(11)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float PenlightTalkResultAggregationInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(14, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(14)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PenlightTalkSendSelectionInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(15, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(15)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float OperationMessageSwitchDelay
			{
				get
				{
					if (FloatConfigs.TryGetValue(16, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(16)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PenlightTalkStopWaitDuration
			{
				get
				{
					if (FloatConfigs.TryGetValue(17, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(17)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PenlightTalkStopResetDuration
			{
				get
				{
					if (FloatConfigs.TryGetValue(18, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(18)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PenlightTalkSendRoomPropertyInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(20, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(20)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static string LiveGroupNamePaid
			{
				get
				{
					if (StringConfigs.TryGetValue(21, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(21)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static string LiveGroupNameFree
			{
				get
				{
					if (StringConfigs.TryGetValue(22, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(22)に該当するConfigがStringConfigs内に見つかりません");
					return null;
				}
			}

			public static float StampShowMaxRadius
			{
				get
				{
					if (FloatConfigs.TryGetValue(26, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(26)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int ScreenShotWidth
			{
				get
				{
					if (IntConfigs.TryGetValue(46, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(46)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float NoticeGroupSyncInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(49, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(49)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float MoveRoomTimeout
			{
				get
				{
					if (FloatConfigs.TryGetValue(54, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(54)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float PlayerAvatarMaxSpeed
			{
				get
				{
					if (FloatConfigs.TryGetValue(93, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(93)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static class StreamingLiveTicketShop
		{
			public static int ShowRibbon
			{
				get
				{
					if (IntConfigs.TryGetValue(1, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(1)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class UserProfile
		{
			public static int StoryFavoriteMax
			{
				get
				{
					if (IntConfigs.TryGetValue(64, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(64)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}
		}

		public static class VirtualLive
		{
			public static int ScreenShotWidth
			{
				get
				{
					if (IntConfigs.TryGetValue(2, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(2)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float AvatarFadeDistanceFar
			{
				get
				{
					if (FloatConfigs.TryGetValue(9, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(9)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float AvatarFadeDistanceNear
			{
				get
				{
					if (FloatConfigs.TryGetValue(10, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(10)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static float TerminateReconnectInterval
			{
				get
				{
					if (FloatConfigs.TryGetValue(24, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(24)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}

			public static int TerminateReconnectCount
			{
				get
				{
					if (IntConfigs.TryGetValue(25, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(25)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int VirtualLiveItemSendTempLimitTime
			{
				get
				{
					if (IntConfigs.TryGetValue(72, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(72)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static int VirtualLiveItemSendIntervalTime
			{
				get
				{
					if (IntConfigs.TryGetValue(73, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(73)に該当するConfigがIntConfigs内に見つかりません");
					return 0;
				}
			}

			public static float VirtualLiveItemCommitIntervalTime
			{
				get
				{
					if (FloatConfigs.TryGetValue(221, out var value))
					{
						return value;
					}
					global::UnityEngine.Debug.LogError("id(221)に該当するConfigがFloatConfigs内に見つかりません");
					return 0f;
				}
			}
		}

		public static global::System.Collections.Generic.Dictionary<int, int> IntConfigs { get; set; } = new global::System.Collections.Generic.Dictionary<int, int>();

		public static global::System.Collections.Generic.Dictionary<int, float> FloatConfigs { get; set; } = new global::System.Collections.Generic.Dictionary<int, float>();

		public static global::System.Collections.Generic.Dictionary<int, string> StringConfigs { get; set; } = new global::System.Collections.Generic.Dictionary<int, string>();

		public static global::System.Collections.Generic.Dictionary<int, bool> BoolConfigs { get; set; } = new global::System.Collections.Generic.Dictionary<int, bool>();
	}
}
