using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsGaugeExp : global::UnityEngine.MonoBehaviour
	{
		public class SetupData
		{
			public int StartLevel { get; }

			public int StartTotalExp { get; }

			public int AfterTotalExp { get; }

			public int MaxLevel { get; }

			public string RestWordingKey { get; }

			public SetupData(int startLevel, int startTotalExp, int afterTotalExp, int maxLevel, string restWordingKey = "MSG_REST_VALUE")
			{
				RestWordingKey = restWordingKey;
				StartLevel = startLevel;
				StartTotalExp = startTotalExp;
				AfterTotalExp = afterTotalExp;
				MaxLevel = maxLevel;
			}
		}

		public struct GaugeLevelData
		{
			public int Level;

			public int TotalExp;

			public GaugeLevelData(int level, int totalExp)
			{
				this.Level = level;
				this.TotalExp = totalExp;
			}
		}

		public class EaseInfo
		{
			public float Duration { get; }

			public global::DG.Tweening.Ease Ease { get; }

			public global::System.Action OnFinished { get; }

			public EaseInfo(float duration, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear, global::System.Action onFinished = null)
			{
				OnFinished = onFinished;
				Duration = duration;
				Ease = ease;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsGauge gauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText restText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh restTextMesh;

		public bool VisibleRestTextMesh
		{
			get
			{
				if (restTextMesh != null)
				{
					return restTextMesh.gameObject.activeSelf;
				}
				return false;
			}
			set
			{
				restTextMesh?.gameObject.SetActive(value);
			}
		}

		public void Setup(int lvNow, int expNow, string levelType)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType).Max((MasterLevel x) => x.level);
			MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType, lvNow);
			MasterLevel masterLevel2 = ((num > lvNow) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType, lvNow + 1) : masterLevel);
			int totalExp = masterLevel.totalExp;
			Setup(lvNow, num, totalExp + expNow, totalExp, masterLevel2.totalExp);
		}

		public void Setup(int lvNow, int expNow, int lvMax, string levelType)
		{
			MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType, lvNow);
			MasterLevel masterLevel2 = ((lvNow < lvMax) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType, lvNow + 1) : masterLevel);
			int totalExp = masterLevel.totalExp;
			Setup(lvNow, lvMax, totalExp + expNow, totalExp, masterLevel2.totalExp);
		}

		public void Setup(int lvNow, int lvMax, int afterTotalExp, int expNeedNowLv, int expNeedNextLv)
		{
			Setup(lvNow, lvMax, afterTotalExp, expNeedNowLv, expNeedNextLv, "MSG_REST_VALUE");
		}

		public void Setup(int lvNow, int lvMax, int afterTotalExp, int expNeedNowLv, int expNeedNextLv, string restWordingKey)
		{
			UIPartsGauge uIPartsGauge = gauge;
			if (lvNow == lvMax)
			{
				uIPartsGauge.Setup(0, 1);
				if (restText != null)
				{
					restText.SetWordingText("WORD_MAX");
				}
				else if (restTextMesh != null)
				{
					restTextMesh.SetWordingText("WORD_MAX");
				}
				return;
			}
			uIPartsGauge.Setup(afterTotalExp - expNeedNowLv, expNeedNextLv - expNeedNowLv);
			if (restText != null)
			{
				global::Sekai.UI.CustomText customText = restText;
				object[] array = new object[1];
				object obj = expNeedNextLv - afterTotalExp;
				if (obj != null)
				{
					array[0] = obj;
					customText.SetWordingText(restWordingKey, array);
				}
				else
				{
					array[0] = obj;
					customText.SetWordingText(restWordingKey, array);
				}
			}
			else if (restTextMesh != null)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = restTextMesh;
				object[] array2 = new object[1];
				object obj2 = expNeedNextLv - afterTotalExp;
				if (obj2 != null)
				{
					array2[0] = obj2;
					customTextMesh.SetWordingText(restWordingKey, array2);
				}
				else
				{
					array2[0] = obj2;
					customTextMesh.SetWordingText(restWordingKey, array2);
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(UpdateExpResult updateExpResult, EaseInfo easeInfo, string levelType, global::System.Action<int> onRankUp, global::System.Threading.CancellationToken token, string restWordingKey = "MSG_REST_VALUE")
		{
			await SetupAsync(new SetupData(updateExpResult.beforeLevel, updateExpResult.beforeTotalExp, updateExpResult.afterTotalExp, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType).Max((MasterLevel x) => x.level), restWordingKey), easeInfo, levelType, onRankUp, token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(SetupData setupData, EaseInfo easeInfo, string levelType, global::System.Action<int> onRankUp, global::System.Threading.CancellationToken token)
		{
			await SetupAsync(setupData, easeInfo, LevelUtility.GetLvFromTotalExp(levelType, setupData.AfterTotalExp), (int level) =>
			{
				MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType, level);
				int num;
				int num2;
				int num3;
				int num4;
				if (masterLevel != null)
				{
					num = masterLevel.level;
					num2 = masterLevel.totalExp;
					num3 = 0;
					num4 = 0;
				}
				else
				{
					global::CP.LogUtility.LogError($"MasterLevel is null. level: {level}");
					num = 0;
					num3 = 0;
					num4 = 0;
					num2 = 0;
				}
				return new GaugeLevelData
				{
					Level = (num | num3),
					TotalExp = (num4 | num2)
				};
			}, (int level) =>
			{
				MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType, level + 1);
				int num;
				int num2;
				int num3;
				int num4;
				if (masterLevel != null)
				{
					num = masterLevel.level;
					num2 = masterLevel.totalExp;
					num3 = 0;
					num4 = 0;
				}
				else
				{
					global::CP.LogUtility.LogError($"MasterLevel is null. level: {level + 1}");
					num = 0;
					num3 = 0;
					num4 = 0;
					num2 = 0;
				}
				return new GaugeLevelData
				{
					Level = (num | num3),
					TotalExp = (num4 | num2)
				};
			}, onRankUp, token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(SetupData setupData, EaseInfo easeInfo, int afterLevel, global::System.Func<int, global::Sekai.UIPartsGaugeExp.GaugeLevelData> getCurrentGaugeLevelData, global::System.Func<int, global::Sekai.UIPartsGaugeExp.GaugeLevelData> getNextGaugeLevelData, global::System.Action<int> onRankUp, global::System.Threading.CancellationToken token)
		{
			int startLevel = setupData.StartLevel;
			if (startLevel == setupData.MaxLevel)
			{
				SetMaxLevelView();
				return;
			}
			float duration = easeInfo.Duration;
			EaseInfo splitEaseInfo = new EaseInfo(ease: easeInfo.Ease, onFinished: easeInfo.OnFinished, duration: duration / (float)(afterLevel - startLevel + 1));
			SetupData setupData2 = setupData;
			int num = setupData2.StartLevel;
			int num2 = setupData2.StartTotalExp;
			int currentLevel = num;
			int num3 = 0;
			int num4 = 0;
			while (true)
			{
				if (num < setupData2.MaxLevel)
				{
					GaugeLevelData gaugeLevelData = getCurrentGaugeLevelData(num);
					GaugeLevelData gaugeLevelData2 = getNextGaugeLevelData(currentLevel);
					GaugeLevelData nextGaugeLevelData = gaugeLevelData2;
					int requiredTotalExpToLevelUp = gaugeLevelData2.TotalExp;
					int afterTotalExp = setupData.AfterTotalExp;
					int max = gaugeLevelData2.TotalExp - gaugeLevelData.TotalExp;
					int targetTotalExp = ((afterTotalExp >= gaugeLevelData2.TotalExp) ? gaugeLevelData2.TotalExp : afterTotalExp);
					int to = ((afterTotalExp >= gaugeLevelData2.TotalExp) ? gaugeLevelData2.TotalExp : afterTotalExp) - gaugeLevelData.TotalExp;
					await IncreaseExpGaugeAsync(token: token, easeInfo: splitEaseInfo, restWordingKey: setupData.RestWordingKey, from: num2 - gaugeLevelData.TotalExp, to: ((afterTotalExp >= gaugeLevelData2.TotalExp) ? gaugeLevelData2.TotalExp : afterTotalExp) - gaugeLevelData.TotalExp, max: gaugeLevelData2.TotalExp - gaugeLevelData.TotalExp).SuppressCancellationThrow();
					num3 = to;
					num4 = max;
					if (num4 <= num3)
					{
						if (onRankUp != null)
						{
							onRankUp(nextGaugeLevelData.Level);
							num3 = to;
							num4 = max;
						}
					}
					int num5 = currentLevel;
					int num6 = requiredTotalExpToLevelUp;
					num2 = targetTotalExp;
					currentLevel = num5 + 1;
					if (num2 < num6)
					{
						break;
					}
					setupData2 = setupData;
					num = num5 + 1;
					continue;
				}
				SetMaxLevelView();
				break;
			}
			UpdateView(num3, num4, setupData.RestWordingKey, false);
		}

		public void SetMaxLevelView()
		{
			gauge.Setup(0, 1);
			if (restText != null)
			{
				restText.SetWordingText("WORD_MAX");
			}
			else if (restTextMesh != null)
			{
				restTextMesh.SetWordingText("WORD_MAX");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask IncreaseExpGaugeAsync(int from, int to, int max, string restWordingKey, EaseInfo easeInfo, global::System.Threading.CancellationToken token)
		{
			await global::DG.Tweening.DOVirtual.Float(0f, 1f, easeInfo.Duration, (float t) =>
			{
				UIPartsGaugeExp uIPartsGaugeExp = this;
				int num = from;
				int num2 = to;
				string restWordingKey2 = restWordingKey;
				int maxPoint = max;
				int currentPoint;
				if ((float)(num2 - num) * t + (float)num == float.PositiveInfinity)
				{
					currentPoint = int.MinValue;
				}
				else
				{
					float num3 = (float)(num2 - num) * t + (float)num;
					currentPoint = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				uIPartsGaugeExp.UpdateView(currentPoint, maxPoint, restWordingKey2, false);
			}).SetEase(easeInfo.Ease).ToAwaiter(token);
		}

		public void UpdateView(int currentPoint, int maxPoint, string restWordingKey, bool lvMax)
		{
			UIPartsGauge uIPartsGauge = gauge;
			if (lvMax)
			{
				uIPartsGauge.Setup(0, 1);
				if (restTextMesh != null)
				{
					restTextMesh.SetWordingText("WORD_MAX");
				}
				return;
			}
			uIPartsGauge.Setup(currentPoint, maxPoint);
			if (restTextMesh != null && !string.IsNullOrEmpty(restWordingKey))
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = restTextMesh;
				object[] array = new object[1];
				object obj = maxPoint - currentPoint;
				if (obj != null)
				{
					array[0] = obj;
					customTextMesh.SetWordingText(restWordingKey, array);
				}
				else
				{
					array[0] = obj;
					customTextMesh.SetWordingText(restWordingKey, array);
				}
			}
		}

		private void UpdateView(float currentPoint, float maxPoint, string restWordingKey, bool lvMax)
		{
			UIPartsGauge uIPartsGauge = gauge;
			if (lvMax)
			{
				uIPartsGauge.Setup(0, 1);
				if (restTextMesh != null)
				{
					restTextMesh.SetWordingText("WORD_MAX");
				}
				return;
			}
			uIPartsGauge.Setup(currentPoint, maxPoint);
			if (restTextMesh != null && !string.IsNullOrEmpty(restWordingKey))
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = restTextMesh;
				object[] array = new object[1];
				object obj = maxPoint - currentPoint;
				if (obj != null)
				{
					array[0] = obj;
					customTextMesh.SetWordingText(restWordingKey, array);
				}
				else
				{
					array[0] = obj;
					customTextMesh.SetWordingText(restWordingKey, array);
				}
			}
		}

		public void UpdateView(int currentPoint, int maxPoint, bool lvMax)
		{
			UpdateView(currentPoint, maxPoint, string.Empty, lvMax);
		}
	}
}
