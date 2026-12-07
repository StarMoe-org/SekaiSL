using System;
using System.Collections.Generic;

using UnityEngine;

namespace Sekai.UI.Dialog
{
	public class CollectionGachaDetailDialog : global::Sekai.Common1ButtonDialog
	{
		public interface ICollectionGacahDetailPage
		{
			void Setup(int gachaId);
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleTabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] contentPage;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform contentRoot;

		public void Setup(int gachaId, global::System.Collections.Generic.List<global::Sekai.UserResource> userResources)
		{
			toggleTabGroup.OnSelectedIndexChanged = OnToggleTabSelected;
			global::UnityEngine.GameObject[] array = contentPage;
			global::System.Collections.Generic.List<global::Sekai.UserResource>.Enumerator enumerator;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].GetComponent<ICollectionGacahDetailPage>()?.Setup(gachaId);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				enumerator = userResources.GetEnumerator();
			}
			else
			{
				enumerator = userResources.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.UserResource current = enumerator.Current;
					
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			ChangePage(0);
		}

		private void OnToggleTabSelected(int index)
		{
			ChangePage(index);
		}

		private void ChangePage(int pageIndex)
		{
			global::UnityEngine.GameObject[] array = contentPage;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].SetActive(pageIndex == num);
				array = contentPage;
				num++;
				num2++;
			}
		}
	}
}
