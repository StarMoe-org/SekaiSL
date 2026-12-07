using UnityEngine;

namespace Sekai.UI
{
	public class TouchTapEffect : global::UnityEngine.MonoBehaviour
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
				array[(nint)num].Play();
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
