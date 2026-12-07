using System;
using System.Collections.Generic;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class PairNoteLineView : global::UnityEngine.MonoBehaviour
	{
		private static readonly int PoolCount = 50;

		private global::UnityEngine.Renderer renderer;

		private global::UnityEngine.MeshFilter filter;

		private global::UnityEngine.Mesh mesh;

		private global::UnityEngine.Vector3[] vertices;

		private global::UnityEngine.Vector2[] uv;

		private int[] triangles;

		private global::System.Collections.Generic.List<global::Sekai.Live.INote> pairNotes;

		public global::UnityEngine.Material Material { get; private set; }

		public void Setup()
		{
			filter = gameObject.AddComponent<global::UnityEngine.MeshFilter>();
			renderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
			renderer.material = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Materials/Ingame/PairNoteLine");
			Material = renderer.material;
			Material.SetTexture("Texture", AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>(global::Sekai.Live.LiveConfig.NoteBundleName, "textures/simultaneousLine"));
			pairNotes = new global::System.Collections.Generic.List<global::Sekai.Live.INote>(PoolCount);
			mesh = new global::UnityEngine.Mesh();
			vertices = new global::UnityEngine.Vector3[(PoolCount & 0x3FFFFFFF) << 2];
			uv = new global::UnityEngine.Vector2[(PoolCount & 0x3FFFFFFF) << 2];
			triangles = new int[PoolCount * 6];
			long num = 0L;
			int num2 = 3;
			long num3 = 3L;
			long num4 = 0L;
			int num5 = 0;
			while (num < PoolCount)
			{
				uv[num2 + -3] = default;
				uv[num2 + -2] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				uv[num2 + -1] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				uv[(nint)num3] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				int[] array = triangles;
				array[(nint)num4] = num2 + -3;
				array[num5 + 1] = num2 + -2;
				array[num5 + 2] = num2 + -1;
				array[num5 + 3] = num2 + -1;
				array[num5 + 4] = num2 + -2;
				array[num5 + 5] = num2;
				num++;
				num3 = (uint)(num2 + 4);
				num2 += 4;
				num4 = (uint)(num5 + 6);
				num5 += 6;
			}
			mesh.vertices = vertices;
			mesh.uv = uv;
			mesh.triangles = triangles;
			mesh.MarkDynamic();
			filter.mesh = mesh;
		}

		public void Add(global::Sekai.Live.INote note)
		{
			if (note.PairNote != null && note.DefaultLeftLane < note.PairNote.DefaultLeftLane && note.Category != global::Sekai.Live.NoteCategory.Hidden && note.PairNote.Category != global::Sekai.Live.NoteCategory.Hidden && note.Category != global::Sekai.Live.NoteCategory.Connection && note.PairNote.Category != global::Sekai.Live.NoteCategory.Connection)
			{
				if (!(note is global::Sekai.Live.NoteBase))
				{
					throw new global::System.InvalidCastException();
				}
				global::Sekai.Live.NoteBase noteBase = note as global::Sekai.Live.NoteBase;
				if (noteBase.speedRatio.Equals(((global::Sekai.Live.NoteBase)((global::Sekai.Live.INote)noteBase).PairNote).speedRatio))
				{
					pairNotes.Add(noteBase);
				}
			}
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.INote> list = pairNotes;
			int count = list.Count;
			list.Clear();
			ClearVertex();
			mesh.vertices = vertices;
			filter.mesh = mesh;
		}

		public void Execute()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.INote> list = pairNotes;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].State > global::Sekai.Live.NoteState.Playing || pairNotes[num].PairNote.State >= global::Sekai.Live.NoteState.InputBegan)
				{
					pairNotes.RemoveAt(num);
					num += -1;
				}
				list = pairNotes;
			}
			long num2 = 0L;
			int num3 = 0;
			while (num2 < PoolCount)
			{
				global::System.Collections.Generic.List<global::Sekai.Live.INote> list2 = pairNotes;
				if (num2 < list2.Count && list2[num3].State == global::Sekai.Live.NoteState.Playing)
				{
					global::Sekai.Live.INote note = pairNotes[num3];
					if (!(note.Progress <= 0f))
					{
						global::UnityEngine.Vector2[] judgmentPositions = global::Sekai.Live.LiveConfig.JudgmentPositions;
						int laneStart = note.LaneStart;
						float x = judgmentPositions[laneStart].x;
						float y = judgmentPositions[laneStart].y;
						global::UnityEngine.Vector2[] judgmentPositions2 = global::Sekai.Live.LiveConfig.JudgmentPositions;
						int laneEnd = note.LaneEnd;
						float x2 = judgmentPositions2[laneEnd].x;
						float y2 = judgmentPositions2[laneEnd].y;
						global::UnityEngine.Vector2[] judgmentPositions3 = global::Sekai.Live.LiveConfig.JudgmentPositions;
						int laneStart2 = note.PairNote.LaneStart;
						float x3 = judgmentPositions3[laneStart2].x;
						float y3 = judgmentPositions3[laneStart2].y;
						global::UnityEngine.Vector2[] judgmentPositions4 = global::Sekai.Live.LiveConfig.JudgmentPositions;
						int laneEnd2 = note.PairNote.LaneEnd;
						float x4 = judgmentPositions4[laneEnd2].x;
						float y4 = judgmentPositions4[laneEnd2].y;
						float num4 = global::Sekai.Live.LiveConfig.GetNoteViewProgress(note.Progress);
						if (note.OffsetJudgeTime >= 0f)
						{
							num4 = ((note as global::Sekai.Live.LongNote != null) ? 1f : num4);
						}
						long num5 = num2 & 0x3FFFFFFFL;
						long num6 = ((long)((ulong)(uint)num5 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL;
						long num7 = (num6 * 4L) & 0x3FFFFFFFFFFFFFFFL;
						num6 = (num6 << 2) | 1L;
						int num8 = (int)num5 << 2;
						global::UnityEngine.Vector3[] array = vertices;
						int num9 = array.Length;
						if ((uint)num8 >= (uint)num9)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num8 |= 1;
						float x5 = global::Sekai.Live.LiveConfig.SpawnPosition.x;
						float y5 = global::Sekai.Live.LiveConfig.SpawnPosition.y;
						array[(nint)num7].x = x5 + num4 * (x + (x2 - x) * 0.5f - x5);
						array[(nint)num7].y = num4 * 0.2f + (y5 + num4 * (y + (y2 - y) * 0.5f - y5));
						if ((uint)num8 >= (uint)num9)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num6].x = x5 + num4 * (x3 + (x4 - x3) * 0.5f - x5);
						array[(nint)num6].y = num4 * 0.2f + (y5 + num4 * (y3 + (y4 - y3) * 0.5f - y5));
						if ((uint)(((int)num5 << 2) | 2) >= (uint)num9)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num10 = ((((long)((ulong)(uint)num5 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL) << 2) | 2L;
						array[(nint)num10].x = x5 + num4 * (x + (x2 - x) * 0.5f - x5);
						array[(nint)num10].y = y5 + num4 * (y + (y2 - y) * 0.5f - y5) - num4 * 0.2f;
						if ((uint)(((int)num5 << 2) | 3) >= (uint)num9)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num11 = ((((long)((ulong)(uint)num5 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL) << 2) | 3L;
						array[(nint)num11].x = x5 + num4 * (x3 + (x4 - x3) * 0.5f - x5);
						array[(nint)num11].y = y5 + num4 * (y3 + (y4 - y3) * 0.5f - y5) - num4 * 0.2f;
					}
				}
				else
				{
					long num12 = num2 & 0x3FFFFFFFL;
					long num13 = ((long)((ulong)(uint)num12 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL;
					long num14 = (num13 * 4L) & 0x3FFFFFFFFFFFFFFFL;
					num13 <<= 2;
					long num15 = 2L | num13;
					long num16 = 1L | num13;
					int num17 = (int)num12 << 2;
					int num18 = 2 | num17;
					int num19 = 1 | num17;
					global::UnityEngine.Vector3[] array2 = vertices;
					int num20 = array2.Length;
					if ((uint)num17 >= (uint)num20)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num14] = default;
					if ((uint)num19 >= (uint)num20)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num16] = default;
					global::UnityEngine.Vector3[] array3 = vertices;
					int num21 = array3.Length;
					if ((uint)num17 >= (uint)num21)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num18 >= (uint)num21)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[(nint)num15] = array3[(nint)num14];
					global::UnityEngine.Vector3[] array4 = vertices;
					int num22 = array4.Length;
					if ((uint)num17 >= (uint)num22)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(3 | num17) >= (uint)num22)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array4[(nint)(num13 | 3L)] = array4[(nint)num14];
				}
				num2++;
				num3++;
			}
			mesh.vertices = vertices;
			filter.mesh = mesh;
		}

		private void ClearVertex()
		{
			global::UnityEngine.Vector3[] array = vertices;
			int num = array.Length;
			if ((long)((ulong)(uint)num << 32) < 1L)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				array[(nint)num2] = default;
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
			}
		}
	}
}
