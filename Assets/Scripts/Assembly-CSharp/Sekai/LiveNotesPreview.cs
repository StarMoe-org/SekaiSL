using System;
using CP;
using Sekai.Live;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LiveNotesPreview : global::UnityEngine.MonoBehaviour
	{
		private const float NOTES_START_OFFSET_TIME = 0.05f;

		private const float MUSIC_START_OFFSET_TIME = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform noteRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform start;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform judgment;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject note;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] noteSprites;

		[global::UnityEngine.SerializeField]
		private NoteShowRateSettingPreview noteShowRateSettingPreview;

		private PreviewNormalNote normalNote;

		private global::UnityEngine.Transform normalForm;

		private float noteSpeed;

		private float currentNoteSpeed;

		private float currentTime;

		private float startTime;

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
				noteSpeed = value;
			}
		}

		private void Awake()
		{
			currentTime = global::UnityEngine.Time.timeSinceLevelLoad;
			float timeSinceLevelLoad = global::UnityEngine.Time.timeSinceLevelLoad;
			startTime = timeSinceLevelLoad + 0.05f;
			musicTime = timeSinceLevelLoad + 0.05f + 0.1f;
		}

		public void Setup()
		{
			if (noteMaterial == null)
			{
				noteMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/Live/Note/ShowArea"));
			}
			PreviewNormalNote previewNormalNote = (normalNote = global::CP.GameObjectUtility.Instantiate<PreviewNormalNote>(note, noteRoot));
			PreviewNormalNote previewNormalNote2 = normalNote;
			previewNormalNote.Alpha = 0f;
			normalNote.transform.localPosition = start.localPosition;
			LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
			PreviewNormalNote previewNormalNote3 = normalNote;
			if (previewNormalNote3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Sprite[] array = noteSprites;
			int noteSkinIndex = liveSettingData.NoteSkinIndex;
			if ((uint)noteSkinIndex >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::Sekai.UI.CustomImage previewImage = previewNormalNote3.PreviewImage;
			if (previewImage is null)
			{
				throw new global::System.NullReferenceException();
			}
			previewImage.sprite = array[noteSkinIndex];
			normalNote.PreviewImage.material = noteMaterial;
			normalForm = normalNote.gameObject.transform;
			this.noteShowRateSettingPreview.Setup(liveSettingData.NoteShowRate);
			NoteShowRateSettingPreview noteShowRateSettingPreview = this.noteShowRateSettingPreview;
			noteMaterial.SetFloat("_NoteShowRate", noteShowRateSettingPreview.ShowRate);
		}

		private void Update()
		{
			currentTime = global::UnityEngine.Time.timeSinceLevelLoad;
			SetNoteSpeed();
			if (currentTime >= startTime)
			{
				float noteDisplayOffsetTime = global::Sekai.Live.LiveConfig.GetNoteDisplayOffsetTime(currentNoteSpeed);
				float num = currentTime;
				float num2 = musicTime;
				normalNote.Alpha = ((!(0f < (noteDisplayOffsetTime + num - num2) / noteDisplayOffsetTime)) ? 0f : 1f);
				float num3 = (noteDisplayOffsetTime + num - num2) / noteDisplayOffsetTime;
				float num4 = 0f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				float noteViewProgress = global::Sekai.Live.LiveConfig.GetNoteViewProgress((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5))))));
				global::UnityEngine.Vector3 localPosition = start.localPosition;
				global::UnityEngine.Vector3 localPosition2 = judgment.localPosition;
				global::UnityEngine.Vector3 localPosition3 = start.localPosition;
				normalForm.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x + noteViewProgress * (localPosition2.x - localPosition3.x),
					y = localPosition.y + noteViewProgress * (localPosition2.y - localPosition3.y),
					z = localPosition.z + noteViewProgress * (localPosition2.z - localPosition3.z)
				};
				global::UnityEngine.Transform transform = normalForm;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = noteViewProgress * x,
					y = noteViewProgress * y,
					z = noteViewProgress * z
				};
				float num8 = (noteDisplayOffsetTime + num - num2) / noteDisplayOffsetTime;
				float num9 = 0f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				if (((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) >= 1.2f)
				{
					normalNote.Alpha = 0f;
					float num13 = currentTime;
					global::UnityEngine.RectTransform rectTransform = start;
					startTime = num13 + 0.05f;
					musicTime = noteDisplayOffsetTime + (num13 + 0.05f + 0.1f);
					normalForm.localPosition = rectTransform.localPosition;
				}
			}
		}

		private void SetNoteSpeed()
		{
			float num = noteSpeed;
			if (currentNoteSpeed != num)
			{
				currentNoteSpeed = num;
				global::Sekai.Live.LiveConfig.CacheSpeedTime = 0f;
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
