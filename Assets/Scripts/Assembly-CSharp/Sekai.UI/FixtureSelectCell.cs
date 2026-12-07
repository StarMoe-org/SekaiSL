using System;
using System.Collections.Generic;
using CP;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public class FixtureSelectCell : ListViewItem
	{
		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selected;

		[global::UnityEngine.SerializeField]
		private UIPartsIconInfoView _inPlacedLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _missionLabel;

		

		public global::System.Action OnClick { get; private set; }

		

		public int Index { get; private set; }

		

		

		public void SetSelected(bool isSelected)
		{
			selected.SetActive(isSelected);
		}

		public void SetSelected(int fixtureId, int textureId)
		{
			
		}

		

		

		public void RemoveAllEventDispatcher()
		{
			
			
			
			
		}

		private void OnDestroy()
		{
			RemoveAllEventDispatcher();
			OnClick = null;
		}
	}
}
