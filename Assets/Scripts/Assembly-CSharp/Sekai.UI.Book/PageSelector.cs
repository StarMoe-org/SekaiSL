using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI.Book
{
	[global::UnityEngine.RequireComponent(typeof(BookView))]
	public class PageSelector : global::UnityEngine.MonoBehaviour
	{
		private void Start()
		{
			global::UnityEngine.UI.ILayoutElement componentInChildren = GetComponentInChildren<global::UnityEngine.UI.ILayoutElement>();
			global::UnityEngine.Component component = ((componentInChildren == null) ? null : (componentInChildren as global::UnityEngine.Component));
			if (component != null)
			{
				global::UnityEngine.Transform transform = component.transform;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
				global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			}
			BookView book = GetComponent<BookView>();
			global::UnityEngine.UI.Selectable[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.UI.Selectable>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.UI.Selectable selectable = componentsInChildren[(nint)num];
				global::UnityEngine.Matrix4x4 matrix4x = book.transform.localToWorldMatrix.inverse * selectable.transform.localToWorldMatrix;
				global::UnityEngine.Vector2 resolution = book.Resolution;
				float x = matrix4x.m03 / resolution.x;
				global::UnityEngine.EventSystems.EventTrigger eventTrigger = selectable.gameObject.AddComponent<global::UnityEngine.EventSystems.EventTrigger>();
				global::UnityEngine.EventSystems.EventTrigger.Entry entry = new global::UnityEngine.EventSystems.EventTrigger.Entry();
				entry.eventID = global::UnityEngine.EventSystems.EventTriggerType.Select;
				entry.callback.AddListener((global::UnityEngine.EventSystems.BaseEventData eventData) =>
				{
					BookView bookView = book;
					float num3 = x;
					float changeValue;
					if ((float)global::System.Math.Floor(num3 + 0.5f) == float.PositiveInfinity)
					{
						changeValue = -2.1474836E+09f;
					}
					else
					{
						float num4 = (float)global::System.Math.Floor(num3 + 0.5f);
						changeValue = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
					bookView.SetChangeValue(changeValue);
					bookView.CurrentPosition = bookView.CurrentPageIndex;
				});
				eventTrigger.triggers.Add(entry);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
