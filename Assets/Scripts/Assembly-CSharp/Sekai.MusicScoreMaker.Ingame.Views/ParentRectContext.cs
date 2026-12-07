using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public struct ParentRectContext
	{
		public float Width;

		public float Height;

		public global::UnityEngine.Vector2 Position;

		public global::UnityEngine.Vector2 Size
		{
			get
			{
				float width = Width;
				float height = Height;
				return new global::UnityEngine.Vector2
				{
					x = width,
					y = height
				};
			}
		}

		public ParentRectContext(float width, float height, global::UnityEngine.Vector2 position)
		{
			this.Width = width;
			this.Height = height;
			this.Position = position;
		}
	}
}
