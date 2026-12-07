using System;
using System.Collections;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class CharacterRankExpLayout : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterRankBadge rankBadge;

		[global::UnityEngine.SerializeField]
		private RankExpIcon[] expIcons;

		[global::UnityEngine.SerializeField]
		private float animIntervalExpSec;

		[global::UnityEngine.SerializeField]
		private float animIntervalRankSec;

		[global::UnityEngine.SerializeField]
		private float animStartWaitSec;

		[global::UnityEngine.SerializeField]
		private float animEndWaitSec;

		private global::UnityEngine.Coroutine coroutine;

		private int characterId;

		public void Setup(int totalExp, int characterId)
		{
			this.characterId = characterId;
			int lvMax = LevelUtility.GetLvMax("character");
			int lvFromExp = LevelUtility.GetLvFromExp("character", lvMax, totalExp);
			MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("character", lvFromExp);
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int currectExp;
			int maxExp;
			if (lvMax == lvFromExp)
			{
				MasterLevel masterLevel2 = instance.GetMasterLevel("character", lvMax + -1);
				int totalExp2 = masterLevel.totalExp;
				int totalExp3 = masterLevel2.totalExp;
				currectExp = totalExp2 - totalExp3;
				maxExp = totalExp2 - totalExp3;
			}
			else
			{
				MasterLevel masterLevel3 = instance.GetMasterLevel("character", lvFromExp + 1);
				int totalExp4 = masterLevel.totalExp;
				int totalExp5 = masterLevel3.totalExp;
				currectExp = totalExp - totalExp4;
				maxExp = totalExp5 - totalExp4;
			}
			UpdateExp(currectExp, maxExp);
			rankBadge?.Setup(lvFromExp, characterId);
		}

		private global::System.Collections.IEnumerator PlayExpOnce(int totalExp)
		{
			int lvMax = LevelUtility.GetLvMax("character");
			int targetLv = LevelUtility.GetLvFromExp("character", lvMax, totalExp);
			MasterLevel targetLevelMaster = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("character", targetLv);
			long num2;
			int num3;
			int num4;
			if (lvMax == targetLv)
			{
				MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("character", targetLv + -1);
				MasterLevel masterLevel2 = targetLevelMaster;
				int totalExp2 = masterLevel.totalExp;
				int totalExp3 = masterLevel2.totalExp;
				int num = totalExp3 + ~totalExp2;
				num2 = (uint)(totalExp3 + ~totalExp2);
				num3 = 1;
				num4 = num;
			}
			else
			{
				int totalExp4 = targetLevelMaster.totalExp;
				int num5;
				if (totalExp - totalExp4 != 0)
				{
					num5 = totalExp - totalExp4;
				}
				else
				{
					MasterLevel masterLevel3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("character", targetLv + -1);
					num5 = targetLevelMaster.totalExp - masterLevel3.totalExp;
				}
				int num6 = num5 + -1;
				uint num7 = ((totalExp == totalExp4) ? 1u : 0u) & 1u;
				num2 = (uint)(num5 + -1);
				num3 = (int)num7;
				num4 = num6;
			}
			RankExpIcon[] array = expIcons;
			int num8 = array.Length;
			if (num4 > num8 + -1)
			{
				global::CP.LogUtility.LogError("currentLvExpNoが最大表示数を超えているため最大表示数に丸めます. currentLvExpNo.{0} 最大表示数.{1},", num4 + 1, expIcons.Length);
				array = expIcons;
				num8 = array.Length;
				num4 = num8 + -1;
				num2 = (uint)(num8 + -1);
			}
			if ((uint)num4 >= (uint)num8)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			RankExpIcon rankExpIcon = array[(nint)num2];
			rankExpIcon.gameObject.SetActive(value: true);
			rankExpIcon.Stop();
			rankExpIcon.Play();
			if (num3 == 0)
			{
				yield break;
			}
			rankBadge?.Setup(targetLv, characterId, isAnimation: true);
			yield return new global::UnityEngine.WaitForSeconds(animIntervalRankSec);
			MasterLevel masterLevel4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("character", targetLv + 1);
			if (masterLevel4 != null)
			{
				MasterLevel masterLevel5 = targetLevelMaster;
				int totalExp5 = masterLevel4.totalExp;
				int totalExp6 = masterLevel5.totalExp;
				if (totalExp5 - totalExp6 >= 1)
				{
					long num9 = 0L;
					int num10 = 0;
					while (true)
					{
						expIcons[(nint)num9].gameObject.SetActive(value: true);
						if (totalExp5 - totalExp6 == num10 + 1)
						{
							break;
						}
						num9 = (uint)(num10 + 1);
						num10++;
					}
				}
			}
			RankExpIcon[] array2 = expIcons;
			if (array2.Length < 1)
			{
				yield break;
			}
			long num11 = 0L;
			int num12 = 0;
			while (true)
			{
				RankExpIcon rankExpIcon2 = array2[(nint)num11];
				if (rankExpIcon2.gameObject.activeSelf)
				{
					rankExpIcon2.Enable = false;
					rankExpIcon2.Stop();
				}
				if (num12 + 1 >= array2.Length)
				{
					break;
				}
				num11 = (uint)(num12 + 1);
				num12++;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CheckAnimation()
		{
			RankExpIcon[] array = expIcons;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				RankExpIcon[] array2 = array;
				if (num2 >= array2.Length)
				{
					break;
				}
				RankExpIcon rankExpIcon = array2[(nint)num3];
				if (rankExpIcon.gameObject.activeSelf && rankExpIcon.IsPlay())
				{
					await rankExpIcon.CheckAnimation();
				}
				int num4 = num;
				num = num4 + 1;
				num2 = num4 + 1;
				num3 = (uint)(num4 + 1);
			}
		}

		private void UpdateExp(int currectExp, int maxExp)
		{
			RankExpIcon[] array = expIcons;
			if (array.Length < maxExp)
			{
				object[] array2 = new object[2] { maxExp, null };
				object obj = expIcons.Length;
				if (obj != null)
				{
					array2[1] = obj;
					global::CP.LogUtility.LogError("maxExpが最大表示数を超えているため最大表示数に丸めます. maxExp.{0} 最大表示数.{1},", array2);
					array = expIcons;
				}
				else
				{
					array2[1] = obj;
					global::CP.LogUtility.LogError("maxExpが最大表示数を超えているため最大表示数に丸めます. maxExp.{0} 最大表示数.{1},", array2);
					array = expIcons;
				}
			}
			for (long num = 0L; num < array.Length; num++)
			{
				RankExpIcon rankExpIcon = array[(nint)num];
				rankExpIcon.gameObject.SetActive(num < maxExp);
				if (num < maxExp)
				{
					rankExpIcon.Enable = num < currectExp;
				}
				array = expIcons;
			}
		}

		public void Play(int startTotalExp, int endTotalExp, global::System.Action onFinished)
		{
			Stop();
			coroutine = StartCoroutine(PlayCore(startTotalExp, endTotalExp, onFinished));
		}

		public bool IsPlay()
		{
			return coroutine != null;
		}

		private global::System.Collections.IEnumerator PlayCore(int startTotalExp, int endTotalExp, global::System.Action onFinished)
		{
			Setup(startTotalExp, characterId);
			yield return new global::UnityEngine.WaitForSeconds(animStartWaitSec);
			int num = startTotalExp;
			while (true)
			{
				int exp = num + 1;
				yield return PlayExpOnce(num + 1);
				if (exp >= endTotalExp)
				{
					break;
				}
				int lvMax = LevelUtility.GetLvMax("character");
				if (lvMax == LevelUtility.GetLvFromExp("character", lvMax, exp))
				{
					break;
				}
				yield return new global::UnityEngine.WaitForSeconds(animIntervalExpSec);
				num = exp;
			}
			global::Cysharp.Threading.Tasks.UniTask task = CheckAnimation();
			yield return new global::UnityEngine.WaitUntil(() => task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending);
			Setup(endTotalExp, characterId);
			yield return new global::UnityEngine.WaitForSeconds(animEndWaitSec);
			global::CP.SystemUtility.SafeCallback(onFinished);
			coroutine = null;
		}

		public void Stop()
		{
			global::UnityEngine.Coroutine coroutine = this.coroutine;
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				this.coroutine = null;
			}
			RankExpIcon[] array = expIcons;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RankExpIcon rankExpIcon = array[(nint)num];
				if (rankExpIcon.gameObject.activeSelf)
				{
					rankExpIcon.Stop();
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
