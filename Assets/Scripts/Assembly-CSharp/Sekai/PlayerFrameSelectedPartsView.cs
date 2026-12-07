using System;
using UnityEngine;

namespace Sekai
{
	public class PlayerFrameSelectedPartsView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private PlayerFrameSelectedPartsVisibleItem[] _partObjects;

		public void Setup(global::System.Action<int> onClick)
		{
			PlayerFrameSelectedPartsVisibleItem[] partObjects = _partObjects;
			if (partObjects == null)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (num < partObjects.Length)
			{
				if (!(partObjects[(nint)num] == null))
				{
					_partObjects[(nint)num].Setup(num2, onClick);
				}
				partObjects = _partObjects;
				num++;
				num2++;
			}
		}

		public void RefreshSelectedPart(PlayerFramePartPosition position)
		{
			PlayerFrameSelectedPartsVisibleItem[] partObjects = _partObjects;
			if (partObjects == null)
			{
				return;
			}
			for (long num = 0L; num < partObjects.Length; num++)
			{
				if (!(partObjects[(nint)num] == null))
				{
					_partObjects[(nint)num].SetActive((uint)position == num);
				}
				partObjects = _partObjects;
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
