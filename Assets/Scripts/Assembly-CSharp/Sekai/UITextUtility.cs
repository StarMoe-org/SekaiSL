using System.Text;
using CP;
using CP.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UITextUtility
	{
		public static void UpdateFittingShowAreaText(string str, global::UnityEngine.UI.Text text, global::UnityEngine.RectTransform showArea)
		{
			if (!(text == null) && !(showArea == null))
			{
				text.text = str;
				global::UnityEngine.Rect rect = showArea.rect;
				float preferredWidth = text.preferredWidth;
				if (!(rect.width < preferredWidth))
				{
					return;
				}
				if (str == string.Empty)
				{
					object[] array = new object[2]
					{
						showArea.rect.width,
						null
					};
					object obj = text.preferredWidth;
					string formatMessage;
					if (obj != null)
					{
						array[1] = obj;
						formatMessage = "文字列が空なのに表示領域を超えている. showArea.rect.widt.{0} text.preferredWidth.{1}";
					}
					else
					{
						array[1] = obj;
						formatMessage = "文字列が空なのに表示領域を超えている. showArea.rect.widt.{0} text.preferredWidth.{1}";
					}
					global::CP.LogUtility.LogError(formatMessage, array);
					return;
				}
				text.text = "...";
				float preferredWidth2 = text.preferredWidth;
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				char value = str[0];
				int num = 0;
				while (true)
				{
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(value);
					text.text = stringBuilder.ToString();
					global::UnityEngine.Rect rect2 = showArea.rect;
					float preferredWidth3 = text.preferredWidth;
					if (rect2.width < preferredWidth2 + preferredWidth3)
					{
						break;
					}
					value = str[num + 1];
					num++;
				}
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Remove(num, 1);
				text.text = string.Format("{0}" + "...", stringBuilder.ToString());
			}
			else
			{
				object[] array = new object[2]
				{
					text == null,
					null
				};
				object obj2 = showArea == null;
				if (obj2 != null)
				{
					array[1] = obj2;
					global::CP.LogUtility.LogError("textかshowAreaがnull. text is null.{0} showArea is null.{1}", array);
				}
				else
				{
					array[1] = obj2;
					global::CP.LogUtility.LogError("textかshowAreaがnull. text is null.{0} showArea is null.{1}", array);
				}
			}
		}

		public static void UpdateFittingShowAreaText(string str, global::Sekai.UI.CustomTextMesh text, global::UnityEngine.RectTransform showArea)
		{
			if (!(text == null) && !(showArea == null))
			{
				text.text = str;
				global::UnityEngine.Rect rect = showArea.rect;
				float preferredWidth = text.preferredWidth;
				if (!(rect.width < preferredWidth))
				{
					return;
				}
				if (str == string.Empty)
				{
					object[] array = new object[2]
					{
						showArea.rect.width,
						null
					};
					object obj = text.preferredWidth;
					string formatMessage;
					if (obj != null)
					{
						array[1] = obj;
						formatMessage = "文字列が空なのに表示領域を超えている. showArea.rect.widt.{0} text.preferredWidth.{1}";
					}
					else
					{
						array[1] = obj;
						formatMessage = "文字列が空なのに表示領域を超えている. showArea.rect.widt.{0} text.preferredWidth.{1}";
					}
					global::CP.LogUtility.LogError(formatMessage, array);
					return;
				}
				text.text = "...";
				float preferredWidth2 = text.preferredWidth;
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				char value = str[0];
				int num = 0;
				while (true)
				{
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(value);
					text.text = stringBuilder.ToString();
					global::UnityEngine.Rect rect2 = showArea.rect;
					float preferredWidth3 = text.preferredWidth;
					if (rect2.width < preferredWidth2 + preferredWidth3)
					{
						break;
					}
					value = str[num + 1];
					num++;
				}
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Remove(num, 1);
				text.text = string.Format("{0}" + "...", stringBuilder.ToString());
			}
			else
			{
				object[] array = new object[2]
				{
					text == null,
					null
				};
				object obj2 = showArea == null;
				if (obj2 != null)
				{
					array[1] = obj2;
					global::CP.LogUtility.LogError("textかshowAreaがnull. text is null.{0} showArea is null.{1}", array);
				}
				else
				{
					array[1] = obj2;
					global::CP.LogUtility.LogError("textかshowAreaがnull. text is null.{0} showArea is null.{1}", array);
				}
			}
		}

		public static string ChangeNonBreakingSpace(string str)
		{
			return str.ChangeNonBreakingSpace();
		}
	}
}
