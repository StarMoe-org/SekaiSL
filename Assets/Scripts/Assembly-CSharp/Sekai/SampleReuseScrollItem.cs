using Beebyte.Obfuscator;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class SampleReuseScrollItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Text text;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int num)
		{
			text.text = ((int)num).ToString();
		}
	}
}
