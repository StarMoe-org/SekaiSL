using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsActionSetThumbnail : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _numText;

		public void Setup(int num)
		{
			_numText.SetText(string.Format(WordingManager.Get("WORD_THUMBNAIL_COUNT_FORMAT"), num));
			_numText.SetActive(value: true);
		}
	}
}
