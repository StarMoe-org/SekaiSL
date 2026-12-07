using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BlockListItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private BlockUserItemView itemView;

		private int dataIndex;

		public global::System.Action<int> onClick;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int dataIndex, BlockUserViewData data)
		{
			BlockUserItemView blockUserItemView = itemView;
			this.dataIndex = dataIndex;
			blockUserItemView.Setup(data);
		}

		public void SetInteractableContent(bool interactable)
		{
			button.interactable = interactable;
		}

		private void Awake()
		{
			button.onClick.AddListener(() =>
			{
				global::CP.SystemUtility.SafeCallback(onClick, dataIndex);
			});
		}

		private void OnDestroy()
		{
			onClick = null;
		}
	}
}
