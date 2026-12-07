using Sekai.Extensions;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public abstract class BaseNoteView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.SpriteRenderer spriteRenderer;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Renderer[] noteRenderers;

		protected global::UnityEngine.Vector2 spawnPosition;

		protected global::UnityEngine.Vector2[] judgmentPositions;

		protected global::Sekai.Live.INote note;

		protected float posZ;

		public virtual void Setup(global::UnityEngine.Vector2 spawnPosition, global::UnityEngine.Vector2[] judgmentPositions, float noteShowRate)
		{
			this.spawnPosition = spawnPosition;
			this.judgmentPositions = judgmentPositions;
			transform.localScale = global::UnityEngine.Vector3.zero;
			if (!noteRenderers.IsNullOrEmpty())
			{
				global::UnityEngine.Renderer[] array = noteRenderers;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].material.SetFloat("_NoteShowRate", noteShowRate);
					array = noteRenderers;
					num++;
					num2++;
				}
			}
		}

		public virtual void Move()
		{
			if (!(note.Progress <= 0f))
			{
				float progress = global::Sekai.Live.LiveConfig.GetNoteViewProgress(note.Progress);
				base.transform.localPosition = CalcNotePosition(ref progress);
				global::UnityEngine.Transform transform = base.transform;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = progress * x,
					y = progress * y,
					z = progress * z
				};
				int laneStart = note.LaneStart;
				int laneEnd = note.LaneEnd;
				int laneEnd2 = note.LaneEnd;
				int laneStart2 = note.LaneStart;
				global::UnityEngine.Vector2[] array = judgmentPositions;
				global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
				int num = array.Length;
				global::UnityEngine.Color color = spriteRenderer.color;
				this.spriteRenderer.color = new global::UnityEngine.Color
				{
					r = (((float)laneStart + (float)laneEnd) * 0.5f + 0.5f) / (float)num,
					g = ((float)laneEnd2 - (float)laneStart2 + 0.5f) / (float)num,
					b = progress,
					a = color.a
				};
			}
			else
			{
				base.transform.localScale = global::UnityEngine.Vector3.zero;
			}
		}

		public virtual void Spawn(global::Sekai.Live.INote note, float posZ)
		{
			this.note = note;
			this.posZ = posZ;
			gameObject.SetActive(value: true);
			int laneStart = note.LaneStart;
			int laneEnd = note.LaneEnd;
			int laneEnd2 = note.LaneEnd;
			int laneStart2 = note.LaneStart;
			global::UnityEngine.Vector2[] array = judgmentPositions;
			global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
			int num = array.Length;
			global::UnityEngine.Color color = spriteRenderer.color;
			this.spriteRenderer.color = new global::UnityEngine.Color
			{
				r = ((float)(laneEnd + laneStart) * 0.5f + 0.5f) / (float)num,
				g = ((float)(laneEnd2 - laneStart2) + 0.5f) / (float)num,
				a = color.a
			};
			this.spriteRenderer.size = LiveUtility.CalcSpriteRendererSize(laneEnd2 - laneStart2);
		}

		public virtual void Unspawn()
		{
			gameObject.SetActive(value: false);
			transform.localScale = global::UnityEngine.Vector3.zero;
		}

		public virtual void Change(global::UnityEngine.Vector2 vector)
		{
		}

		protected virtual global::UnityEngine.Vector3 CalcNotePosition(ref float progress)
		{
			global::Sekai.Live.INote note = this.note;
			global::UnityEngine.Vector2[] array = judgmentPositions;
			int laneStart = note.LaneStart;
			int num = array.Length;
			global::Sekai.Live.INote note2 = this.note;
			global::UnityEngine.Vector2 vector = array[laneStart];
			global::UnityEngine.Vector2 vector2 = judgmentPositions[note2.LaneEnd];
			global::UnityEngine.Vector2 vector3 = spawnPosition;
			float z = posZ;
			float num2 = progress;
			return new global::UnityEngine.Vector3
			{
				x = vector3.x + (vector.x + (vector2.x - vector.x) * 0.5f - vector3.x) * num2,
				y = vector3.y + (vector.y + (vector2.y - vector.y) * 0.5f - vector3.y) * num2,
				z = z
			};
		}
	}
}
