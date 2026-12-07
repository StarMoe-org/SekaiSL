using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class CutinManager : global::UnityEngine.MonoBehaviour
	{
		private static readonly float ComboCutinRate = 10f;

		[global::UnityEngine.SerializeField]
		private CutinView cutinView;

		[global::UnityEngine.SerializeField]
		private SoloSkillTextViewGroup skillTextViewGroup;

		private global::System.Collections.Generic.Queue<global::Sekai.CutinData> comboCutinQueue = new global::System.Collections.Generic.Queue<global::Sekai.CutinData>();

		private int currentCombo;

		private bool isEnableCutIn = true;

		private int[] comboCutinThreshold;

		private global::System.Collections.Generic.Queue<global::Sekai.CutinData> reservedComboCutinQueue = new global::System.Collections.Generic.Queue<global::Sekai.CutinData>();

		private global::System.Collections.IEnumerator observeComboCutinHandle;

		private BaseLiveController liveController;

		private global::Sekai.LiveBootDataBase bootData;

		

		public void Setup(global::Sekai.LiveBootDataBase bootData, BaseLiveController baseLiveController)
		{
			this.bootData = bootData;
			bool? flag;
			if (baseLiveController is not null)
			{
				bool useCutIn = baseLiveController.Settings.UseCutIn;
				flag = null;
				flag = useCutIn;
			}
			else
			{
				flag = null;
			}
			bool value = flag.Value;
			liveController = baseLiveController;
			isEnableCutIn = value;
			
			comboCutinQueue = new global::System.Collections.Generic.Queue<global::Sekai.CutinData>(bootData.LiveEventData.Cutins.Length);
			comboCutinQueue = global::Sekai.LiveUtility.GetValidateCutinQueue(new global::System.Collections.Generic.List<global::Sekai.CutinData>(bootData.LiveEventData?.Cutins));
			if (isEnableCutIn)
			{
				cutinView.Setup(bootData);
			}
			if (!bootData.LiveSettingData.HiddenSkillAndPraise && bootData.LiveTournamentMode != global::Sekai.LiveTournamentMode.PreliminaryTournament)
			{
				global::Sekai.LiveDeckData deckData = bootData.DeckData;
				global::Sekai.LiveEventData liveEventData = bootData.LiveEventData;
				skillTextViewGroup.Setup(skillDatas: liveEventData?.Skills, members: deckData.Members, eventId: bootData.PlayEventId);
			}
		}

		public void SetupScore(LiveScore score)
		{
			float comboCutinRate = ComboCutinRate;
			double num3;
			if (!(100f / comboCutinRate >= 0f))
			{
				if ((((double)(100f / comboCutinRate) != global::System.Math.Truncate(100f / comboCutinRate)) ? ((double)(100f / comboCutinRate) - global::System.Math.Truncate(100f / comboCutinRate)) : (((double)(100f / comboCutinRate) == 0.0) ? ((double)(100f / comboCutinRate)) : ((!((double)(100f / comboCutinRate) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(100f / comboCutinRate);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(100f / comboCutinRate) + num) : global::System.Math.Truncate(100f / comboCutinRate));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)(100f / comboCutinRate) + -0.5);
				}
			}
			else if ((((double)(100f / comboCutinRate) != global::System.Math.Truncate(100f / comboCutinRate)) ? ((double)(100f / comboCutinRate) - global::System.Math.Truncate(100f / comboCutinRate)) : (((double)(100f / comboCutinRate) == 0.0) ? ((double)(100f / comboCutinRate)) : ((!((double)(100f / comboCutinRate) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(100f / comboCutinRate);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(100f / comboCutinRate) + num) : global::System.Math.Truncate(100f / comboCutinRate));
			}
			else
			{
				num3 = global::System.Math.Floor((double)(100f / comboCutinRate) + 0.5);
			}
			int num5;
			if (num3 == double.PositiveInfinity)
			{
				num5 = int.MaxValue;
			}
			else
			{
				double num6 = num3;
				num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0) + -1;
			}
			comboCutinThreshold = new int[num5];
			int[] array = comboCutinThreshold;
			long num7 = 0L;
			float num8 = 0f;
			while (true)
			{
				if (num7 >= array.Length)
				{
					return;
				}
				double num9;
				double num10;
				if (!((float)score.totalComboCount / (100f / comboCutinRate) + num8 >= 0f))
				{
					if ((((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) != global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8)) ? ((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) - global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8)) : (((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) == 0.0) ? ((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8)) : ((!((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						num9 = global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8) + -1.0;
						goto IL_0871;
					}
					num10 = global::System.Math.Ceiling((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) + -0.5);
				}
				else
				{
					if ((((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) != global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8)) ? ((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) - global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8)) : (((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) == 0.0) ? ((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8)) : ((!((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						num9 = global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8) + 1.0;
						goto IL_0871;
					}
					num10 = global::System.Math.Floor((double)((float)score.totalComboCount / (100f / comboCutinRate) + num8) + 0.5);
				}
				IL_099a:
				int[] array2 = array;
				nint num11 = (nint)num7;
				int num12;
				if (num10 == double.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					double num13 = num10;
					num12 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
				}
				array2[num11] = num12;
				array = comboCutinThreshold;
				if (array == null)
				{
					break;
				}
				long num14 = num7 + 1L;
				num8 = (float)score.totalComboCount / (100f / comboCutinRate) + num8;
				num7 = num14;
				continue;
				IL_0871:
				double num15 = global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8);
				num10 = (((((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue))) & 1L) != 0L) ? num9 : global::System.Math.Truncate((float)score.totalComboCount / (100f / comboCutinRate) + num8));
				goto IL_099a;
			}
			throw new global::System.NullReferenceException();
		}

		public void Load()
		{
			if (isEnableCutIn)
			{
				cutinView.Load();
			}
			if (!bootData.LiveSettingData.HiddenSkillAndPraise)
			{
				skillTextViewGroup.Load();
			}
		}

		public void Unload()
		{
			skillTextViewGroup.Dispose();
			if (isEnableCutIn)
			{
				cutinView.Unload();
			}
			
		}

		public void PlayCombo(LiveScore score)
		{
			int count = comboCutinQueue.Count;
			int num = currentCombo;
			if (count != 0)
			{
				if (num != score.combo)
				{
					
					int[] array = comboCutinThreshold;
					int num2 = array.Length;
					if (num2 >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							int num5 = array[(nint)num3];
							if (num5 != score.combo)
							{
								if (num4 + 1 >= num2)
								{
									break;
								}
								num3 = (uint)(num4 + 1);
								num4++;
								continue;
							}
							
							
							
							if (cutinView.IsAlreadyPlaying)
							{
								ReserveCutin(comboCutinQueue.Dequeue());
								currentCombo = score.combo;
								return;
							}
							global::Sekai.CutinData cutinData = comboCutinQueue.Dequeue();
							liveController.OnPlayedInGameCutIn(cutinData.Master);
							if (!isEnableCutIn)
							{
								currentCombo = score.combo;
								return;
							}
							cutinView.Execute(cutinData);
							currentCombo = score.combo;
							return;
						}
					}
					{
						currentCombo = score.combo;
						return;
					}
					
					currentCombo = score.combo;
				}
				else
				{
					currentCombo = score.combo;
				}
			}
			else if (num != score.combo)
			{
				
			}
		}

		public void PlaySkill(global::Sekai.SkillData skillData, LiveScore score, bool isEncore = false)
		{
			if (!bootData.LiveSettingData.HiddenSkillAndPraise)
			{
				skillTextViewGroup.Clear();
				skillTextViewGroup.Execute(skillData.CardId, score, isEncore);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			reservedComboCutinQueue.Clear();
			if (!bootData.LiveSettingData.HiddenSkillAndPraise)
			{
				skillTextViewGroup.Clear();
			}
			cutinView.Clear();
			global::System.Collections.IEnumerator enumerator = observeComboCutinHandle;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
			}
			observeComboCutinHandle = null;
		}

		private void ReserveCutin(global::Sekai.CutinData cutInData)
		{
			liveController.OnPlayedInGameCutIn(cutInData.Master);
			if (isEnableCutIn)
			{
				reservedComboCutinQueue.Enqueue(cutInData);
				if (observeComboCutinHandle == null)
				{
					observeComboCutinHandle = ObserveComboCutInCoroutine();
					StartCoroutine(observeComboCutinHandle);
				}
			}
		}

		private global::System.Collections.IEnumerator ObserveComboCutInCoroutine()
		{
			global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
			while (reservedComboCutinQueue.Count > 0)
			{
				
				global::System.Collections.Generic.Queue<global::Sekai.CutinData> queue = reservedComboCutinQueue;
				if (queue.Count >= 1)
				{
					cutinView.Execute(queue.Dequeue());
				}
				yield return waitForEndOfFrame;
			}
			observeComboCutinHandle = null;
		}
	}
}
