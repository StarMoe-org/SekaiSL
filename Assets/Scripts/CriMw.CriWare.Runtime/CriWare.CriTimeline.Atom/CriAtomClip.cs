#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_2018_1_OR_NEWER && CRIWARE_TIMELINE_1_OR_NEWER

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare {

namespace CriTimeline.Atom
{
	public class CriAtomClip : CriAtomClipBase
	{
		public string cueSheet;
		public string cueName;
		public CriAtomBehaviour templateBehaviour = new CriAtomBehaviour();

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) {
			return ScriptPlayable<CriAtomBehaviour>.Create(graph, templateBehaviour);
		}

		public override string CueName {
			get {
				return cueName;
			}
		}

		public override CriAtomExAcb GetAcb() => CriAtom.GetAcb(cueSheet);

		CriAtomCueSheet GetCueSheet() {
#if UNITY_EDITOR
			CriAtom atom = null;
#if UNITY_2023_1_OR_NEWER
			atom = UnityEngine.Object.FindAnyObjectByType<CriAtom>();
#else
			atom = UnityEngine.Object.FindObjectOfType<CriAtom>();
#endif
			if (atom == null)
			{
				Debug.LogWarning("[CRIWARE] Timeline Previewer: CriAtom not set in the scene");
				return null;
			}
			return atom.GetCueSheetInternal(cueSheet);
#else
			return CriAtom.GetCueSheet(cueSheet);
#endif
		}

		public override string AcbPath {
			get {
				var sheet = GetCueSheet();
				if (string.IsNullOrEmpty(sheet.acbFile))
					return null;
				return System.IO.Path.Combine(CriWare.Common.streamingAssetsPath, sheet.acbFile);
			}
		}

		public override string AwbPath {
			get
			{
				var sheet = GetCueSheet();
				if (string.IsNullOrEmpty(sheet.awbFile))
					return null;
				return System.IO.Path.Combine(CriWare.Common.streamingAssetsPath, sheet.awbFile);
			}
		}

		public override void SetCueFromAtomSource(CriAtomSourceBase atomSource) {
			if (!(atomSource is CriAtomSource)) return;
			if (string.IsNullOrEmpty(cueSheet)) {
				cueSheet = (atomSource as CriAtomSource).cueSheet;
			}
			if (string.IsNullOrEmpty(cueName)) {
				cueName = (atomSource as CriAtomSource).cueName;
			}
		}
	}

	public abstract class CriAtomClipBase : PlayableAsset, ITimelineClipAsset {
		public bool stopWithoutRelease = false;
		public bool muted = false;
		public bool ignoreBlend = false;
		public bool loopWithinClip = false;
		public bool stopAtClipEnd = true;

		[SerializeField, HideInInspector] private double clipDuration = 0.0;

		public ClipCaps clipCaps {
			get { return ClipCaps.Looping | ClipCaps.SpeedMultiplier | ClipCaps.Blending | ClipCaps.ClipIn; }
		}

		public void SetClipDuration(double clipDuration) {
			this.clipDuration = clipDuration;
		}

		public override double duration {
			get {
				return clipDuration > 0.0 ? clipDuration : 2.0;
			}
		}

#region Abstracts
		
		public abstract string CueName { get; }

		public abstract CriAtomExAcb GetAcb();
		public abstract string AcbPath { get; }
		public abstract string AwbPath { get; }

		public abstract void SetCueFromAtomSource(CriAtomSourceBase atomSource);
		
#endregion
	}
}

} //namespace CriWare
#endif
#else
using System;
using System.IO;

namespace CriWare.CriTimeline.Atom
{
	public class CriAtomClip : CriAtomClipBase
	{
		public string cueSheet;

		public string cueName;

		public override string CueName => cueName;

		public override string AcbPath
		{
			get
			{
				global::CriWare.CriAtomCueSheet criAtomCueSheet = global::CriWare.CriAtom.GetCueSheet(cueSheet);
				if (string.IsNullOrEmpty(criAtomCueSheet.acbFile))
				{
					return null;
				}
				return global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, criAtomCueSheet.acbFile);
			}
		}

		public override string AwbPath
		{
			get
			{
				global::CriWare.CriAtomCueSheet criAtomCueSheet = global::CriWare.CriAtom.GetCueSheet(cueSheet);
				if (string.IsNullOrEmpty(criAtomCueSheet.awbFile))
				{
					return null;
				}
				return global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, criAtomCueSheet.awbFile);
			}
		}

		public override global::CriWare.CriAtomExAcb GetAcb()
		{
			return global::CriWare.CriAtom.GetAcb(cueSheet);
		}

		private global::CriWare.CriAtomCueSheet GetCueSheet()
		{
			return global::CriWare.CriAtom.GetCueSheet(cueSheet);
		}

		public override void SetCueFromAtomSource(global::CriWare.CriAtomSourceBase atomSource)
		{
			if (atomSource is null || !(atomSource is global::CriWare.CriAtomSource))
			{
				return;
			}
			global::CriWare.CriAtomSource criAtomSource = atomSource as global::CriWare.CriAtomSource;
			if (string.IsNullOrEmpty(cueSheet))
			{
				if (!(atomSource is global::CriWare.CriAtomSource))
				{
					throw new global::System.NullReferenceException();
				}
				global::CriWare.CriAtomSource criAtomSource2 = atomSource as global::CriWare.CriAtomSource;
				cueSheet = criAtomSource.cueSheet;
			}
			if (string.IsNullOrEmpty(cueName))
			{
				if (!(atomSource is global::CriWare.CriAtomSource))
				{
					throw new global::System.NullReferenceException();
				}
				global::CriWare.CriAtomSource criAtomSource3 = atomSource as global::CriWare.CriAtomSource;
				cueName = criAtomSource.cueName;
			}
		}
	}
}

#endif
