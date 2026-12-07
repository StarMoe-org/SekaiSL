using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CopyIdSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh roomIdText;

		public void Setup(string roomId)
		{
			roomIdText.SetText(roomId);
		}
	}
}
