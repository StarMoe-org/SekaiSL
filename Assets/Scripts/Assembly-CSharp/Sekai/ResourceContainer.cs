using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class ResourceContainer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UnityEngine.Object[] useResources;

		public UnityEngine.Object GetResource(int index)
		{
			if ((uint)index >> 31 << 31 != 0)
			{
				return null;
			}
			UnityEngine.Object[] array = useResources;
			if (array == null)
			{
				return null;
			}
			if (array.Length < index)
			{
				return null;
			}
			return array[index];
		}

		public UnityEngine.Object GetResource(string resourceName)
		{
			UnityEngine.Object[] array = useResources;
			if (array != null)
			{
				int num = array.Length;
				if (num == 0)
				{
					return null;
				}
				if (num < 1)
				{
					return null;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					UnityEngine.Object obj = array[(nint)num2];
					if (obj.name == resourceName)
					{
						return obj;
					}
					if (num3 + 1 >= array.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
				return null;
			}
			return null;
		}

		public virtual void Unload()
		{
			UnityEngine.Object[] array = useResources;
			if (array != null)
			{
				int num = array.Length;
				if (num != 0 && num >= 1)
				{
					long num2 = 0L;
					try
					{
						while (true)
						{
							UnityEngine.Object obj = array[(nint)num2];
							if (obj != null)
							{
								global::UnityEngine.Resources.UnloadAsset(obj);
							}
							if (num2 + 1L >= array.Length)
							{
								break;
							}
							num2++;
						}
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
					}
				}
			}
			useResources = null;
		}

		public void RemoveReferences()
		{
			useResources = null;
		}
	}
}
