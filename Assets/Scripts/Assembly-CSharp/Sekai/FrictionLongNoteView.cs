using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class FrictionLongNoteView : LongNoteView
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.SpriteRenderer centerIconRenderer;

		public override void Move()
		{
			if (!(base.note.Progress <= 0f))
			{
				float progress = CalcProgress();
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
				base.transform.localPosition = CalcNotePosition(ref progress);
				int laneStart = base.note.LaneStart;
				int laneEnd = base.note.LaneEnd;
				int laneEnd2 = base.note.LaneEnd;
				int laneStart2 = base.note.LaneStart;
				global::UnityEngine.Vector2[] array = judgmentPositions;
				global::UnityEngine.SpriteRenderer spriteRenderer = base.spriteRenderer;
				int num = array.Length;
				global::UnityEngine.Color color = spriteRenderer.color;
				base.spriteRenderer.color = new global::UnityEngine.Color
				{
					r = ((float)(laneEnd + laneStart) * 0.5f + 0.5f) / (float)num,
					g = ((float)(laneEnd2 - laneStart2) + 0.5f) / (float)num,
					b = progress,
					a = color.a
				};
				centerIconRenderer.color = new global::UnityEngine.Color
				{
					r = ((float)(laneEnd + laneStart) * 0.5f + 0.5f) / (float)num,
					g = ((float)(laneEnd2 - laneStart2) + 0.5f) / (float)num,
					b = progress,
					a = color.a
				};
				if (base.note.Category == global::Sekai.Live.NoteCategory.Long || base.note.Category == global::Sekai.Live.NoteCategory.FrictionLong || base.note.Category == global::Sekai.Live.NoteCategory.FrictionHideLong)
				{
					global::Sekai.Live.INote note = base.note;
					base.spriteRenderer.size = LiveUtility.CalcSpriteRendererSize(note.LaneEndF - base.note.LaneStartF);
				}
			}
			else
			{
				base.transform.localScale = global::UnityEngine.Vector3.zero;
			}
		}
	}
}
