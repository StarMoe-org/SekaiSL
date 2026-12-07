using UnityEngine;

namespace Sekai
{
	public interface ICustomSpriteRenderer
	{
		global::UnityEngine.Vector2 PixcelSize { get; set; }

		float Width { get; set; }

		float Height { get; set; }

		global::UnityEngine.Color BaseColor { get; set; }

		global::UnityEngine.Color MultiplicationColor { get; set; }

		int OrderInLayerOffset { get; set; }

		int SortingOrder { get; set; }

		string SortingLayerName { get; set; }

		global::UnityEngine.Vector2 Pivot { get; }

		void UpdateColor();

		void SetOrderInLayerOfGroup(int orderInLayer);

		void SetSortingLayerNameOfGroup(string sortingLayerName);
	}
}
