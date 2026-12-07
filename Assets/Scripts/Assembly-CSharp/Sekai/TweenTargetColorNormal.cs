using UnityEngine;

namespace Sekai
{
	public class TweenTargetColorNormal : ITweenTargetComponent
	{
		private global::UnityEngine.SpriteRenderer sprite;

		public bool IsExist => sprite != null;

		public global::UnityEngine.Vector3 LocalPosition { get; set; }

		public global::UnityEngine.Vector3 LocalRotation { get; set; }

		public global::UnityEngine.Vector3 LocalScale { get; set; }

		public global::UnityEngine.Color Color
		{
			get
			{
				return sprite.color;
			}
			set
			{
				sprite.color = value;
			}
		}

		public float Alpha
		{
			get
			{
				return sprite.color.a;
			}
			set
			{
				global::UnityEngine.Color color = sprite.color;
				sprite.color = new global::UnityEngine.Color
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
			sprite = targetObject.GetComponent<global::UnityEngine.SpriteRenderer>();
		}
	}
}
