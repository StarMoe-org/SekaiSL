using System;
using Sekai.UI;

namespace Sekai
{
	public class PieceOfMemoryInteraction : global::Sekai.UI.ButtonViewInteractionBase
	{
		private global::System.Action _onPress;

		public void Initialize(global::System.Action onPress)
		{
			_onPress = onPress;
		}

		public override void OnPressed()
		{
			_onPress();
		}
	}
}
