using Sekai.UI;
using UnityEngine;

namespace Sekai.Scripts.UI.Dialog
{
	public class PresetSubWindowDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _descriptionText;

		public void Setup(string description)
		{
			_descriptionText.text = description;
		}
	}
}
