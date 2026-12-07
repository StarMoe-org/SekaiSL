using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace CP
{
	public class StatsParameter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Text valueText;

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
			string text = ((int)value).ToString();
			valueText.text = text;
		}

		public void SetValue(float value)
		{
			string text = ((float)value).ToString(global::System.Globalization.CultureInfo.InvariantCulture);
			valueText.text = text;
		}

		public void SetValue(string value)
		{
			valueText.text = value;
		}
	}
}
