using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class UIPartsAnimationDotGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] dots;

		private global::DG.Tweening.Sequence sequence;

		private void Start()
		{
			Play();
		}

		public void Play()
		{
			global::DG.Tweening.Sequence sequence = this.sequence;
			if (sequence != null)
			{
				sequence.Kill();
			}
			else
			{
				this.sequence = global::DG.Tweening.DOTween.Sequence();
			}
			global::UnityEngine.Transform[] array = dots;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Transform transform = array[(nint)num];
					global::DG.Tweening.Sequence sequence2 = this.sequence.Append(transform.DOLocalJump(transform.localPosition, 6.5f, 1, 0.4f));
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::DG.Tweening.Sequence sequence3 = this.sequence.AppendInterval(0.5f).SetLoops(-1);
			this.sequence.Play();
		}

		public void Stop()
		{
			sequence.Kill();
			sequence = null;
		}
	}
}
