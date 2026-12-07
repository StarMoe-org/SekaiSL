using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Text))]
	public class HorizontalScrollText : global::UnityEngine.EventSystems.UIBehaviour, global::UnityEngine.UI.IMeshModifier
	{
		public enum ScrollRuleType
		{
			Always,
			OnlyOnOverflow
		}

		private const int VERTEX_COUNT_PER_CHAR = 6;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Text text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform viewPort;

		[global::UnityEngine.SerializeField]
		private float scrollSpeed = 1f;

		[global::UnityEngine.SerializeField]
		private bool playOnAwake = true;

		[global::UnityEngine.SerializeField]
		private ScrollRuleType ruleType;

		[global::UnityEngine.SerializeField]
		private bool isLoop = true;

		[global::UnityEngine.SerializeField]
		private float playDelayTimeSec;

		private float movedValue;

		private bool stopRequest;

		private float playDelayTime;

		public string Text
		{
			get
			{
				return text.text;
			}
			set
			{
				text.text = value;
			}
		}

		public bool IsPlaying { get; private set; }

		public void ModifyMesh(global::UnityEngine.Mesh mesh)
		{
		}

		public void ModifyMesh(global::UnityEngine.UI.VertexHelper verts)
		{
			if (IsActive())
			{
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
				verts.GetUIVertexStream(list);
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> stream = list;
				OnModifyInternal(ref stream);
				verts.Clear();
				verts.AddUIVertexTriangleStream(list);
			}
		}

		public void Play()
		{
			float num = playDelayTimeSec;
			IsPlaying = true;
			playDelayTime = num;
		}

		public void Stop()
		{
			movedValue = 0f;
			stopRequest = true;
		}

		public void ResetPosition()
		{
			movedValue = 0f;
		}

		private bool IsFinish(ref global::System.Collections.Generic.List<global::UnityEngine.UIVertex> stream, int totalCharCount)
		{
			global::UnityEngine.UIVertex uIVertex = stream[totalCharCount * 6 + -5];
			global::UnityEngine.RectTransform rectTransform = viewPort;
			float num = movedValue;
			global::UnityEngine.Vector2 anchorMin = rectTransform.anchorMin;
			return uIVertex.position.x + num < anchorMin.x;
		}

		private void OnModifyInternal(ref global::System.Collections.Generic.List<global::UnityEngine.UIVertex> stream)
		{
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = stream;
			int count = list.Count;
			if (count < 6)
			{
				return;
			}
			int num;
			if (ruleType == ScrollRuleType.OnlyOnOverflow)
			{
				global::UnityEngine.UIVertex uIVertex = list[count + -5];
				global::UnityEngine.UIVertex uIVertex2 = stream[0];
				if (!((transform as global::UnityEngine.RectTransform).rect.width < uIVertex.position.x - uIVertex2.position.x))
				{
					num = 0;
					goto IL_03db;
				}
			}
			if (stopRequest)
			{
				movedValue = 0f;
				stopRequest = false;
				num = 1;
			}
			else if (!(playDelayTime <= 0f))
			{
				num = 1;
			}
			else if (IsFinish(ref stream, (int)((ulong)(count * 715827883L) >> 32) + (int)((ulong)(count * 715827883L) >> 63)) && isLoop)
			{
				global::UnityEngine.Vector2 anchoredPosition = viewPort.anchoredPosition;
				global::UnityEngine.Rect rect = viewPort.rect;
				global::UnityEngine.UIVertex uIVertex3 = stream[0];
				movedValue = anchoredPosition.x + rect.width - uIVertex3.position.x;
				num = 1;
			}
			else if (IsFinish(ref stream, (int)((ulong)(count * 715827883L) >> 32) + (int)((ulong)(count * 715827883L) >> 63)))
			{
				num = 1;
			}
			else if (!IsPlaying)
			{
				num = 1;
			}
			else
			{
				movedValue -= global::UnityEngine.Time.deltaTime * scrollSpeed;
				num = 1;
			}
			IL_03db:
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list2 = stream;
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				global::UnityEngine.UIVertex uIVertex4 = list2[num2];
				float x;
				if (num == 0)
				{
					x = uIVertex4.position.x;
				}
				else
				{
					float num3 = movedValue;
					x = uIVertex4.position.x + num3;
				}
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list3 = stream;
				global::UnityEngine.UIVertex value = uIVertex4;
				value.position = new global::UnityEngine.Vector3
				{
					x = x,
					y = uIVertex4.position.y,
					z = uIVertex4.position.z
				};
				list3[num2] = value;
				list2 = stream;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			IsPlaying = playOnAwake;
		}

		private void LateUpdate()
		{
			if (stopRequest)
			{
				text.SetVerticesDirty();
				IsPlaying = false;
			}
			else if (IsPlaying)
			{
				text.SetVerticesDirty();
				playDelayTime -= global::UnityEngine.Time.deltaTime;
			}
		}
	}
}
