using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class EffectPool : global::UnityEngine.MonoBehaviour
	{
		private ParticleSystemController[] pool;

		private int spawnIndex;

		public void Setup(global::UnityEngine.GameObject prefab, int poolCount)
		{
			pool = new ParticleSystemController[poolCount];
			if (poolCount >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(prefab, base.transform);
					ParticleSystemController[] array = pool;
					ParticleSystemController particleSystemController = gameObject.AddComponent<ParticleSystemController>();
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (particleSystemController is not null)
					{
						object obj = particleSystemController;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num] = particleSystemController;
					global::UnityEngine.Transform transform = pool[(nint)num].transform;
					if (poolCount == num2 + 1)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			pool[0].Play();
			pool[0].Stop();
		}

		public ParticleSystemController Spawn()
		{
			ParticleSystemController[] array = pool;
			int num = spawnIndex;
			int num2 = array.Length;
			ParticleSystemController result = array[num];
			spawnIndex = ((num + 1 < num2) ? (num + 1) : 0);
			return result;
		}
	}
}
