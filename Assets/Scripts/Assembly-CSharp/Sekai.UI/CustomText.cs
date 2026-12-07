using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Text")]
	public class CustomText : global::UnityEngine.UI.Text, ICustomText
	{
		[global::UnityEngine.SerializeField]
		private bool useWordingKey = true;

		[global::UnityEngine.SerializeField]
		protected string wordingKey;

		private object[] formatArgs;

		public string Text => text;

		public global::UnityEngine.RectTransform RectTransform => rectTransform;

		public float PreferredHeight => preferredHeight;

		public float FontSize
		{
			get
			{
				return fontSize;
			}
			set
			{
				int num;
				if (value == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					num = ((value == value) ? ((!(value < 2.1474836E+09f)) ? int.MaxValue : ((value > -2.1474836E+09f) ? ((int)value) : int.MinValue)) : 0);
				}
				fontSize = num;
			}
		}

		public string WordingKey
		{
			get
			{
				return wordingKey;
			}
			set
			{
				wordingKey = value;
			}
		}

		public bool UseWordingKey
		{
			get
			{
				return useWordingKey;
			}
			set
			{
				useWordingKey = value;
			}
		}

		protected override void Start()
		{
			base.Start();
			UpdateWordingText();
		}

		public void UpdateWordingText()
		{
			if (useWordingKey && wordingKey != string.Empty)
			{
				string key = wordingKey;
				object[] array = formatArgs;
				string format = global::Sekai.WordingManager.Get(key);
				if (array != null)
				{
					text = string.Format(format, formatArgs);
				}
				else
				{
					text = format;
				}
			}
		}

		public void SetWordingKey(string key)
		{
			wordingKey = key;
			formatArgs = null;
		}

		public void SetWordingText(string key)
		{
			wordingKey = key;
			formatArgs = null;
			UpdateWordingText();
		}

		public void SetWordingKey(string key, params object[] args)
		{
			wordingKey = key;
			formatArgs = args;
		}

		public void SetWordingText(string key, params object[] args)
		{
			wordingKey = key;
			formatArgs = args;
			UpdateWordingText();
		}

		public void SetDefaultFontDB()
		{
			font = global::UnityEngine.Resources.Load<global::UnityEngine.Font>("Font/FOT-RodinNTLGPro-DB");
		}

		public void SetDefaultFontEB()
		{
			font = global::UnityEngine.Resources.Load<global::UnityEngine.Font>("Font/FOT-RodinNTLGPro-EB");
		}

		public void SetText(string value, bool breakSpace = false)
		{
			text = ((!breakSpace) ? global::Sekai.UITextUtility.ChangeNonBreakingSpace(value) : value);
		}
	}
}
