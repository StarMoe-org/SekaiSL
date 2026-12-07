using UnityEngine;

namespace CP.UIHitArea
{
	[global::UnityEngine.AddComponentMenu("CP/UIHitArea/Priority")]
	[global::UnityEngine.DisallowMultipleComponent]
	public sealed class UIHitAreaPriority : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("要求するティアのインデックス（UIHitAreaSettings.Tiersの0始まり）。-1=デフォルト（最も緩い基準）")]
		private int tierIndex = -1;

		public int TierIndex => tierIndex;
	}
}
