using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class IDCopyCompleteSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh id;

		public void Setup(string id)
		{
			this.id.text = id;
		}
	}
}
