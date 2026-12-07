using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsGetStamp : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomImage stampImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		private global::System.Threading.CancellationTokenSource cancellationToken;

		private void Awake()
		{
			stampImage.SetActive(active: true);
			animator.gameObject.SetActive(value: false);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Play()
		{
			cancellationToken = new global::System.Threading.CancellationTokenSource();
			stampImage.SetActive(active: false);
			animator.gameObject.SetActive(value: true);
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => animator.gameObject.activeSelf && animator.enabled);
				await global::Sekai.Extensions.AnimatorExtensions.PlayAsync(animator, "PlayStamp", cancellationToken.Token, true);
			}
			finally
			{
				animator.gameObject.SetActive(value: false);
				stampImage.SetActive(active: true);
			}
		}

		public void Skip()
		{
			cancellationToken?.Cancel();
		}
	}
}
