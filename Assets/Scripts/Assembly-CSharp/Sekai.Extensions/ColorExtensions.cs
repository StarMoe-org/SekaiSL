using System.Text;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class ColorExtensions
	{
		public static string ToColorCode(this global::UnityEngine.Color color)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder("#");
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(UnityEngine.ColorUtility.ToHtmlStringRGBA(color));
			return stringBuilder.ToString();
		}
	}
}
