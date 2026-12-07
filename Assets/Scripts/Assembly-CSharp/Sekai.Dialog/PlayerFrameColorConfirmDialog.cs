using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;


using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class PlayerFrameColorConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _listPreviewButton;

		[global::UnityEngine.SerializeField]
		private PlayerFrameColorConfirmPartItem _partItemTemplate;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _partItemContainer;

		private readonly global::System.Collections.Generic.List<global::Sekai.Dialog.PlayerFrameColorConfirmPartItem> _partItems = new global::System.Collections.Generic.List<global::Sekai.Dialog.PlayerFrameColorConfirmPartItem>();

		

		

		
	}
}
