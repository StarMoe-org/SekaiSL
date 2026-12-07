using System;
using CP;
using Sekai.Live;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class LiveNotesSettingPreview : BaseNoteView
	{
		[global::UnityEngine.SerializeField]
		private InputTimeEffectList inputTimeEffectList;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform noteRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform start;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform judgment;

		[global::UnityEngine.SerializeField]
		private new global::UnityEngine.GameObject note;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] noteSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] noteJudgeSprites;

		[global::UnityEngine.SerializeField]
		private NoteShowRateSettingPreview noteShowRateSettingPreview;

		private PreviewNormalNote[] normalNote;

		private global::UnityEngine.Transform[] normalForm;

		private float noteSpeed;

		private float noteTiming;

		private float noteShowRate;

		private float currentNoteSpeed;

		private float currentNoteTiming;

		private float currentNoteShowRate;

		private static readonly float baseTime = 1.4666667f;

		private static readonly float loopTime = 2f;

		private static readonly int PreviewCount = 3;

		private float musicTime;

		private global::UnityEngine.Material noteMaterial;

		public float NoteSpeed
		{
			get
			{
				return noteSpeed;
			}
			set
			{
				InputTimeEffectList inputTimeEffectList = this.inputTimeEffectList;
				noteSpeed = value;
				inputTimeEffectList.currentNoteSpeed = value;
			}
		}

		public float NoteTiming
		{
			get
			{
				return noteTiming;
			}
			set
			{
				noteTiming = value;
			}
		}

		public float NoteShowRate
		{
			get
			{
				return noteShowRate;
			}
			set
			{
				noteShowRate = value;
			}
		}

		public void SetSettings((float timingAdjust, float noteSpeed, float delayOptionFrame, float noteShowRate) setting)
		{
			global::Sekai.Live.LiveConfig.CacheSpeedTime = 0f;
			InputTimeEffectList inputTimeEffectList = this.inputTimeEffectList;
			noteSpeed = setting.noteSpeed;
			inputTimeEffectList.currentNoteSpeed = setting.noteSpeed;
			noteShowRate = LiveSettingData.CalculateNoteShowRate(setting.noteShowRate);
		}

		public void Setup(global::UnityEngine.UI.GraphicRaycaster raycaster, int noteSkinIndex)
		{
			normalNote = new PreviewNormalNote[PreviewCount];
			normalForm = new global::UnityEngine.Transform[PreviewCount];
			if (noteMaterial == null)
			{
				noteMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/Live/Note/ShowArea"));
			}
			int num = 0;
			long num2 = 0L;
			while (num < PreviewCount)
			{
				PreviewNormalNote[] array = normalNote;
				PreviewNormalNote previewNormalNote = global::CP.GameObjectUtility.Instantiate<PreviewNormalNote>(note, noteRoot);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (previewNormalNote is not null)
				{
					object obj = previewNormalNote;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num2] = previewNormalNote;
				normalNote[(nint)num2].Alpha = 0f;
				normalNote[(nint)num2].transform.localPosition = start.localPosition;
				PreviewNormalNote previewNormalNote2 = normalNote[(nint)num2];
				if (previewNormalNote2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Sprite[] array2 = noteSprites;
				if ((uint)noteSkinIndex >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.UI.CustomImage previewImage = previewNormalNote2.PreviewImage;
				if (previewImage is null)
				{
					throw new global::System.NullReferenceException();
				}
				previewImage.sprite = array2[noteSkinIndex];
				normalNote[(nint)num2].PreviewImage.material = noteMaterial;
				PreviewNormalNote previewNormalNote3 = normalNote[(nint)num2];
				global::UnityEngine.Transform[] array3 = normalForm;
				global::UnityEngine.Transform transform = previewNormalNote3.gameObject.transform;
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (transform is not null)
				{
					object obj2 = transform;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array3[(nint)num2] = transform;
				num2 = (uint)(num + 1);
				num++;
			}
			global::UnityEngine.Sprite[] array4 = noteJudgeSprites;
			int num3 = array4.Length;
			inputTimeEffectList.Setup(raycaster, start, judgment, array4[noteSkinIndex]);
			this.noteShowRateSettingPreview.Setup(noteShowRate);
			NoteShowRateSettingPreview noteShowRateSettingPreview = this.noteShowRateSettingPreview;
			noteMaterial.SetFloat("_NoteShowRate", noteShowRateSettingPreview.ShowRate);
			currentNoteSpeed = noteSpeed;
		}

		public void UpdateNote(float currentTime)
		{
			UpdateSetting();
			float noteDisplayOffsetTime = global::Sekai.Live.LiveConfig.GetNoteDisplayOffsetTime(currentNoteSpeed);
			float num = baseTime;
			float num2 = loopTime;
			int num3 = 0;
			long num4 = 0L;
			float num5 = float.MinValue;
			float currentTime2 = currentTime;
			int targetIndex = -1;
			while (num3 < PreviewCount)
			{
				PreviewNormalNote[] array = normalNote;
				float num6 = baseTime;
				float num7 = loopTime;
				PreviewNormalNote previewNormalNote = array[(nint)num4];
				float num8 = currentTime + noteDisplayOffsetTime;
				int num9 = num3;
				int num10;
				if ((currentTime - num) / num2 == float.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					float num11 = (currentTime - num) / num2;
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				previewNormalNote.Alpha = ((!(0f < (num8 - (num6 + num7 * (float)(num9 + num10))) / noteDisplayOffsetTime)) ? 0f : 1f);
				float num12 = noteDisplayOffsetTime + currentTime;
				int num13;
				if ((currentTime - num) / num2 == float.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					float num14 = (currentTime - num) / num2;
					num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
				float num15 = (num12 - (num6 + num7 * (float)(num13 + num3))) / noteDisplayOffsetTime;
				float num16 = 0f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				float noteViewProgress = global::Sekai.Live.LiveConfig.GetNoteViewProgress((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17))))));
				global::UnityEngine.Vector3 localPosition = start.localPosition;
				global::UnityEngine.Vector3 localPosition2 = judgment.localPosition;
				global::UnityEngine.Vector3 localPosition3 = start.localPosition;
				normalForm[(nint)num4].localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x + noteViewProgress * (localPosition2.x - localPosition3.x),
					y = localPosition.y + noteViewProgress * (localPosition2.y - localPosition3.y),
					z = localPosition.z + noteViewProgress * (localPosition2.z - localPosition3.z)
				};
				global::UnityEngine.Transform transform = normalForm[(nint)num4];
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = noteViewProgress * x,
					y = noteViewProgress * y,
					z = noteViewProgress * z
				};
				float num20 = noteDisplayOffsetTime + currentTime;
				int num21;
				if ((currentTime - num) / num2 == float.PositiveInfinity)
				{
					num21 = int.MinValue;
				}
				else
				{
					float num22 = (currentTime - num) / num2;
					num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
				}
				float num23 = (num20 - (num6 + num7 * (float)(num21 + num3))) / noteDisplayOffsetTime;
				float num24 = 0f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				if (((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num27)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : ((!(num25 > num24)) ? num24 : num25)))))) >= 1.2f)
				{
					normalNote[(nint)num4].Alpha = 0f;
					global::UnityEngine.Transform[] array2 = normalForm;
					if ((uint)num3 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.RectTransform rectTransform = start;
					if (rectTransform is null)
					{
						throw new global::System.NullReferenceException();
					}
					array2[(nint)num4].localPosition = rectTransform.localPosition;
				}
				float num28 = noteDisplayOffsetTime + currentTime;
				int num29;
				if ((currentTime - num) / num2 == float.PositiveInfinity)
				{
					num29 = int.MinValue;
				}
				else
				{
					float num30 = (currentTime - num) / num2;
					num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
				}
				float num31 = (num28 - (num6 + num7 * (float)(num29 + num3))) / noteDisplayOffsetTime;
				float num32 = 0f;
				float num33 = num31;
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				if (((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 & num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num34)) : ((!(num33 > num32)) ? num32 : num33)))))) > 0.5f)
				{
					float num36 = noteDisplayOffsetTime + currentTime;
					int num37;
					if ((currentTime - num) / num2 == float.PositiveInfinity)
					{
						num37 = int.MinValue;
					}
					else
					{
						float num38 = (currentTime - num) / num2;
						num37 = ((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0);
					}
					float num39 = (num36 - (num6 + num7 * (float)(num37 + num3))) / noteDisplayOffsetTime;
					float num40 = 0f;
					float num41 = num39;
					uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
					if (((num41 == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 & num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num43)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num42)) : ((!(num41 > num40)) ? num40 : num41)))))) < 1.2f)
					{
						float num44;
						if (baseTime > currentTime)
						{
							num44 = baseTime;
						}
						else
						{
							float num45 = baseTime;
							float num46 = loopTime;
							float num47 = noteDisplayOffsetTime + currentTime;
							int num48;
							if ((currentTime - num) / num2 == float.PositiveInfinity)
							{
								num48 = int.MinValue;
							}
							else
							{
								float num49 = (currentTime - num) / num2;
								num48 = ((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0);
							}
							float num50 = (num47 - (num6 + num7 * (float)(num48 + num3))) / noteDisplayOffsetTime;
							float num51 = 0f;
							float num52 = num50;
							uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
							uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
							float num57;
							if (((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : ((!(num52 > num51)) ? num51 : num52)))))) > 1f)
							{
								int num55;
								if ((currentTime - num) / num2 == float.PositiveInfinity)
								{
									num55 = int.MinValue;
								}
								else
								{
									float num56 = (currentTime - num) / num2;
									num55 = ((num56 == num56) ? ((!(num56 < 2.1474836E+09f)) ? int.MaxValue : ((num56 > -2.1474836E+09f) ? ((int)num56) : int.MinValue)) : 0);
								}
								num57 = num55;
							}
							else
							{
								int num58;
								if ((currentTime - num) / num2 == float.PositiveInfinity)
								{
									num58 = int.MinValue;
								}
								else
								{
									float num59 = (currentTime - num) / num2;
									num58 = ((num59 == num59) ? ((!(num59 < 2.1474836E+09f)) ? int.MaxValue : ((num59 > -2.1474836E+09f) ? ((int)num59) : int.MinValue)) : 0);
								}
								num57 = num58 + 1;
							}
							num44 = num45 + num46 * num57;
						}
						if (global::System.Math.Abs(currentTime - num44) < global::System.Math.Abs(num5))
						{
							num5 = currentTime - num44;
							targetIndex = num3;
						}
					}
				}
				num4 = (uint)(num3 + 1);
				num3++;
				currentTime2 = currentTime;
			}
			inputTimeEffectList.EffectUpdate(currentTime2, num5, targetIndex);
		}

		private void UpdateSetting()
		{
			SetNoteSpeed();
			SetNoteTiming();
			SetNoteShowRate();
		}

		private void SetNoteSpeed()
		{
			float obj = noteSpeed;
			if (!currentNoteSpeed.Equals(obj))
			{
				currentNoteSpeed = noteSpeed;
				global::Sekai.Live.LiveConfig.CacheSpeedTime = 0f;
			}
		}

		private void SetNoteTiming()
		{
			float obj = noteTiming;
			if (!currentNoteTiming.Equals(obj))
			{
				currentNoteTiming = noteTiming;
				global::Sekai.Live.LiveConfig.CacheTimingTime = 0f;
			}
		}

		private void SetNoteShowRate()
		{
			float obj = noteShowRate;
			if (!currentNoteShowRate.Equals(obj))
			{
				float num = noteShowRate;
				NoteShowRateSettingPreview noteShowRateSettingPreview = this.noteShowRateSettingPreview;
				currentNoteShowRate = num;
				noteShowRateSettingPreview.Setup(num);
				NoteShowRateSettingPreview noteShowRateSettingPreview2 = this.noteShowRateSettingPreview;
				noteMaterial.SetFloat("_NoteShowRate", noteShowRateSettingPreview2.ShowRate);
			}
		}

		private void OnDestroy()
		{
			if (noteMaterial != null)
			{
				UnityEngine.Object.Destroy(noteMaterial);
				noteMaterial = null;
			}
		}
	}
}
