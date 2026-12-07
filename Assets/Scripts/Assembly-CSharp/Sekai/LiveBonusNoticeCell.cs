using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LiveBonusNoticeCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText messgeText;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(string message)
		{
			messgeText.text = message;
		}
	}
}
