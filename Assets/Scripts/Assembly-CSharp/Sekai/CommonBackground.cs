using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class CommonBackground : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem[] partsParticles;

		[global::UnityEngine.SerializeField]
		private float duration;

		public void Show(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			AlphaTween(endActive: true, onFinished);
		}

		public void Hide(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			AlphaTween(endActive: false, onFinished);
		}

		private void AlphaTween(bool endActive, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			if (!this.canvasGroup.gameObject.activeSelf)
			{
				this.canvasGroup.gameObject.SetActive(value: true);
			}
			global::UnityEngine.ParticleSystem[] array = partsParticles;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!endActive)
					{
						global::UnityEngine.ParticleSystem particleSystem = array[(nint)num2];
						if (particleSystem.gameObject.activeSelf)
						{
							particleSystem.gameObject.SetActive(value: false);
						}
					}
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			string text = name + "_common_background_alpha";
			int num5 = global::DG.Tweening.DOTween.Kill(text);
			global::UnityEngine.CanvasGroup canvasGroup = this.canvasGroup;
			bool flag = endActive;
			float alpha = canvasGroup.alpha;
			global::UnityEngine.ParticleSystem.Particle[] array2 = new global::UnityEngine.ParticleSystem.Particle[0];
			global::DG.Tweening.Tweener tweener = global::DG.Tweening.DOTween.To(() => alpha, (float a) =>
			{
				CommonBackground commonBackground = this;
				alpha = a;
				commonBackground.canvasGroup.alpha = a;
			}, flag ? 1f : 0f, duration);
			global::DG.Tweening.Tweener tweener2 = tweener.SetId(text);
			global::DG.Tweening.Tweener tweener3 = tweener.SetEase(global::DG.Tweening.Ease.Linear);
			global::DG.Tweening.Tweener tweener4 = tweener.OnComplete(() =>
			{
				bool activeSelf = this.canvasGroup.gameObject.activeSelf;
				if (endActive != activeSelf)
				{
					this.canvasGroup.gameObject.SetActive(endActive);
				}
				global::UnityEngine.ParticleSystem[] array3 = partsParticles;
				int num6 = array3.Length;
				if (num6 >= 1)
				{
					long num7 = 0L;
					uint num8 = (uint)num6;
					while (true)
					{
						if ((uint)num7 >= num8)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (endActive)
						{
							global::UnityEngine.ParticleSystem particleSystem2 = array3[(nint)num7];
							if (!particleSystem2.gameObject.activeSelf)
							{
								particleSystem2.gameObject.SetActive(value: true);
							}
						}
						int num9 = array3.Length;
						if (num7 + 1L >= num9)
						{
							break;
						}
						num7++;
						num8 = (uint)num9;
					}
					global::CP.SystemUtility.SafeCallback(onFinished, CrossFader.FinishedStatus.Completed);
				}
				else
				{
					global::CP.SystemUtility.SafeCallback(onFinished, CrossFader.FinishedStatus.Completed);
				}
			});
			tweener.OnKill(() =>
			{
				if (!tweener.IsComplete())
				{
					global::CP.SystemUtility.SafeCallback(onFinished, CrossFader.FinishedStatus.Interrupted);
				}
			});
		}
	}
}
