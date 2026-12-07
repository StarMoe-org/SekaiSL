using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CostumeWearableInfo : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh title;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frame;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh description;

		public void Setup(CostumeType costumeType)
		{
			float r;
			float g;
			float b;
			float a;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			global::UnityEngine.Color32 outlineColor;
			switch (costumeType)
			{
			case CostumeType.Mens:
			{
				r = ColorUtility.GENDER_MALE_COLOR.r;
				global::UnityEngine.Color gENDER_MALE_COLOR = ColorUtility.GENDER_MALE_COLOR;
				g = ColorUtility.GENDER_MALE_COLOR.g;
				b = ColorUtility.GENDER_MALE_COLOR.b;
				a = ColorUtility.GENDER_MALE_COLOR.a;
				title.SetText("MENS");
				customTextMesh = title;
				outlineColor = gENDER_MALE_COLOR;
				break;
			}
			default:
				title.SetText(string.Empty);
				customTextMesh = title;
				outlineColor = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
				break;
			case CostumeType.Ladies:
			{
				r = ColorUtility.GENDER_FEMALE_COLOR.r;
				global::UnityEngine.Color gENDER_FEMALE_COLOR = ColorUtility.GENDER_FEMALE_COLOR;
				g = ColorUtility.GENDER_FEMALE_COLOR.g;
				b = ColorUtility.GENDER_FEMALE_COLOR.b;
				a = ColorUtility.GENDER_FEMALE_COLOR.a;
				title.SetText("LADIES");
				customTextMesh = title;
				outlineColor = gENDER_FEMALE_COLOR;
				break;
			}
			}
			customTextMesh.outlineColor = outlineColor;
			frame.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			description.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}
	}
}
