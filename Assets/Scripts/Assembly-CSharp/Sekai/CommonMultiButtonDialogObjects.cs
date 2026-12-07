using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class CommonMultiButtonDialogObjects
	{
		[global::UnityEngine.SerializeField]
		private string key;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton dialogButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh dialogButtonLabelMesh;

		public string Key => key;

		public global::Sekai.UI.CustomButton DialogButton => dialogButton;

		public global::Sekai.UI.CustomTextMesh DialogButtonLabelMesh => dialogButtonLabelMesh;
	}
}
