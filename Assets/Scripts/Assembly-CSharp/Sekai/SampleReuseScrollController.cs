using UnityEngine;

namespace Sekai
{
	public class SampleReuseScrollController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private FixedSizeReuseScroller scroller;

		private void Start()
		{
			scroller.onUpdateItem.AddListener((int _dataIndex, int _itemIndex, global::UnityEngine.GameObject _instace) =>
			{
				_instace.GetComponent<SampleReuseScrollItem>()?.Refresh(_dataIndex + 1);
			});
			scroller.UpdateAllItem();
		}
	}
}
