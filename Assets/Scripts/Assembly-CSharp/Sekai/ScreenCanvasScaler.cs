using UnityEngine.UI;

namespace Sekai
{
	public class ScreenCanvasScaler : global::UnityEngine.UI.CanvasScaler
	{
		public void ForceUpdate()
		{
			OnEnable();
			Handle();
		}
	}
}
