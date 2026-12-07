using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DialogHeader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText title;

		public global::Sekai.UI.CustomText Title => title;

		public string TitleText
		{
			get
			{
				return title.text;
			}
			set
			{
				title.text = value;
			}
		}

		public string TitleKey
		{
			get
			{
				return title.WordingKey;
			}
			set
			{
				title.SetWordingText(value);
			}
		}
	}
}
