using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class CompleteReadExpLayout : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail thumbnail;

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

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomUIParticle rewardChangeEffect;

		private global::UnityEngine.Coroutine coroutine;

		public void Setup(int totalExp)
		{
			RankExpIcon[] array = expIcons;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Enable = num < totalExp - ((int)(((long)((ulong)(totalExp * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(totalExp * 1717986919L) >> 63)) * 10;
				array = expIcons;
				num++;
				num2++;
			}
			SetNextResourceThumbnail(totalExp);
		}

		private void SetNextResourceThumbnail(int totalExp)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> resources = global::Sekai.Utility.ResourceBoxUtility.GetResources(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStoryMissions().FirstOrDefault((MasterStoryMission x) => x.requirement > totalExp).resourceBoxId, "story_mission");
			thumbnail.Setup(resources[0]);
		}

		private global::System.Collections.IEnumerator PlayExpOnce(int totalExp)
		{
			RankExpIcon rankExpIcon = expIcons[(totalExp - ((int)((ulong)(totalExp * 1717986919L) >> 63) + ((int)((ulong)(totalExp * 1717986919L) >> 34) << 2 >> 2)) * 10 <= 0) ? 9 : (totalExp - ((int)((ulong)(totalExp * 1717986919L) >> 63) + ((int)((ulong)(totalExp * 1717986919L) >> 34) << 2 >> 2)) * 10 + -1)];
			rankExpIcon.gameObject.SetActive(value: true);
			rankExpIcon.Stop();
			rankExpIcon.Play("SE_STAMP");
			if (((totalExp - ((int)((ulong)(totalExp * 1717986919L) >> 63) + ((int)((ulong)(totalExp * 1717986919L) >> 34) << 2 >> 2)) * 10 <= 0) ? 9 : (totalExp - ((int)((ulong)(totalExp * 1717986919L) >> 63) + ((int)((ulong)(totalExp * 1717986919L) >> 34) << 2 >> 2)) * 10 + -1)) != 9)
			{
				yield break;
			}
			yield return new global::UnityEngine.WaitForSeconds(animIntervalRankSec);
			rewardChangeEffect.Play();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_STAMP_ITEMGET");
			SetNextResourceThumbnail(totalExp);
			RankExpIcon[] array = expIcons;
			if (array.Length < 1)
			{
				yield break;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RankExpIcon rankExpIcon2 = array[(nint)num];
				if (rankExpIcon2.gameObject.activeSelf)
				{
					rankExpIcon2.Enable = false;
					rankExpIcon2.Stop();
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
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
			Setup(startTotalExp);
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
				yield return new global::UnityEngine.WaitForSeconds(animIntervalExpSec);
				num = exp;
			}
			global::Cysharp.Threading.Tasks.UniTask task = CheckAnimation();
			yield return new global::UnityEngine.WaitUntil(() => task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending);
			Setup(endTotalExp);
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
