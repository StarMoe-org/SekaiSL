using System;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.UI.BalloonView
{
	[global::System.SerializableAttribute]
	public class BalloonViewArea<T> : global::UnityEngine.MonoBehaviour where T : BalloonViewData
	{
		private enum LayoutType
		{
			Upper,
			Lower
		}

		[global::UnityEngine.SerializeField]
		private BalloonViewContent<T> contentPrefab;

		private static readonly string PrefabRootPath = "UI/UIParts/Renewal/UIPartsBalloonView/";

		public void ShowBalloon(T data, global::UnityEngine.RectTransform parent)
		{
			global::UnityEngine.Transform transform = this.transform;
			BalloonViewArea<T>.LayoutType layoutType = this.GetLayoutType((transform is null) ? null : (transform as global::UnityEngine.RectTransform), parent);
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(PrefabRootPath);
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(layoutType switch
			{
				BalloonViewArea<T>.LayoutType.Upper => "UIPartsUpperBalloonView", 
				BalloonViewArea<T>.LayoutType.Lower => "UIPartsLowerBalloonView", 
				_ => string.Empty, 
			});
			global::Sekai.UI.UIPartsBalloonView component = ((global::UnityEngine.GameObject)UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load(stringBuilder.ToString()), parent)).GetComponent<global::Sekai.UI.UIPartsBalloonView>();
			BalloonViewContent<T> balloonViewContent = contentPrefab;
			global::UnityEngine.Transform transform2 = this.transform;
			component.Setup(balloonViewContent, data, (transform2 is null) ? null : (transform2 as global::UnityEngine.RectTransform), parent).Forget();
		}

		private LayoutType GetLayoutType(global::UnityEngine.RectTransform area, global::UnityEngine.RectTransform parent)
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			area.GetWorldCorners(array);
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[4];
			parent.GetWorldCorners(array2);
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			if (2u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector2 vector = instance.WorldToScreenPoint(array[2]);
			global::Sekai.ScreenManager instance2 = global::Sekai.ScreenManager.Instance;
			if (2u >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (instance2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector2 vector2 = instance2.WorldToScreenPoint(array2[2]);
			global::UnityEngine.Vector2 sizeDelta = parent.sizeDelta;
			return (LayoutType)(((vector.y - (vector2.y + sizeDelta.y * -0.5f) < 0f) ? 1 : 0) & 1);
		}
	}
}
