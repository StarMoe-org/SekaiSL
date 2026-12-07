using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Live;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace Sekai
{
	public class InputTimeEffectList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject targetObject;

		[global::UnityEngine.SerializeField]
		private InputTimeEffect effectPrefab;

		private global::UnityEngine.RectTransform start;

		private global::UnityEngine.RectTransform judgment;

		private global::System.Collections.Generic.List<global::Sekai.InputTimeEffect> effectList;

		private const int EffectCount = 5;

		private static readonly float baseTime = 1.4666667f;

		private static readonly float loopTime = 2f;

		private global::UnityEngine.UI.GraphicRaycaster m_Raycaster;

		private global::UnityEngine.EventSystems.PointerEventData m_PointerEventData;

		private global::UnityEngine.EventSystems.EventSystem m_EventSystem;

		public float currentNoteSpeed;

		public void Setup(global::UnityEngine.UI.GraphicRaycaster raycaster, global::UnityEngine.RectTransform start, global::UnityEngine.RectTransform judgment, global::UnityEngine.Sprite sprite)
		{
			m_Raycaster = raycaster;
			this.start = start;
			this.judgment = judgment;
			m_EventSystem = global::UnityEngine.EventSystems.EventSystem.current;
			if (effectList != null)
			{
				return;
			}
			effectList = new global::System.Collections.Generic.List<global::Sekai.InputTimeEffect>();
			int num = 5;
			while (true)
			{
				InputTimeEffect inputTimeEffect = UnityEngine.Object.Instantiate(effectPrefab, transform);
				inputTimeEffect.gameObject.SetActive(value: false);
				inputTimeEffect.NoteFrame.sprite = sprite;
				effectList.Add(inputTimeEffect);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			global::Sekai.Live.LiveConfig.LoadMasterConfig();
		}

		public void EffectUpdate(float currentTime, float targetTime, int targetIndex)
		{
			if (targetIndex == -1)
			{
				return;
			}
			double realtimeSinceStartupAsDouble = global::UnityEngine.Time.realtimeSinceStartupAsDouble;
			float noteDisplayOffsetTime = global::Sekai.Live.LiveConfig.GetNoteDisplayOffsetTime(currentNoteSpeed);
			float num = baseTime;
			float num2 = loopTime;
			global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.EnhancedTouch.Touch> activeTouches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
			if (activeTouches.Count < 1)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				UnityEngine.InputSystem.EnhancedTouch.Touch touch = activeTouches[num3];
				if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
				{
					m_PointerEventData = new global::UnityEngine.EventSystems.PointerEventData(m_EventSystem);
					m_PointerEventData.position = touch.screenPosition;
					global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> list = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
					m_Raycaster.Raycast(m_PointerEventData, list);
					if (list.All((global::UnityEngine.EventSystems.RaycastResult v) => targetObject != v.gameObject))
					{
						break;
					}
					double time = touch.time;
					float num4 = baseTime;
					float num5 = loopTime;
					InputTimeEffect effect = GetEffect();
					effect.SetEffect(judgeTime: (!((float)(time - realtimeSinceStartupAsDouble) + targetTime < 1f / 12f - loopTime)) ? ((float)(time - realtimeSinceStartupAsDouble) + targetTime) : ((float)(time - realtimeSinceStartupAsDouble) + targetTime + loopTime), inputTime: (float)touch.time);
					float num6 = noteDisplayOffsetTime + ((float)(time - realtimeSinceStartupAsDouble) + currentTime);
					int num7;
					if ((currentTime - num) / num2 == float.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						float num8 = (currentTime - num) / num2;
						num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
					float num9 = (num6 - (num4 + num5 * (float)(num7 + targetIndex))) / noteDisplayOffsetTime;
					float num10 = 0f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					float noteViewProgress = global::Sekai.Live.LiveConfig.GetNoteViewProgress((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11))))));
					global::UnityEngine.Transform transform = effect.transform;
					if (transform is not null && !(transform is global::UnityEngine.RectTransform))
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
					float y = global::UnityEngine.Vector3.one.y;
					float z = global::UnityEngine.Vector3.one.z;
					float x = global::UnityEngine.Vector3.one.x;
					rectTransform.localScale = new global::UnityEngine.Vector3
					{
						x = noteViewProgress * x,
						y = noteViewProgress * y,
						z = noteViewProgress * z
					};
					global::UnityEngine.Vector3 localPosition = start.localPosition;
					global::UnityEngine.Vector3 localPosition2 = judgment.localPosition;
					global::UnityEngine.Vector3 localPosition3 = start.localPosition;
					rectTransform.localPosition = new global::UnityEngine.Vector3
					{
						x = localPosition.x + noteViewProgress * (localPosition2.x - localPosition3.x),
						y = localPosition.y + noteViewProgress * (localPosition2.y - localPosition3.y),
						z = localPosition.z + noteViewProgress * (localPosition2.z - localPosition3.z)
					};
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT);
				}
				if (num3 + 1 >= activeTouches.Count)
				{
					break;
				}
				num3++;
			}
		}

		private InputTimeEffect GetEffect()
		{
			return effectList.OrderBy((InputTimeEffect v) => v.inputTime).First();
		}
	}
}
