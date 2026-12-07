using UnityEngine;

namespace Sekai
{
	public class MemoryEffectController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem[] _particles;

		public void Show()
		{
			gameObject.SetActive(value: true);
			Play();
		}

		public void Hide()
		{
			Stop();
			gameObject.SetActive(value: false);
		}

		public void UpdateEffect()
		{
			if (ApplicationLocalSettings.LoadFromStorage().LastAreaTimeType == 1)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}

		public void UpdateEffect(AreaTimeType areaTimeType)
		{
			if (areaTimeType == AreaTimeType.Memory)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}

		private void Play()
		{
			global::UnityEngine.ParticleSystem[] particles = _particles;
			if (particles.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				particles[(nint)num].Play();
				if (num2 + 1 >= particles.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Stop()
		{
			global::UnityEngine.ParticleSystem[] particles = _particles;
			if (particles.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				particles[(nint)num].Stop();
				if (num2 + 1 >= particles.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
