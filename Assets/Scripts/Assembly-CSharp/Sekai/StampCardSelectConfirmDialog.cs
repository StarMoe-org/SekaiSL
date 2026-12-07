using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StampCardSelectConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _card;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cardParent;

		protected global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> _cards;

		public void Setup(string[] cardNameList)
		{
			_cards = new global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh>(cardNameList.Length);
			if (cardNameList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				string value = cardNameList[(nint)num];
				global::Sekai.UI.CustomTextMesh customTextMesh = global::UnityEngine.Object.Instantiate(_card, _cardParent);
				customTextMesh.SetText(value);
				_cards.Add(customTextMesh);
				if (num + 1L >= cardNameList.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
