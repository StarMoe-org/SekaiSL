using UnityEngine;

namespace Sekai.UI
{
	public class TouchFollowEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem[] particles;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform root;

		public global::UnityEngine.Transform Root => root;

		public void StartEffect()
		{
			global::UnityEngine.ParticleSystem[] array = particles;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.ParticleSystem particleSystem = array[(nint)num];
				global::UnityEngine.ParticleSystem.MainModule main = particleSystem.main;
				main.loop = true;
				global::UnityEngine.ParticleSystem.EmissionModule emission = particleSystem.emission;
				emission.enabled = true;
				if (!particleSystem.isPlaying)
				{
					particleSystem.Play();
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void EndEffect()
		{
			global::UnityEngine.ParticleSystem[] array = particles;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.ParticleSystem particleSystem = array[(nint)num];
				global::UnityEngine.ParticleSystem.MainModule main = particleSystem.main;
				main.loop = false;
				global::UnityEngine.ParticleSystem.EmissionModule emission = particleSystem.emission;
				emission.enabled = false;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void StopEffect()
		{
			global::UnityEngine.ParticleSystem[] array = particles;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Stop();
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
