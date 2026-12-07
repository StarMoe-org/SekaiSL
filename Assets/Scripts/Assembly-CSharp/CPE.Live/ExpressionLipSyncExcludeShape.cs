using System;
using System.Collections.Generic;
using UnityEngine;

namespace CPE.Live
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "CPE/Live/ExpressionLipSyncExclude")]
	public class ExpressionLipSyncExcludeShape : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private string[] lipSyncShapeNames;

		[global::UnityEngine.SerializeField]
		private string[] excludeShapeNames;

		private global::System.Collections.Generic.List<int> lipSyncMap;

		private global::System.Collections.Generic.List<int> excludeMap;

		private global::System.Action<int, float> _setBlendShapeWeight;

		private global::System.Func<int, float> _getBlendShapeWeight;

		private global::System.Func<string, int> _getBlendShapeIndex;

		public ExpressionLipSyncExcludeShape CreateInstance()
		{
			return UnityEngine.Object.Instantiate(this);
		}

		public void SetupShapeMap(global::System.Action<int, float> setBlendShapeWeight, global::System.Func<int, float> getBlendShapeWeight, global::System.Func<string, int> getBlendShapeIndex)
		{
			if (setBlendShapeWeight == null || getBlendShapeWeight == null || getBlendShapeIndex == null)
			{
				return;
			}
			_setBlendShapeWeight = setBlendShapeWeight;
			_getBlendShapeWeight = getBlendShapeWeight;
			_getBlendShapeIndex = getBlendShapeIndex;
			lipSyncMap = new global::System.Collections.Generic.List<int>();
			string[] array = lipSyncShapeNames;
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
					global::System.Func<string, int> getBlendShapeIndex2 = _getBlendShapeIndex;
					if (getBlendShapeIndex2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num4 = getBlendShapeIndex2(array[(nint)num2]);
					if (num4 != -1)
					{
						lipSyncMap.Add(num4);
					}
					int num5 = array.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
			}
			excludeMap = new global::System.Collections.Generic.List<int>();
			string[] array2 = excludeShapeNames;
			int num6 = array2.Length;
			if (num6 < 1)
			{
				return;
			}
			long num7 = 0L;
			uint num8 = (uint)num6;
			while (true)
			{
				if ((uint)num7 >= num8)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Func<string, int> getBlendShapeIndex3 = _getBlendShapeIndex;
				if (getBlendShapeIndex3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num9 = getBlendShapeIndex3(array2[(nint)num7]);
				if (num9 != -1)
				{
					excludeMap.Add(num9);
				}
				int num10 = array2.Length;
				if (num7 + 1L >= num10)
				{
					break;
				}
				num7++;
				num8 = (uint)num10;
			}
		}

		public void UpdateExclude()
		{
			float maxWeight = GetMaxWeight(lipSyncMap);
			if (maxWeight <= 0f)
			{
				return;
			}
			foreach (int item in excludeMap)
			{
				float num = _getBlendShapeWeight(item);
				if (!(num <= 0f))
				{
					_setBlendShapeWeight(item, (maxWeight / -100f + 1f) * (maxWeight / -100f + 1f) * num);
				}
			}
		}

		private float GetMaxWeight(global::System.Collections.Generic.List<int> shapeList)
		{
			global::System.Collections.Generic.List<int>.Enumerator enumerator = shapeList.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					float num2 = _getBlendShapeWeight(current);
					if (num2 > num)
					{
						num = num2;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
