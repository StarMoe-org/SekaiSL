using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class RankExpIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject enableImageObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject effect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator effectAnimator;

		private global::System.Threading.CancellationTokenSource cancellationTokenSource;

		public bool Enable
		{
			set
			{
				enableImageObj.SetActive(value);
			}
		}

		public void Play(string playSE = "SE_RANK_EXP")
		{
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			enableImageObj.SetActive(value: false);
			effect.SetActive(value: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(playSE);
		}

		public bool IsPlay()
		{
			return effect.gameObject.activeSelf;
		}

		public async global::Cysharp.Threading.Tasks.UniTask CheckAnimation()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => cancellationTokenSource.Token.IsCancellationRequested || effectAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
		}

		public void Stop()
		{
			cancellationTokenSource?.Cancel();
			effect.SetActive(value: false);
			enableImageObj.SetActive(value: false);
		}
	}
}
