using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomTextMesh))]
	public class FillNumber : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private int number;

		[global::UnityEngine.SerializeField]
		private int digit;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color mainColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color subColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		private global::Sekai.UI.CustomTextMesh textMesh;

		private void Start()
		{
			Setup();
		}

		public void Setup()
		{
			if (textMesh == null)
			{
				textMesh = GetComponent<global::Sekai.UI.CustomTextMesh>();
			}
		}

		public void UpdateNumber()
		{
			if (textMesh == null)
			{
				textMesh = GetComponent<global::Sekai.UI.CustomTextMesh>();
				if (textMesh == null)
				{
					return;
				}
			}
			string text = number.ToString();
			int num = digit;
			int length = text.Length;
			string text2 = string.Empty;
			if (num - length >= 1)
			{
				int num2 = num - length;
				while (true)
				{
					text2 += "0";
					if (num2 == 1)
					{
						break;
					}
					num2 += -1;
				}
			}
			textMesh.text = "<color=" + ColorUtility.ToColorCode(subColor) + ">" + text2 + "</color><color=" + ColorUtility.ToColorCode(mainColor) + ">" + text + "</color>";
		}

		public void SetNumber(int number)
		{
			this.number = number;
			UpdateNumber();
		}

		public void OnEnable()
		{
			UpdateNumber();
		}
	}
}
