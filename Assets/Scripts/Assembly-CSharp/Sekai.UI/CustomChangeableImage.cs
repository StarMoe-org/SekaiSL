using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Changeable Image")]
	public class CustomChangeableImage : CustomImage
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] sprites;

		public void ChangeSpriteIndex(int index)
		{
			sprite = sprites[index];
		}
	}
}
