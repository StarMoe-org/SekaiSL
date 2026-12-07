using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class TweenTargetColorUnityUI : ITweenTargetComponent
	{
		private global::UnityEngine.UI.Graphic graphic;

		public bool IsExist => graphic != null;

		public global::UnityEngine.Vector3 LocalPosition { get; set; }

		public global::UnityEngine.Vector3 LocalRotation { get; set; }

		public global::UnityEngine.Vector3 LocalScale { get; set; }

		public global::UnityEngine.Color Color
		{
			get
			{
				return graphic.color;
			}
			set
			{
				graphic.color = value;
			}
		}

		public float Alpha
		{
			get
			{
				return graphic.color.a;
			}
			set
			{
				global::UnityEngine.Color color = graphic.color;
				graphic.color = new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = value
				};
			}
		}

		public void Initialize(global::UnityEngine.GameObject targetObject)
		{
			graphic = targetObject.GetComponent<global::UnityEngine.UI.Graphic>();
		}
	}
}
