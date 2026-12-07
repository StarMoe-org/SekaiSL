using Cysharp.Threading.Tasks;

using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class ColorfulPassCellContentBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage productImage;

		

		public void SetProductImage(global::UnityEngine.Sprite sprite)
		{
			productImage.sprite = sprite;
		}
	}
}
