using System;
using System.Collections;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveStageGauge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private ChallengeLiveStageBadge badge;

		[global::UnityEngine.SerializeField]
		private UIPartsGaugeExp progressGauge;

		[global::UnityEngine.SerializeField]
		private UIPartsDeformationCharacterIcon icon;

		private int currentRank;

		private int characterId;

		private int currentPoint;

		public bool VisibleRestTextMesh
		{
			get
			{
				return progressGauge.VisibleRestTextMesh;
			}
			set
			{
				progressGauge.VisibleRestTextMesh = value;
			}
		}

		public void Setup(int characterId)
		{
			UserChallengeLiveSoloStage currentChallengeLiveSoloStages = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCurrentChallengeLiveSoloStages(characterId);
			int rank = currentChallengeLiveSoloStages.rank;
			Setup(characterId, (rank <= 1) ? 1 : rank, currentChallengeLiveSoloStages.point);
		}

		public void Setup(int characterId, int targetRank, int targetPoint)
		{
			this.characterId = characterId;
			currentPoint = targetPoint;
			currentRank = targetRank;
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CheckChallengeLivExStage(characterId, targetRank);
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int expNeedNextLv = ((!flag) ? ((IMasterChallengeLiveStage)instance.GetMasterChallengeLiveStage(characterId, targetRank)).GetNextStageChallengePoint() : ((IMasterChallengeLiveStage)instance.GetMasterChallengeLiveStageEx(characterId, targetRank)).GetNextStageChallengePoint());
			badge.Setup(targetRank, flag);
			progressGauge.Setup(targetRank, 0, targetPoint, 0, expNeedNextLv, "WORD_REST_P_VALUE");
			if (icon != null)
			{
				icon.CharacterId = characterId;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Countup(float duration, int characterId, int startRank, int startPoint, int getPoint, global::System.Threading.CancellationToken token)
		{
			Setup(characterId, startRank, startPoint);
			int challengeLiveStageTotalPoint = ChallengeLiveUtility.GetChallengeLiveStageTotalPoint(characterId, startRank, startPoint);
			int startTotalPoint = challengeLiveStageTotalPoint;
			int endTotalPoint = getPoint + challengeLiveStageTotalPoint;
			(int, int) challengeLiveStageRandAndCurrentPoint = ChallengeLiveUtility.GetChallengeLiveStageRandAndCurrentPoint(characterId, getPoint + challengeLiveStageTotalPoint);
			int endPoint = challengeLiveStageRandAndCurrentPoint.Item2;
			float sec = 0f;
			int endRank = challengeLiveStageRandAndCurrentPoint.Item1;
			float num = 0f;
			while (num < duration)
			{
				int num2 = startTotalPoint;
				int num3 = endTotalPoint;
				float num9;
				if (!(num / duration < 0f))
				{
					float num4 = num / duration;
					float num5 = 1f;
					float num6 = num4;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				float num10 = 0f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				int totalStagePoint;
				if (((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11)))))) * ((float)num3 - (float)num2) + (float)num2 == float.PositiveInfinity)
				{
					totalStagePoint = int.MinValue;
				}
				else
				{
					float num19;
					if (!(num / duration < 0f))
					{
						float num14 = num / duration;
						float num15 = 1f;
						float num16 = num14;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
					}
					else
					{
						num19 = 0f;
					}
					float num20 = 0f;
					float num21 = num19;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					float num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 > num20)) ? num20 : num21)))))) * ((float)num3 - (float)num2) + (float)num2;
					totalStagePoint = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
				}
				(int, int) challengeLiveStageRandAndCurrentPoint2 = ChallengeLiveUtility.GetChallengeLiveStageRandAndCurrentPoint(characterId, totalStagePoint);
				Setup(characterId, challengeLiveStageRandAndCurrentPoint2.Item1, challengeLiveStageRandAndCurrentPoint2.Item2);
				if (token.IsCancellationRequested)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
				float num25 = sec;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				sec = num25 + deltaTime;
				num = num25 + deltaTime;
			}
			Setup(characterId, endRank, endPoint);
		}

		public global::System.Collections.IEnumerator AddCountUp(int getPoint, float duration, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			Setup(characterId, currentRank, currentPoint);
			int num = ChallengeLiveUtility.GetChallengeLiveStageTotalPoint(characterId, currentRank, currentPoint);
			int startTotalPoint = num;
			int endTotalPoint = getPoint + num;
			(int, int) challengeLiveStageRandAndCurrentPoint = ChallengeLiveUtility.GetChallengeLiveStageRandAndCurrentPoint(characterId, getPoint + num);
			int endPoint = challengeLiveStageRandAndCurrentPoint.Item2;
			float sec = 0f;
			int endRank = challengeLiveStageRandAndCurrentPoint.Item1;
			float num2 = 0f;
			while (num2 < duration)
			{
				int num3 = startTotalPoint;
				int num4 = endTotalPoint;
				int num5 = characterId;
				float num11;
				if (!(num2 / duration < 0f))
				{
					float num6 = num2 / duration;
					float num7 = 1f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					num11 = 0f;
				}
				float num12 = 0f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				int totalStagePoint;
				if (((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 > num12)) ? num12 : num13)))))) * ((float)num4 - (float)num3) + (float)num3 == float.PositiveInfinity)
				{
					totalStagePoint = int.MinValue;
				}
				else
				{
					float num21;
					if (!(num2 / duration < 0f))
					{
						float num16 = num2 / duration;
						float num17 = 1f;
						float num18 = num16;
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
						uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
					}
					else
					{
						num21 = 0f;
					}
					float num22 = 0f;
					float num23 = num21;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					float num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 & num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 > num22)) ? num22 : num23)))))) * ((float)num4 - (float)num3) + (float)num3;
					totalStagePoint = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
				}
				(int, int) challengeLiveStageRandAndCurrentPoint2 = ChallengeLiveUtility.GetChallengeLiveStageRandAndCurrentPoint(num5, totalStagePoint);
				Setup(characterId, challengeLiveStageRandAndCurrentPoint2.Item1, challengeLiveStageRandAndCurrentPoint2.Item2);
				if (token.IsCancellationRequested)
				{
					break;
				}
				yield return null;
				float num27 = sec;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				sec = num27 + deltaTime;
				num2 = num27 + deltaTime;
			}
			Setup(characterId, endRank, endPoint);
		}
	}
}
