using UnityEngine;
using UnityEngine.UI;

namespace CP
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasRenderer))]
	public class ClickDetector : global::UnityEngine.UI.Graphic
	{
		protected override void OnPopulateMesh(global::UnityEngine.UI.VertexHelper vh)
		{
			vh.Clear();
		}
	}
}
