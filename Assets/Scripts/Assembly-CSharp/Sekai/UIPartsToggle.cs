using UnityEngine;

namespace Sekai
{
	public class UIPartsToggle : UIPartsToggleBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject desableGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject offGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject onGroup;

		protected override void UpdateView(State state)
		{
			desableGroup.SetActive(state == State.Disable);
			offGroup.SetActive(state == State.Off);
			onGroup.SetActive(state == State.On);
		}
	}
}
