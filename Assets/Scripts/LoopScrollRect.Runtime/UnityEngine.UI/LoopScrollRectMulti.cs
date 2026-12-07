using System;

namespace UnityEngine.UI
{
	public abstract class LoopScrollRectMulti : LoopScrollRectBase
	{
		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		public LoopScrollMultiDataSource dataSource;

		protected override void ProvideData(global::UnityEngine.Transform transform, int index)
		{
			dataSource.ProvideData(transform, index);
		}

		protected override global::UnityEngine.RectTransform GetFromTempPool(int itemIdx)
		{
			global::UnityEngine.Transform transform = prefabSource.GetObject(itemIdx).transform;
			(transform as global::UnityEngine.RectTransform).transform.SetParent(m_Content, worldPositionStays: false);
			transform.gameObject.SetActive(value: true);
			ProvideData(transform, itemIdx);
			return (global::UnityEngine.RectTransform)transform;
		}

		protected override void ReturnToTempPool(bool fromStart, int count)
		{
			if (fromStart)
			{
				if (count + -1 < 0)
				{
					return;
				}
				int num = count + -1;
				while (true)
				{
					global::UnityEngine.RectTransform rectTransform = m_Content;
					prefabSource.ReturnObject(rectTransform.GetChild(num));
					if (num + -1 < 0)
					{
						break;
					}
					num += -1;
				}
				return;
			}
			int childCount = m_Content.childCount;
			int childCount2 = m_Content.childCount;
			if (childCount2 + -1 < childCount - count)
			{
				return;
			}
			int num2 = childCount2 + -1;
			while (true)
			{
				global::UnityEngine.RectTransform rectTransform2 = m_Content;
				prefabSource.ReturnObject(rectTransform2.GetChild(num2));
				if (num2 + -1 < childCount - count)
				{
					break;
				}
				num2 += -1;
			}
		}

		protected override void ClearTempPool()
		{
		}
	}
}
