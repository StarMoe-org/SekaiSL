using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StampCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public MasterStampModel StampModel { get; set; }

			public UserStamp UserStamp { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader texLoader;

		private ViewData data;

		public ViewData Data => data;

		public global::System.Action<global::Sekai.StampCell> OnClick { get; set; }

		private void Awake()
		{
		}

		public void Setup(ViewData viewData)
		{
			data = viewData;
			ViewData viewData2 = data;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (viewData2 != null)
			{
				if (!viewData2.StampModel.IsExist)
				{
					gameObject = texLoader.gameObject;
					active = false;
				}
				else
				{
					MasterStampModel stampModel = data.StampModel;
					texLoader.Load(AssetBundleNames.GetStampBundleName(stampModel.AssetBundleName), data.StampModel.AssetBundleName);
					gameObject = texLoader.gameObject;
					active = true;
				}
			}
			else
			{
				gameObject = texLoader.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			if (data != null)
			{
				OnClick?.Invoke(this);
			}
		}
	}
}
