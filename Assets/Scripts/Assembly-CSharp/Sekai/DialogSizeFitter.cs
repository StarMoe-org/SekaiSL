using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public sealed class DialogSizeFitter : global::UnityEngine.MonoBehaviour
	{
		public enum ViewType
		{
			Default,
			HasTab
		}

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.DialogSize, float> SIZE_DIC = new global::System.Collections.Generic.Dictionary<global::Sekai.DialogSize, float>
		{
			{
				DialogSize.Small,
				336f
			},
			{
				DialogSize.Medium,
				688f
			},
			{
				DialogSize.Large,
				1032f
			}
		};

		private static readonly float bottomPadding = 144f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform windowRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement paddingLayoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement content;

		public void Setup(DialogSize dialogSize, ViewType viewType = ViewType.Default)
		{
			if (!global::CP.GameObjectUtility.IsNull(paddingLayoutElement) && !global::CP.GameObjectUtility.IsNull(content) && SIZE_DIC.TryGetValue(dialogSize, out var value))
			{
				float preferredHeight = paddingLayoutElement.preferredHeight;
				global::UnityEngine.UI.LayoutElement layoutElement = content;
				float num = bottomPadding;
				layoutElement.preferredHeight = ((viewType != ViewType.HasTab || dialogSize != DialogSize.Large) ? (value - preferredHeight - num) : (value - preferredHeight - num + -72f));
			}
		}
	}
}
