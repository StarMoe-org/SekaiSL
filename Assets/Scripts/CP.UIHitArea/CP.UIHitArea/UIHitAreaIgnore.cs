using UnityEngine;

namespace CP.UIHitArea
{
	[global::UnityEngine.AddComponentMenu("CP/UIHitArea/Ignore")]
	[global::UnityEngine.DisallowMultipleComponent]
	public sealed class UIHitAreaIgnore : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("除外理由のメモ（ロジックでは使用しない）")]
		[global::UnityEngine.SerializeField]
		private string reason;

		public string Reason => reason;
	}
}
