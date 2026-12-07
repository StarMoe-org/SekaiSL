using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class NoteLineView : global::UnityEngine.MonoBehaviour
	{
		private struct TwoPoint
		{
			public global::UnityEngine.Vector2 Left;

			public global::UnityEngine.Vector2 Right;
		}

		private struct Setting
		{
			public float CurrentViewProgress;

			public TwoPoint LanePosition;

			public float LineProgress { get; set; }
		}

		private struct Trapezoid
		{
			public TwoPoint Top;

			public TwoPoint Bottom;
		}

		private static readonly int TCount = 3;

		private const int DefaultSplitMeshCount = 100;

		private const int DefaultPoolMultiplier = 10;

		private int SplitMeshCount = 100;

		private int PoolCount = 1000;

		private static readonly int TrapezoidVertexCount = 8;

		private static readonly int TrapezoidIndexCount = 18;

		private static readonly int DefaultListCapacity = 64;

		private static readonly global::UnityEngine.Color PressColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private static readonly global::UnityEngine.Color ReleaseColor = new global::UnityEngine.Color
		{
			r = 0.6f,
			g = 0.70664f,
			b = 0.65331995f,
			a = 1f
		};

		private global::UnityEngine.Renderer renderer;

		private global::UnityEngine.MeshFilter filter;

		private global::UnityEngine.Mesh mesh;

		private global::UnityEngine.Vector3[] vertices;

		private global::UnityEngine.Vector2[] uv;

		private int[] triangles;

		private global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> longNotes;

		private global::UnityEngine.Vector2[] leftPoint;

		private global::UnityEngine.Vector2[] rightPoint;

		private global::UnityEngine.Vector2[] uvOffsetLeft;

		private global::UnityEngine.Vector2[] uvOffsetRight;

		private global::UnityEngine.Color[] colors;

		private global::UnityEngine.Vector2 statusValue;

		private Setting[] meshSettingBuffer;

		private int meshCount;

		private static readonly global::UnityEngine.Vector2[] offsetValue;

		private Trapezoid[] trapezoidVertexInfo = new Trapezoid[2];

		private global::Sekai.Live.LiveBundleBuildData bundleBuildData;

		public global::UnityEngine.Material Material { get; private set; }

		private static int GetSplitMeshCount(bool isCustomMusicScore)
		{
			int num = ((!isCustomMusicScore) ? ClientConfig.Live.NoteLineSplitMeshCount : ClientConfig.MusicScoreMaker.NoteLineSplitMeshCount);
			return (num <= 0) ? 100 : num;
		}

		private static int GetPoolMultiplier(bool isCustomMusicScore)
		{
			int num = ((!isCustomMusicScore) ? ClientConfig.Live.NoteLinePoolMultiplier : ClientConfig.MusicScoreMaker.NoteLinePoolMultiplier);
			return (num <= 0) ? 10 : num;
		}

		public void Setup(global::Sekai.Live.LiveBundleBuildData bundleBuildData, string textureName, float alpha, bool isCustomMusicScore = false)
		{
			int noteLinePoolMultiplier;
			int num;
			if (isCustomMusicScore)
			{
				int noteLineSplitMeshCount = ClientConfig.MusicScoreMaker.NoteLineSplitMeshCount;
				SplitMeshCount = ((noteLineSplitMeshCount <= 0) ? 100 : noteLineSplitMeshCount);
				noteLinePoolMultiplier = ClientConfig.MusicScoreMaker.NoteLinePoolMultiplier;
				num = ((noteLineSplitMeshCount <= 0) ? 100 : noteLineSplitMeshCount);
			}
			else
			{
				int noteLineSplitMeshCount2 = ClientConfig.Live.NoteLineSplitMeshCount;
				SplitMeshCount = ((noteLineSplitMeshCount2 <= 0) ? 100 : noteLineSplitMeshCount2);
				noteLinePoolMultiplier = ClientConfig.Live.NoteLinePoolMultiplier;
				num = ((noteLineSplitMeshCount2 <= 0) ? 100 : noteLineSplitMeshCount2);
			}
			PoolCount = ((noteLinePoolMultiplier <= 0) ? 10 : noteLinePoolMultiplier) * num;
			this.bundleBuildData = bundleBuildData;
			filter = gameObject.AddComponent<global::UnityEngine.MeshFilter>();
			renderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
			renderer.material = new global::UnityEngine.Material(global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Materials/Ingame/LongNoteLine"));
			Material = renderer.material;
			global::UnityEngine.Texture mainTexture = AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>(global::Sekai.Live.LiveConfig.NoteBundleName, textureName);
			Material.mainTexture = mainTexture;
			Material.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = alpha
			};
			longNotes = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(DefaultListCapacity);
			SetupVertexArray();
			mesh = new global::UnityEngine.Mesh();
			mesh.vertices = vertices;
			mesh.colors = colors;
			mesh.uv = uv;
			mesh.triangles = triangles;
			mesh.MarkDynamic();
			filter.mesh = mesh;
			meshSettingBuffer = new Setting[SplitMeshCount + 10];
			meshCount = 0;
		}

		private void SetupVertexArray()
		{
			int poolCount = PoolCount;
			int trapezoidVertexCount = TrapezoidVertexCount;
			vertices = new global::UnityEngine.Vector3[poolCount * trapezoidVertexCount];
			ClearVertex(0, PoolCount);
			leftPoint = new global::UnityEngine.Vector2[poolCount * trapezoidVertexCount];
			rightPoint = new global::UnityEngine.Vector2[poolCount * trapezoidVertexCount];
			uvOffsetLeft = new global::UnityEngine.Vector2[poolCount * trapezoidVertexCount];
			uvOffsetRight = new global::UnityEngine.Vector2[poolCount * trapezoidVertexCount];
			uv = new global::UnityEngine.Vector2[poolCount * trapezoidVertexCount];
			colors = new global::UnityEngine.Color[poolCount * trapezoidVertexCount];
			triangles = new int[PoolCount * TrapezoidIndexCount];
			if (PoolCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int trapezoidVertexCount2 = TrapezoidVertexCount;
				int trapezoidIndexCount = TrapezoidIndexCount;
				long num2 = 0L;
				int num3 = trapezoidVertexCount2 * num;
				bool flag = false;
				while (num2 < TrapezoidVertexCount)
				{
					global::UnityEngine.Vector2[] array = uv;
					if ((uint)((uint)(trapezoidVertexCount2 * num) + num2) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[num3] = new global::UnityEngine.Vector2
					{
						y = (flag ? 1 : 0)
					};
					global::UnityEngine.Color[] array2 = colors;
					if ((uint)((uint)(trapezoidVertexCount2 * num) + num2) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[num3] = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
					long num4 = num2 + 1L;
					int num5 = num3 + 1;
					flag = !flag;
					num3 = num5;
					num2 = num4;
				}
				long num6 = 0L;
				long num7 = (uint)(trapezoidIndexCount * num);
				int num8 = trapezoidVertexCount2 * num;
				int num9 = trapezoidIndexCount * num;
				while (num6 < TCount)
				{
					int[] array3 = triangles;
					array3[(nint)num7] = num8;
					array3[num9 + 1] = num8 + 1;
					array3[num9 + 2] = num8 + 2;
					array3[num9 + 3] = num8 + 1;
					array3[num9 + 4] = num8 + 3;
					array3[num9 + 5] = num8 + 2;
					num6++;
					num7 = (uint)(num9 + 6);
					num8 += 2;
					num9 += 6;
				}
				if (num + 1 >= PoolCount)
				{
					break;
				}
				num++;
			}
		}

		public void Add(global::Sekai.Live.LongNote note)
		{
			longNotes.Add(note);
		}

		public void Remove(global::Sekai.Live.LongNote note)
		{
			longNotes.Remove(note);
		}

		public void Add(global::Sekai.Live.GuideNote note)
		{
			longNotes.Add(note);
		}

		public void Remove(global::Sekai.Live.GuideNote note)
		{
			longNotes.Remove(note);
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = longNotes;
			int count = list.Count;
			list.Clear();
			ClearVertex(0, PoolCount);
			mesh.vertices = vertices;
			mesh.colors = colors;
			mesh.uv = uv;
			mesh.uv2 = leftPoint;
			mesh.uv3 = rightPoint;
			mesh.uv4 = uvOffsetLeft;
			mesh.uv5 = uvOffsetRight;
			filter.mesh = mesh;
		}

		public void Excute(float time)
		{
			int num = meshCount;
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = longNotes;
			meshCount = 0;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				NextExecute(list[num2], time, ref meshCount);
				list = longNotes;
			}
			int num3 = meshCount;
			if (num > num3)
			{
				ClearVertex(num3, num - num3);
			}
			mesh.vertices = vertices;
			mesh.colors = colors;
			mesh.uv = uv;
			mesh.uv2 = leftPoint;
			mesh.uv3 = rightPoint;
			mesh.uv4 = uvOffsetLeft;
			mesh.uv5 = uvOffsetRight;
			filter.mesh = mesh;
		}

		private void NextExecute(global::Sekai.Live.INote baseNote, float time, ref int meshCount)
		{
			if (baseNote.ViewNoteList.Count < 2)
			{
				return;
			}
			global::Sekai.Live.INote startNote = baseNote.ViewNoteList[0];
			int num = 1;
			int centerPosition;
			int num2;
			while (true)
			{
				if (num >= baseNote.ViewNoteList.Count)
				{
					return;
				}
				global::Sekai.Live.INote note = baseNote.ViewNoteList[num];
				if (!note.IsSkip)
				{
					centerPosition = GetCenterPosition(time, startNote, note);
					num2 = meshCount;
					if (PoolCount < num2 + centerPosition)
					{
						break;
					}
					if (centerPosition < 2)
					{
						startNote = note;
					}
					else
					{
						MeshCreate(ref meshCount, time, baseNote, centerPosition);
						startNote = note;
					}
				}
				num++;
			}
			meshCount = num2 + centerPosition;
		}

		private void MeshCreate(ref int meshCount, float time, global::Sekai.Live.INote baseNote, int meshDataCount)
		{
			SetStatusValue(time, baseNote);
			global::Sekai.Live.NoteState state = baseNote.State;
			global::UnityEngine.Color releaseColor = ReleaseColor;
			global::UnityEngine.Color pressColor = PressColor;
			int num = meshCount;
			if (meshDataCount + -1 < 1)
			{
				return;
			}
			int trapezoidVertexCount = TrapezoidVertexCount;
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				Setting[] array = meshSettingBuffer;
				int num4 = array.Length;
				if ((uint)num2 >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				Setting startSetting = array[(nint)num2];
				int trapezoidVertexCount2 = TrapezoidVertexCount;
				if ((uint)(num2 + 1L) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CalculateTrapezoidVertex(startSetting, array[(nint)(num2 + 1L)]);
				UpdateVertex(trapezoidVertexCount * num + trapezoidVertexCount2 * num3, (state != global::Sekai.Live.NoteState.Release) ? pressColor : releaseColor);
				UpdateUV(trapezoidVertexCount * num + trapezoidVertexCount2 * num3, num3);
				meshCount++;
				if (num2 + 1L == (uint)(meshDataCount + -1))
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private void UpdateUV(int vertexIndex, int meshDataIndex)
		{
			Setting[] array = meshSettingBuffer;
			int num = array.Length;
			if ((uint)meshDataIndex >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(meshDataIndex + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector2[] array2 = uv;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float lineProgress = ((Setting)array[meshDataIndex]).LineProgress;
			float lineProgress2 = ((Setting)array[meshDataIndex + 1]).LineProgress;
			int num2 = 0;
			bool flag = true;
			while (true)
			{
				array2[num2 + vertexIndex + 3].y = lineProgress2;
				array2[num2 + vertexIndex + 1].y = lineProgress2;
				array2[num2 + vertexIndex + 2].y = lineProgress;
				array2[num2 + vertexIndex].y = lineProgress;
				if (!flag)
				{
					break;
				}
				num2 = 4;
				flag = false;
			}
		}

		private void ClearVertex(int startIndex, int length)
		{
			int trapezoidVertexCount = TrapezoidVertexCount;
			if (trapezoidVertexCount * length < 1)
			{
				return;
			}
			global::UnityEngine.Vector3[] array = vertices;
			int num = array.Length;
			long num2 = (uint)(trapezoidVertexCount * startIndex);
			int num3 = trapezoidVertexCount * startIndex;
			long num4 = (uint)(trapezoidVertexCount * length);
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[num3] = default;
				if (num4 == 1L)
				{
					break;
				}
				num2++;
				num3++;
				num4 += -1L;
			}
		}

		private void SetStatusValue(float time, global::Sekai.Live.INote baseNote)
		{
			if (baseNote.State >= global::Sekai.Live.NoteState.Input)
			{
				global::Sekai.Live.MusicScoreInfo musicScoreInfo = baseNote.MusicScoreInfo;
				float num = global::ReSekai.Decompiler.NativeImports.cosf((time - musicScoreInfo.time) * (float)3.141592653589793 + (time - musicScoreInfo.time) * (float)3.141592653589793 + ((time - musicScoreInfo.time) * (float)3.141592653589793 + (time - musicScoreInfo.time) * (float)3.141592653589793));
				statusValue.x = 0.5f - num * 0.5f;
			}
			else
			{
				statusValue.x = 0f;
			}
			global::Sekai.Live.NoteType type = baseNote.Type;
			statusValue.y = ((type == global::Sekai.Live.NoteType.Critical) ? 0.025f : 0.525f);
		}

		private void CalculateTrapezoidVertex(Setting startSetting, Setting endSetting)
		{
			trapezoidVertexInfo[0].Top.Right = endSetting.LanePosition.Left;
			trapezoidVertexInfo[0].Top.Left = endSetting.LanePosition.Left;
			trapezoidVertexInfo[0].Bottom.Right = startSetting.LanePosition.Left;
			trapezoidVertexInfo[0].Bottom.Left = startSetting.LanePosition.Left;
			Trapezoid[] array = trapezoidVertexInfo;
			int num = array.Length;
			float x = array[0].Top.Left.x;
			float x2 = array[0].Bottom.Left.x;
			array[0].Top.Left.x = x - endSetting.CurrentViewProgress * 0.4f;
			array[0].Bottom.Left.x = x2 - startSetting.CurrentViewProgress * 0.4f;
			array[1].Top.Right = endSetting.LanePosition.Right;
			trapezoidVertexInfo[1].Top.Left = endSetting.LanePosition.Right;
			trapezoidVertexInfo[1].Bottom.Right = startSetting.LanePosition.Right;
			trapezoidVertexInfo[1].Bottom.Left = startSetting.LanePosition.Right;
			Trapezoid[] array2 = trapezoidVertexInfo;
			float x3 = array2[1].Top.Right.x;
			float x4 = array2[1].Bottom.Right.x;
			array2[1].Top.Right.x = endSetting.CurrentViewProgress * 0.4f + x3;
			array2[1].Bottom.Right.x = startSetting.CurrentViewProgress * 0.4f + x4;
		}

		private void UpdateVertex(int vertexIndex, global::UnityEngine.Color color)
		{
			long num = 0L;
			int num2 = vertexIndex;
			long num3 = (uint)vertexIndex;
			while (true)
			{
				global::UnityEngine.Vector3[] array = vertices;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				Trapezoid[] array2 = trapezoidVertexInfo;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num4 = array.Length;
				if ((uint)(num2 + 3) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = array2[(nint)num].Top.Right.x;
				array[num2 + 3].x = x;
				float y = array2[(nint)num].Top.Right.y;
				array[num2 + 3].y = y;
				if ((uint)(num2 + 1) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x2 = array2[(nint)num].Top.Left.x;
				array[num2 + 1].x = x2;
				float y2 = array2[(nint)num].Top.Left.y;
				array[num2 + 1].y = y2;
				if ((uint)(num2 + 2) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x3 = array2[(nint)num].Bottom.Right.x;
				array[num2 + 2].x = x3;
				float y3 = array2[(nint)num].Bottom.Right.y;
				array[num2 + 2].y = y3;
				if ((uint)num2 >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x4 = array2[(nint)num].Bottom.Left.x;
				array[(nint)num3].x = x4;
				float y4 = array2[(nint)num].Bottom.Left.y;
				array[(nint)num3].y = y4;
				global::UnityEngine.Vector2[] array3 = leftPoint;
				array3[num2 + 3].y = x2;
				array3[num2 + 1].y = x2;
				array3[num2 + 2].y = x4;
				array3[(nint)num3].y = x4;
				global::UnityEngine.Vector2[] array4 = rightPoint;
				array4[num2 + 3].y = x;
				array4[num2 + 1].y = x;
				array4[num2 + 2].y = x3;
				array4[(nint)num3].y = x3;
				global::UnityEngine.Vector2[] array5 = uvOffsetLeft;
				if (array5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2[] array6 = offsetValue;
				if ((uint)num >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 3) >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x5 = array6[(nint)num].x;
				array5[num2 + 3].y = x5;
				global::UnityEngine.Vector2[] array7 = uvOffsetLeft;
				array7[num2 + 1].y = x5;
				array7[num2 + 2].y = x5;
				array7[(nint)num3].y = x5;
				global::UnityEngine.Vector2[] array8 = uvOffsetRight;
				int num5 = array8.Length;
				if ((uint)(num2 + 3) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y5 = array6[(nint)num].y;
				array8[num2 + 3].y = y5;
				if ((uint)(num2 + 1) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y6 = array6[(nint)num].y;
				array8[num2 + 1].y = y6;
				if ((uint)(num2 + 2) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y7 = array6[(nint)num].y;
				array8[num2 + 2].y = y7;
				if ((uint)num2 >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y8 = array6[(nint)num].y;
				array8[(nint)num3].y = y8;
				float x6 = statusValue.x;
				array7[num2 + 3].x = x6;
				float x7 = statusValue.x;
				array7[num2 + 1].x = x7;
				float x8 = statusValue.x;
				array7[num2 + 2].x = x8;
				float x9 = statusValue.x;
				array7[(nint)num3].x = x9;
				float y9 = statusValue.y;
				array8[num2 + 3].x = y9;
				array8[num2 + 1].x = y9;
				array8[num2 + 2].x = y9;
				array8[(nint)num3].x = y9;
				colors[num2 + 3] = color;
				colors[num2 + 1] = color;
				colors[num2 + 2] = color;
				colors[(nint)num3] = color;
				if (num * 8L + 8L == 16L)
				{
					break;
				}
				num++;
				num3 = (uint)(num2 + 4);
				num2 += 4;
			}
		}

		private int GetCenterPosition(float time, global::Sekai.Live.INote startNote, global::Sekai.Live.INote endNote)
		{
			global::Sekai.Live.NoteBase noteBase = startNote as global::Sekai.Live.NoteBase;
			float num = noteBase.CalcTimeOffset(noteBase);
			global::Sekai.Live.NoteState state = endNote.State;
			if (!(endNote is global::Sekai.Live.NoteBase))
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.Live.NoteBase noteBase2 = endNote as global::Sekai.Live.NoteBase;
			global::Sekai.Live.NoteBase noteBase3 = noteBase2;
			float num2 = ((state == global::Sekai.Live.NoteState.Wait) ? noteBase3.CalcTimeOffset(noteBase2) : noteBase3.offsetTime);
			global::Sekai.Live.MusicScoreInfo musicScoreInfo = ((global::Sekai.Live.INote)noteBase).MusicScoreInfo;
			global::Sekai.Live.MusicScoreInfo musicScoreInfo2 = ((global::Sekai.Live.INote)noteBase2).MusicScoreInfo;
			int defaultLeftLane = ((global::Sekai.Live.INote)noteBase).DefaultLeftLane;
			int defaultRightLane = ((global::Sekai.Live.INote)noteBase).DefaultRightLane;
			int defaultLeftLane2 = ((global::Sekai.Live.INote)noteBase2).DefaultLeftLane;
			int defaultRightLane2 = ((global::Sekai.Live.INote)noteBase2).DefaultRightLane;
			int defaultRightLane3 = ((global::Sekai.Live.INote)noteBase).DefaultRightLane;
			int defaultLeftLane3 = ((global::Sekai.Live.INote)noteBase).DefaultLeftLane;
			int defaultRightLane4 = ((global::Sekai.Live.INote)noteBase2).DefaultRightLane;
			int defaultLeftLane4 = ((global::Sekai.Live.INote)noteBase2).DefaultLeftLane;
			int splitMeshCount = SplitMeshCount;
			float num8;
			if (!((num + (time - musicScoreInfo.time)) / num < 0f))
			{
				float num3 = (num + (time - musicScoreInfo.time)) / num;
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0f;
			}
			float num14;
			if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
			{
				float num9 = (num2 + (time - musicScoreInfo2.time)) / num2;
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				num14 = 0f;
			}
			int num15;
			if ((float)global::System.Math.Ceiling((num8 - num14) * (float)splitMeshCount) == float.PositiveInfinity)
			{
				num15 = 1;
			}
			else
			{
				float num21;
				if (!((num + (time - musicScoreInfo.time)) / num < 0f))
				{
					float num16 = (num + (time - musicScoreInfo.time)) / num;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				float num27;
				if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
				{
					float num22 = (num2 + (time - musicScoreInfo2.time)) / num2;
					float num23 = 1f;
					float num24 = num22;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
				}
				else
				{
					num27 = 0f;
				}
				float num28 = (float)global::System.Math.Ceiling((num21 - num27) * (float)splitMeshCount);
				num15 = (int)((uint)((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0) >> 31);
			}
			if (num15 << 31 == 0)
			{
				float num34;
				if (!((musicScoreInfo2.time - time) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
				{
					float num29 = (musicScoreInfo2.time - time) / (musicScoreInfo2.time - musicScoreInfo.time);
					float num30 = 1f;
					float num31 = num29;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = 1f - ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
				}
				else
				{
					num34 = 1f;
				}
				long num35 = 0L;
				int num36 = 0;
				float num37 = num34;
				while (true)
				{
					float noteLineCenterProgress = global::Sekai.Live.LiveConfig.GetNoteLineCenterProgress(num37, noteBase);
					float num43;
					if (!((num + (time - musicScoreInfo.time)) / num < 0f))
					{
						float num38 = (num + (time - musicScoreInfo.time)) / num;
						float num39 = 1f;
						float num40 = num38;
						uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
						uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
						num43 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
					}
					else
					{
						num43 = 0f;
					}
					float num49;
					if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
					{
						float num44 = (num2 + (time - musicScoreInfo2.time)) / num2;
						float num45 = 1f;
						float num46 = num44;
						uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
						uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
						num49 = ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 < num45)) ? num45 : num46))))));
					}
					else
					{
						num49 = 0f;
					}
					float num55;
					if (!((num + (time - musicScoreInfo.time)) / num < 0f))
					{
						float num50 = (num + (time - musicScoreInfo.time)) / num;
						float num51 = 1f;
						float num52 = num50;
						uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
						uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
						num55 = ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 < num51)) ? num51 : num52))))));
					}
					else
					{
						num55 = 0f;
					}
					float num56 = num49 - num55;
					float num57 = num36;
					float num63;
					if (!((num + (time - musicScoreInfo.time)) / num < 0f))
					{
						float num58 = (num + (time - musicScoreInfo.time)) / num;
						float num59 = 1f;
						float num60 = num58;
						uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
						uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
						num63 = ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(num60 < num59)) ? num59 : num60))))));
					}
					else
					{
						num63 = 0f;
					}
					float num69;
					if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
					{
						float num64 = (num2 + (time - musicScoreInfo2.time)) / num2;
						float num65 = 1f;
						float num66 = num64;
						uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
						uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
						num69 = ((num66 == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : ((!(num66 < num65)) ? num65 : num66))))));
					}
					else
					{
						num69 = 0f;
					}
					int num70;
					if ((float)global::System.Math.Ceiling((num63 - num69) * (float)splitMeshCount) == float.PositiveInfinity)
					{
						num70 = int.MinValue;
					}
					else
					{
						float num76;
						if (!((num + (time - musicScoreInfo.time)) / num < 0f))
						{
							float num71 = (num + (time - musicScoreInfo.time)) / num;
							float num72 = 1f;
							float num73 = num71;
							uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
							uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
							num76 = ((num73 == num72) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | num75)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : ((!(num73 < num72)) ? num72 : num73))))));
						}
						else
						{
							num76 = 0f;
						}
						float num82;
						if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
						{
							float num77 = (num2 + (time - musicScoreInfo2.time)) / num2;
							float num78 = 1f;
							float num79 = num77;
							uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
							uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num78);
							num82 = ((num79 == num78) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | num81)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : ((!(num79 < num78)) ? num78 : num79))))));
						}
						else
						{
							num82 = 0f;
						}
						float num83 = (float)global::System.Math.Ceiling((num76 - num82) * (float)splitMeshCount);
						num70 = ((num83 == num83) ? ((!(num83 < 2.1474836E+09f)) ? int.MaxValue : ((num83 > -2.1474836E+09f) ? ((int)num83) : int.MinValue)) : 0);
					}
					float noteViewProgress = global::Sekai.Live.LiveConfig.GetNoteViewProgress(num43 + num56 * (num57 / (float)num70));
					global::UnityEngine.Vector2[] judgmentPositions = global::Sekai.Live.LiveConfig.JudgmentPositions;
					int num84 = judgmentPositions.Length;
					int num85;
					if ((float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress) == float.PositiveInfinity)
					{
						num85 = int.MinValue;
					}
					else
					{
						float num86 = (float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress);
						num85 = ((num86 == num86) ? ((!(num86 < 2.1474836E+09f)) ? int.MaxValue : ((num86 > -2.1474836E+09f) ? ((int)num86) : int.MinValue)) : 0);
					}
					if ((uint)num85 >= (uint)num84)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num87;
					if ((float)global::System.Math.Ceiling((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress) == float.PositiveInfinity)
					{
						num87 = int.MinValue;
					}
					else
					{
						float num88 = (float)global::System.Math.Ceiling((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress);
						num87 = ((num88 == num88) ? ((!(num88 < 2.1474836E+09f)) ? int.MaxValue : ((num88 > -2.1474836E+09f) ? ((int)num88) : int.MinValue)) : 0);
					}
					if ((uint)num87 >= (uint)num84)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num89;
					if ((float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress) == float.PositiveInfinity)
					{
						num89 = int.MinValue;
					}
					else
					{
						float num90 = (float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress);
						num89 = ((num90 == num90) ? ((!(num90 < 2.1474836E+09f)) ? int.MaxValue : ((num90 > -2.1474836E+09f) ? ((int)num90) : int.MinValue)) : 0);
					}
					global::UnityEngine.Vector2 a = judgmentPositions[num89];
					int num91;
					if ((float)global::System.Math.Ceiling((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress) == float.PositiveInfinity)
					{
						num91 = int.MinValue;
					}
					else
					{
						float num92 = (float)global::System.Math.Ceiling((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress);
						num91 = ((num92 == num92) ? ((!(num92 < 2.1474836E+09f)) ? int.MaxValue : ((num92 > -2.1474836E+09f) ? ((int)num92) : int.MinValue)) : 0);
					}
					global::UnityEngine.Vector2 b = judgmentPositions[num91];
					float num93 = (float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress;
					int num94;
					if ((float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress) == float.PositiveInfinity)
					{
						num94 = int.MinValue;
					}
					else
					{
						float num95 = (float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress);
						num94 = ((num95 == num95) ? ((!(num95 < 2.1474836E+09f)) ? int.MaxValue : ((num95 > -2.1474836E+09f) ? ((int)num95) : int.MinValue)) : 0);
					}
					float t;
					if (num93 - (float)num94 > 1f && musicScoreInfo.time - time <= 0f)
					{
						t = 1f;
					}
					else
					{
						float num96 = (float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress;
						int num97;
						if ((float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress) == float.PositiveInfinity)
						{
							num97 = int.MinValue;
						}
						else
						{
							float num98 = (float)global::System.Math.Floor((float)(defaultRightLane + defaultLeftLane) * 0.5f + ((float)(defaultRightLane2 + defaultLeftLane2) * 0.5f - (float)(defaultRightLane + defaultLeftLane) * 0.5f) * noteLineCenterProgress);
							num97 = ((num98 == num98) ? ((!(num98 < 2.1474836E+09f)) ? int.MaxValue : ((num98 > -2.1474836E+09f) ? ((int)num98) : int.MinValue)) : 0);
						}
						t = num96 - (float)num97;
					}
					global::UnityEngine.Vector2 vector = LiveUtility.EarlyVec2Lerp(b: LiveUtility.EarlyVec2Lerp(a, b, t), a: global::Sekai.Live.LiveConfig.SpawnPosition, t: (!(noteViewProgress > 1f) || !(musicScoreInfo.time - time <= 0f)) ? noteViewProgress : 1f);
					float widthX = global::Sekai.Live.LiveConfig.widthX;
					int num99;
					Setting[] array;
					int num100;
					int num101;
					if (((global::Sekai.Live.INote)noteBase).ParentNote != null)
					{
						global::System.Collections.Generic.List<global::Sekai.Live.INote> viewNoteList = ((global::Sekai.Live.INote)noteBase).ParentNote.ViewNoteList;
						num99 = viewNoteList.IndexOf(noteBase);
						array = meshSettingBuffer;
						num100 = array.Length;
						int count = viewNoteList.Count;
						if (num36 < num100)
						{
							num101 = count + -1;
							goto IL_1ea2;
						}
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.Live.INote> viewNoteList2 = ((global::Sekai.Live.INote)noteBase).ViewNoteList;
						num99 = viewNoteList2.IndexOf(noteBase);
						array = meshSettingBuffer;
						num100 = array.Length;
						int count2 = viewNoteList2.Count;
						if (num36 < num100)
						{
							num101 = count2 + -1;
							goto IL_1ea2;
						}
					}
					goto IL_20ee;
					IL_1ea2:
					int num102 = defaultRightLane4 - (defaultRightLane3 - defaultLeftLane3) - defaultLeftLane4;
					if ((uint)num36 >= (uint)num100)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num35].CurrentViewProgress = ((!(noteViewProgress > 1f) || !(musicScoreInfo.time - time <= 0f)) ? noteViewProgress : 1f);
					array[(nint)num35].LanePosition = new TwoPoint
					{
						Left = 
						{
							x = vector.x - ((!(noteViewProgress > 1f) || !(musicScoreInfo.time - time <= 0f)) ? noteViewProgress : 1f) * ((noteLineCenterProgress * (float)num102 + (float)(defaultRightLane3 - defaultLeftLane3) + 1f) * widthX + -0.1f) * 0.5f,
							y = vector.y
						},
						Right = 
						{
							x = vector.x + ((!(noteViewProgress > 1f) || !(musicScoreInfo.time - time <= 0f)) ? noteViewProgress : 1f) * ((noteLineCenterProgress * (float)num102 + (float)(defaultRightLane3 - defaultLeftLane3) + 1f) * widthX + -0.1f) * 0.5f,
							y = vector.y
						}
					};
					array[(nint)num35].LineProgress = (num37 + (float)num99) / (float)num101;
					IL_20ee:
					int num103 = num36 + 1;
					float num109;
					if (!((num + (time - musicScoreInfo.time)) / num < 0f))
					{
						float num104 = (num + (time - musicScoreInfo.time)) / num;
						float num105 = 1f;
						float num106 = num104;
						uint num107 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
						uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num105);
						num109 = ((num106 == num105) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | num108)) : (((num107 & 0x7FFFFFFF) > 2139095040 && (num107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : ((!(num106 < num105)) ? num105 : num106))))));
					}
					else
					{
						num109 = 0f;
					}
					float num115;
					if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
					{
						float num110 = (num2 + (time - musicScoreInfo2.time)) / num2;
						float num111 = 1f;
						float num112 = num110;
						uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
						uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
						num115 = ((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : ((!(num112 < num111)) ? num111 : num112))))));
					}
					else
					{
						num115 = 0f;
					}
					int num116;
					if ((float)global::System.Math.Ceiling((num109 - num115) * (float)splitMeshCount) == float.PositiveInfinity)
					{
						num116 = int.MinValue;
					}
					else
					{
						float num122;
						if (!((num + (time - musicScoreInfo.time)) / num < 0f))
						{
							float num117 = (num + (time - musicScoreInfo.time)) / num;
							float num118 = 1f;
							float num119 = num117;
							uint num120 = (uint)global::System.BitConverter.SingleToInt32Bits(num119);
							uint num121 = (uint)global::System.BitConverter.SingleToInt32Bits(num118);
							num122 = ((num119 == num118) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | num121)) : (((num120 & 0x7FFFFFFF) > 2139095040 && (num120 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040 && (num121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num120 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : ((!(num119 < num118)) ? num118 : num119))))));
						}
						else
						{
							num122 = 0f;
						}
						float num128;
						if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
						{
							float num123 = (num2 + (time - musicScoreInfo2.time)) / num2;
							float num124 = 1f;
							float num125 = num123;
							uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
							uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
							num128 = ((num125 == num124) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | num127)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : ((!(num125 < num124)) ? num124 : num125))))));
						}
						else
						{
							num128 = 0f;
						}
						float num129 = (float)global::System.Math.Ceiling((num122 - num128) * (float)splitMeshCount);
						num116 = ((num129 == num129) ? ((!(num129 < 2.1474836E+09f)) ? int.MaxValue : ((num129 > -2.1474836E+09f) ? ((int)num129) : int.MinValue)) : 0);
					}
					if (num103 > num116)
					{
						break;
					}
					float num135;
					if (!((musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
					{
						float num130 = (musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time);
						float num131 = 1f;
						float num132 = num130;
						uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num132);
						uint num134 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
						num135 = 1f - ((num132 == num131) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | num134)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num134 & 0x7FFFFFFF) > 2139095040 && (num134 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num134 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 | 0x400000)) : ((!(num132 < num131)) ? num131 : num132))))));
					}
					else
					{
						num135 = 1f;
					}
					float num141;
					if (!((musicScoreInfo2.time - time) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
					{
						float num136 = (musicScoreInfo2.time - time) / (musicScoreInfo2.time - musicScoreInfo.time);
						float num137 = 1f;
						float num138 = num136;
						uint num139 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
						uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num137);
						num141 = 1f - ((num138 == num137) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | num140)) : (((num139 & 0x7FFFFFFF) > 2139095040 && (num139 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num139 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : ((!(num138 < num137)) ? num137 : num138))))));
					}
					else
					{
						num141 = 1f;
					}
					float num142 = num135 - num141;
					float num148;
					if (!((num + (time - musicScoreInfo.time)) / num < 0f))
					{
						float num143 = (num + (time - musicScoreInfo.time)) / num;
						float num144 = 1f;
						float num145 = num143;
						uint num146 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
						uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num144);
						num148 = ((num145 == num144) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | num147)) : (((num146 & 0x7FFFFFFF) > 2139095040 && (num146 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : ((!(num145 < num144)) ? num144 : num145))))));
					}
					else
					{
						num148 = 0f;
					}
					float num154;
					if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
					{
						float num149 = (num2 + (time - musicScoreInfo2.time)) / num2;
						float num150 = 1f;
						float num151 = num149;
						uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num151);
						uint num153 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
						num154 = ((num151 == num150) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | num153)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num153 & 0x7FFFFFFF) > 2139095040 && (num153 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num153 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : ((!(num151 < num150)) ? num150 : num151))))));
					}
					else
					{
						num154 = 0f;
					}
					int num155;
					if ((float)global::System.Math.Ceiling((num148 - num154) * (float)splitMeshCount) == float.PositiveInfinity)
					{
						num155 = int.MinValue;
					}
					else
					{
						float num161;
						if (!((num + (time - musicScoreInfo.time)) / num < 0f))
						{
							float num156 = (num + (time - musicScoreInfo.time)) / num;
							float num157 = 1f;
							float num158 = num156;
							uint num159 = (uint)global::System.BitConverter.SingleToInt32Bits(num158);
							uint num160 = (uint)global::System.BitConverter.SingleToInt32Bits(num157);
							num161 = ((num158 == num157) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | num160)) : (((num159 & 0x7FFFFFFF) > 2139095040 && (num159 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : (((num160 & 0x7FFFFFFF) > 2139095040 && (num160 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : (((num159 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : (((num160 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : ((!(num158 < num157)) ? num157 : num158))))));
						}
						else
						{
							num161 = 0f;
						}
						float num167;
						if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
						{
							float num162 = (num2 + (time - musicScoreInfo2.time)) / num2;
							float num163 = 1f;
							float num164 = num162;
							uint num165 = (uint)global::System.BitConverter.SingleToInt32Bits(num164);
							uint num166 = (uint)global::System.BitConverter.SingleToInt32Bits(num163);
							num167 = ((num164 == num163) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | num166)) : (((num165 & 0x7FFFFFFF) > 2139095040 && (num165 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num166 & 0x7FFFFFFF) > 2139095040 && (num166 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num166 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : ((!(num164 < num163)) ? num163 : num164))))));
						}
						else
						{
							num167 = 0f;
						}
						float num168 = (float)global::System.Math.Ceiling((num161 - num167) * (float)splitMeshCount);
						num155 = ((num168 == num168) ? ((!(num168 < 2.1474836E+09f)) ? int.MaxValue : ((num168 > -2.1474836E+09f) ? ((int)num168) : int.MinValue)) : 0);
					}
					float num169 = num142 / (float)num155 + num37;
					float num175;
					if (!((musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
					{
						float num170 = (musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time);
						float num171 = 1f;
						float num172 = num170;
						uint num173 = (uint)global::System.BitConverter.SingleToInt32Bits(num172);
						uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(num171);
						num175 = 1f - ((num172 == num171) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | num174)) : (((num173 & 0x7FFFFFFF) > 2139095040 && (num173 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num173 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : ((!(num172 < num171)) ? num171 : num172))))));
					}
					else
					{
						num175 = 1f;
					}
					float num181;
					if (num169 > num175)
					{
						if (!((musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
						{
							float num176 = (musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time);
							float num177 = 1f;
							float num178 = num176;
							uint num179 = (uint)global::System.BitConverter.SingleToInt32Bits(num178);
							uint num180 = (uint)global::System.BitConverter.SingleToInt32Bits(num177);
							num181 = 1f - ((num178 == num177) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | num180)) : (((num179 & 0x7FFFFFFF) > 2139095040 && (num179 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num179 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : ((!(num178 < num177)) ? num177 : num178))))));
						}
						else
						{
							num181 = 1f;
						}
					}
					else
					{
						float num187;
						if (!((musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
						{
							float num182 = (musicScoreInfo2.time - time - num2) / (musicScoreInfo2.time - musicScoreInfo.time);
							float num183 = 1f;
							float num184 = num182;
							uint num185 = (uint)global::System.BitConverter.SingleToInt32Bits(num184);
							uint num186 = (uint)global::System.BitConverter.SingleToInt32Bits(num183);
							num187 = 1f - ((num184 == num183) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | num186)) : (((num185 & 0x7FFFFFFF) > 2139095040 && (num185 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040 && (num186 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : ((!(num184 < num183)) ? num183 : num184))))));
						}
						else
						{
							num187 = 1f;
						}
						float num193;
						if (!((musicScoreInfo2.time - time) / (musicScoreInfo2.time - musicScoreInfo.time) < 0f))
						{
							float num188 = (musicScoreInfo2.time - time) / (musicScoreInfo2.time - musicScoreInfo.time);
							float num189 = 1f;
							float num190 = num188;
							uint num191 = (uint)global::System.BitConverter.SingleToInt32Bits(num190);
							uint num192 = (uint)global::System.BitConverter.SingleToInt32Bits(num189);
							num193 = 1f - ((num190 == num189) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | num192)) : (((num191 & 0x7FFFFFFF) > 2139095040 && (num191 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040 && (num192 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : (((num191 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : ((!(num190 < num189)) ? num189 : num190))))));
						}
						else
						{
							num193 = 1f;
						}
						float num194 = num187 - num193;
						float num200;
						if (!((num + (time - musicScoreInfo.time)) / num < 0f))
						{
							float num195 = (num + (time - musicScoreInfo.time)) / num;
							float num196 = 1f;
							float num197 = num195;
							uint num198 = (uint)global::System.BitConverter.SingleToInt32Bits(num197);
							uint num199 = (uint)global::System.BitConverter.SingleToInt32Bits(num196);
							num200 = ((num197 == num196) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | num199)) : (((num198 & 0x7FFFFFFF) > 2139095040 && (num198 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | 0x400000)) : (((num199 & 0x7FFFFFFF) > 2139095040 && (num199 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : (((num198 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | 0x400000)) : (((num199 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : ((!(num197 < num196)) ? num196 : num197))))));
						}
						else
						{
							num200 = 0f;
						}
						float num206;
						if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
						{
							float num201 = (num2 + (time - musicScoreInfo2.time)) / num2;
							float num202 = 1f;
							float num203 = num201;
							uint num204 = (uint)global::System.BitConverter.SingleToInt32Bits(num203);
							uint num205 = (uint)global::System.BitConverter.SingleToInt32Bits(num202);
							num206 = ((num203 == num202) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | num205)) : (((num204 & 0x7FFFFFFF) > 2139095040 && (num204 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040 && (num205 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : (((num204 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : ((!(num203 < num202)) ? num202 : num203))))));
						}
						else
						{
							num206 = 0f;
						}
						int num207;
						if ((float)global::System.Math.Ceiling((num200 - num206) * (float)splitMeshCount) == float.PositiveInfinity)
						{
							num207 = int.MinValue;
						}
						else
						{
							float num213;
							if (!((num + (time - musicScoreInfo.time)) / num < 0f))
							{
								float num208 = (num + (time - musicScoreInfo.time)) / num;
								float num209 = 1f;
								float num210 = num208;
								uint num211 = (uint)global::System.BitConverter.SingleToInt32Bits(num210);
								uint num212 = (uint)global::System.BitConverter.SingleToInt32Bits(num209);
								num213 = ((num210 == num209) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | num212)) : (((num211 & 0x7FFFFFFF) > 2139095040 && (num211 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | 0x400000)) : (((num212 & 0x7FFFFFFF) > 2139095040 && (num212 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num212 | 0x400000)) : (((num211 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | 0x400000)) : (((num212 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num212 | 0x400000)) : ((!(num210 < num209)) ? num209 : num210))))));
							}
							else
							{
								num213 = 0f;
							}
							float num219;
							if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
							{
								float num214 = (num2 + (time - musicScoreInfo2.time)) / num2;
								float num215 = 1f;
								float num216 = num214;
								uint num217 = (uint)global::System.BitConverter.SingleToInt32Bits(num216);
								uint num218 = (uint)global::System.BitConverter.SingleToInt32Bits(num215);
								num219 = ((num216 == num215) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | num218)) : (((num217 & 0x7FFFFFFF) > 2139095040 && (num217 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040 && (num218 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : (((num217 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : ((!(num216 < num215)) ? num215 : num216))))));
							}
							else
							{
								num219 = 0f;
							}
							float num220 = (float)global::System.Math.Ceiling((num213 - num219) * (float)splitMeshCount);
							num207 = ((num220 == num220) ? ((!(num220 < 2.1474836E+09f)) ? int.MaxValue : ((num220 > -2.1474836E+09f) ? ((int)num220) : int.MinValue)) : 0);
						}
						num181 = num194 / (float)num207 + num37;
					}
					int num221 = num36 + 1;
					num35 = (uint)(num36 + 1);
					num36 = num221;
					num37 = num181;
				}
				float num227;
				if (!((num + (time - musicScoreInfo.time)) / num < 0f))
				{
					float num222 = (num + (time - musicScoreInfo.time)) / num;
					float num223 = 1f;
					float num224 = num222;
					uint num225 = (uint)global::System.BitConverter.SingleToInt32Bits(num224);
					uint num226 = (uint)global::System.BitConverter.SingleToInt32Bits(num223);
					num227 = ((num224 == num223) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | num226)) : (((num225 & 0x7FFFFFFF) > 2139095040 && (num225 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | 0x400000)) : (((num226 & 0x7FFFFFFF) > 2139095040 && (num226 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num226 | 0x400000)) : (((num225 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | 0x400000)) : (((num226 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num226 | 0x400000)) : ((!(num224 < num223)) ? num223 : num224))))));
				}
				else
				{
					num227 = 0f;
				}
				float num233;
				if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
				{
					float num228 = (num2 + (time - musicScoreInfo2.time)) / num2;
					float num229 = 1f;
					float num230 = num228;
					uint num231 = (uint)global::System.BitConverter.SingleToInt32Bits(num230);
					uint num232 = (uint)global::System.BitConverter.SingleToInt32Bits(num229);
					num233 = ((num230 == num229) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | num232)) : (((num231 & 0x7FFFFFFF) > 2139095040 && (num231 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | 0x400000)) : (((num232 & 0x7FFFFFFF) > 2139095040 && (num232 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num232 | 0x400000)) : (((num231 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | 0x400000)) : (((num232 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num232 | 0x400000)) : ((!(num230 < num229)) ? num229 : num230))))));
				}
				else
				{
					num233 = 0f;
				}
				int num234;
				if ((float)global::System.Math.Ceiling((num227 - num233) * (float)splitMeshCount) == float.PositiveInfinity)
				{
					num234 = int.MinValue;
				}
				else
				{
					float num240;
					if (!((num + (time - musicScoreInfo.time)) / num < 0f))
					{
						float num235 = (num + (time - musicScoreInfo.time)) / num;
						float num236 = 1f;
						float num237 = num235;
						uint num238 = (uint)global::System.BitConverter.SingleToInt32Bits(num237);
						uint num239 = (uint)global::System.BitConverter.SingleToInt32Bits(num236);
						num240 = ((num237 == num236) ? global::System.BitConverter.Int32BitsToSingle((int)(num238 | num239)) : (((num238 & 0x7FFFFFFF) > 2139095040 && (num238 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num238 | 0x400000)) : (((num239 & 0x7FFFFFFF) > 2139095040 && (num239 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | 0x400000)) : (((num238 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num238 | 0x400000)) : (((num239 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | 0x400000)) : ((!(num237 < num236)) ? num236 : num237))))));
					}
					else
					{
						num240 = 0f;
					}
					float num246;
					if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
					{
						float num241 = (num2 + (time - musicScoreInfo2.time)) / num2;
						float num242 = 1f;
						float num243 = num241;
						uint num244 = (uint)global::System.BitConverter.SingleToInt32Bits(num243);
						uint num245 = (uint)global::System.BitConverter.SingleToInt32Bits(num242);
						num246 = ((num243 == num242) ? global::System.BitConverter.Int32BitsToSingle((int)(num244 | num245)) : (((num244 & 0x7FFFFFFF) > 2139095040 && (num244 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num244 | 0x400000)) : (((num245 & 0x7FFFFFFF) > 2139095040 && (num245 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num244 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num244 | 0x400000)) : (((num245 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : ((!(num243 < num242)) ? num242 : num243))))));
					}
					else
					{
						num246 = 0f;
					}
					float num247 = (float)global::System.Math.Ceiling((num240 - num246) * (float)splitMeshCount);
					num234 = ((num247 == num247) ? ((!(num247 < 2.1474836E+09f)) ? int.MaxValue : ((num247 > -2.1474836E+09f) ? ((int)num247) : int.MinValue)) : 0);
				}
				return num234 + 1;
			}
			float num253;
			if (!((num + (time - musicScoreInfo.time)) / num < 0f))
			{
				float num248 = (num + (time - musicScoreInfo.time)) / num;
				float num249 = 1f;
				float num250 = num248;
				uint num251 = (uint)global::System.BitConverter.SingleToInt32Bits(num250);
				uint num252 = (uint)global::System.BitConverter.SingleToInt32Bits(num249);
				num253 = ((num250 == num249) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | num252)) : (((num251 & 0x7FFFFFFF) > 2139095040 && (num251 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num252 & 0x7FFFFFFF) > 2139095040 && (num252 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num252 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : ((!(num250 < num249)) ? num249 : num250))))));
			}
			else
			{
				num253 = 0f;
			}
			float num259;
			if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
			{
				float num254 = (num2 + (time - musicScoreInfo2.time)) / num2;
				float num255 = 1f;
				float num256 = num254;
				uint num257 = (uint)global::System.BitConverter.SingleToInt32Bits(num256);
				uint num258 = (uint)global::System.BitConverter.SingleToInt32Bits(num255);
				num259 = ((num256 == num255) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | num258)) : (((num257 & 0x7FFFFFFF) > 2139095040 && (num257 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : (((num258 & 0x7FFFFFFF) > 2139095040 && (num258 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num258 | 0x400000)) : (((num257 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : (((num258 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num258 | 0x400000)) : ((!(num256 < num255)) ? num255 : num256))))));
			}
			else
			{
				num259 = 0f;
			}
			int num260;
			if ((float)global::System.Math.Ceiling((num253 - num259) * (float)splitMeshCount) == float.PositiveInfinity)
			{
				num260 = int.MinValue;
			}
			else
			{
				float num266;
				if (!((num + (time - musicScoreInfo.time)) / num < 0f))
				{
					float num261 = (num + (time - musicScoreInfo.time)) / num;
					float num262 = 1f;
					float num263 = num261;
					uint num264 = (uint)global::System.BitConverter.SingleToInt32Bits(num263);
					uint num265 = (uint)global::System.BitConverter.SingleToInt32Bits(num262);
					num266 = ((num263 == num262) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | num265)) : (((num264 & 0x7FFFFFFF) > 2139095040 && (num264 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040 && (num265 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : (((num264 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : ((!(num263 < num262)) ? num262 : num263))))));
				}
				else
				{
					num266 = 0f;
				}
				float num272;
				if (!((num2 + (time - musicScoreInfo2.time)) / num2 < 0f))
				{
					float num267 = (num2 + (time - musicScoreInfo2.time)) / num2;
					float num268 = 1f;
					float num269 = num267;
					uint num270 = (uint)global::System.BitConverter.SingleToInt32Bits(num269);
					uint num271 = (uint)global::System.BitConverter.SingleToInt32Bits(num268);
					num272 = ((num269 == num268) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | num271)) : (((num270 & 0x7FFFFFFF) > 2139095040 && (num270 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | 0x400000)) : (((num271 & 0x7FFFFFFF) > 2139095040 && (num271 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num271 | 0x400000)) : (((num270 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | 0x400000)) : (((num271 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num271 | 0x400000)) : ((!(num269 < num268)) ? num268 : num269))))));
				}
				else
				{
					num272 = 0f;
				}
				float num273 = (float)global::System.Math.Ceiling((num266 - num272) * (float)splitMeshCount);
				num260 = ((num273 == num273) ? ((!(num273 < 2.1474836E+09f)) ? int.MaxValue : ((num273 > -2.1474836E+09f) ? ((int)num273) : int.MinValue)) : 0);
			}
			return num260 + 1;
		}

		static NoteLineView()
		{
			global::UnityEngine.Vector2[] array = new global::UnityEngine.Vector2[2];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector2
			{
				y = 0.125f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector2
			{
				x = 0.875f,
				y = 1f
			};
			offsetValue = array;
		}
	}
}
