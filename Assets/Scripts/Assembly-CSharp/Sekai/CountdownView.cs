using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai
{
	public class CountdownView : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.GameObject[] countDonwParticleArray;

		private global::System.Collections.IEnumerator coroutine;

		public void Setup()
		{
			countDonwParticleArray = new global::UnityEngine.GameObject[transform.childCount];
			global::UnityEngine.GameObject[] array = countDonwParticleArray;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				global::UnityEngine.GameObject gameObject = transform.GetChild(num).gameObject;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = gameObject;
				global::UnityEngine.GameObject[] array2 = countDonwParticleArray;
				if ((uint)num >= (uint)array2.Length)
				{
					break;
				}
				array2[(nint)num2].SetActive(value: false);
				array = countDonwParticleArray;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void Reset()
		{
			global::UnityEngine.GameObject[] array = countDonwParticleArray;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].SetActive(value: false);
				array = countDonwParticleArray;
				num++;
				num2++;
			}
		}

		public void StartCountdown()
		{
			StopCountdown();
			coroutine = Countdown();
			StartCoroutine(coroutine);
		}

		public void StopCountdown()
		{
			global::System.Collections.IEnumerator enumerator = coroutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
			}
			Reset();
		}

		private global::System.Collections.IEnumerator Countdown()
		{
			int i = 2;
			int num = 2;
			while (true)
			{
				if (num < countDonwParticleArray.Length)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_LIVE_COUNT_DOWN");
					countDonwParticleArray[i].SetActive(value: true);
				}
				yield return new global::UnityEngine.WaitForSeconds(1f);
				int num2 = i;
				i = num2 + -1;
				if (num2 + -1 >= 0)
				{
					num = num2 + -1;
					continue;
				}
				break;
			}
			Reset();
		}
	}
}
