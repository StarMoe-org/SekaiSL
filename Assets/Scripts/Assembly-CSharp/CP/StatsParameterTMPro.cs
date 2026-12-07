using System.Globalization;
using Cysharp.Text;
using TMPro;
using UnityEngine;

namespace CP
{
	public class StatsParameterTMPro : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI valueText;

		public bool IsActive
		{
			get
			{
				return gameObject.activeSelf;
			}
			set
			{
				gameObject.SetActive(value);
			}
		}

		public void SetValue(int value)
		{
			valueText.SetText(((int)value).ToString(), syncTextInputBox: false);
		}

		public void SetValue(float value)
		{
			valueText.SetText(((float)value).ToString(global::System.Globalization.CultureInfo.InvariantCulture), syncTextInputBox: false);
		}

		public void SetValue(global::Cysharp.Text.Utf16ValueStringBuilder sb)
		{
			valueText.SetText(sb);
		}
	}
}
