using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Menu
{
	public class PamphletBuildData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.HeaderAttribute("閉じれるようにするフラグ")]
		[global::UnityEngine.SerializeField]
		private bool isCanClose;

		[global::UnityEngine.HeaderAttribute("片開き")]
		[global::UnityEngine.SerializeField]
		private bool isHalf = true;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("最初に開くページ")]
		private int defaultPage;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("画像設定")]
		private global::System.Collections.Generic.List<global::UnityEngine.Texture> imageList;

		public global::System.Collections.Generic.List<global::UnityEngine.Texture> ImageList
		{
			get
			{
				return imageList;
			}
			set
			{
				imageList = value;
			}
		}

		public bool IsCanClose => isCanClose;

		public bool IsHalf => isHalf;

		public int DefaultPage => defaultPage;
	}
}
