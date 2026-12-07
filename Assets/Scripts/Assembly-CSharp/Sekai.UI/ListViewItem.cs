using UnityEngine;

namespace Sekai.UI
{
	public class ListViewItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float sizeX;

		[global::UnityEngine.SerializeField]
		private float sizeY;

		protected int currentIndex;

		public global::UnityEngine.Vector3 SettingAnchoredPosition { get; set; }

		public float SizeX => sizeX;

		public float SizeY => sizeY;

		public int CurrentIndex => currentIndex;

		public virtual void SetData(int index)
		{
			currentIndex = index;
		}
	}
}
