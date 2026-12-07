using System;
using Sekai.ApiData;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public class SiteEnvironmentSelectCell : ListViewItem
	{
		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selected;

		

		public void SetSelected(bool isSelected)
		{
			_selected.SetActive(isSelected);
		}

		public void SetSelected(int phenomenaId)
		{
			
			global::UnityEngine.GameObject selected = _selected;
			int num;
			{
				num = 0;
			}
			selected.SetActive(num == phenomenaId);
		}
	}
}
