using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CopyProfileCardDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _thumbnail;

		public void Setup(global::UnityEngine.Texture texture)
		{
			_thumbnail.texture = texture;
		}

		protected override void OnFinishCloseAnimationCallback()
		{
			_thumbnail.texture = null;
			base.OnFinishCloseAnimationCallback();
		}
	}
}
