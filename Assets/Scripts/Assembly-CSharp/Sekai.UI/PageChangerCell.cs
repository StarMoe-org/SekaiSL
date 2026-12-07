using UnityEngine;

namespace Sekai.UI
{
	public class PageChangerCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewDataClass
		{
		}

		[global::UnityEngine.SerializeField]
		private float width;

		[global::UnityEngine.SerializeField]
		private float posY;

		public float Width
		{
			get
			{
				return width;
			}
			set
			{
				width = value;
			}
		}

		public float PosY
		{
			get
			{
				return posY;
			}
			set
			{
				posY = value;
			}
		}
	}
}
