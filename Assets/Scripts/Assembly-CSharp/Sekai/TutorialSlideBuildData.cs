using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class TutorialSlideBuildData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Texture2D> imageList;

		public global::System.Collections.Generic.List<global::UnityEngine.Texture2D> ImageList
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
	}
}
