using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Selectable")]
	public class CustomSelectable : global::UnityEngine.UI.Selectable
	{
		protected override void Awake()
		{
			base.Awake();
			CustomSelectableDefine.SetDefalutValue(this);
		}
	}
}
