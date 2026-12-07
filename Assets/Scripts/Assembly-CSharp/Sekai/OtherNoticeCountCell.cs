using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OtherNoticeCountCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh text;

		public void Refresh(string content)
		{
			text.SetText(content);
		}
	}
}
