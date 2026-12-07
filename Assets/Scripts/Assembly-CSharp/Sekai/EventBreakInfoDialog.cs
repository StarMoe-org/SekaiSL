using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class EventBreakInfoDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _headerTextMesh;

		public void Setup()
		{
			_headerTextMesh.text = WordingManager.Get("MSG_EVENT_BREAK_TITLE");
			messageBodyTextMesh.text = WordingManager.Get("MSG_EVENT_BREAK_BODY");
		}
	}
}
