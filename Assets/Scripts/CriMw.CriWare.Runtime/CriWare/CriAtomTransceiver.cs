#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2020 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

using System;
using UnityEngine;

/**
 * \addtogroup CRIATOM_UNITY_COMPONENT
 * @{
 */

namespace CriWare {

/**
 * <summary>Transceiver components</summary>
 * <remarks>
 * <para header='Description'>A component which provides spacial audio connection feature. Audio with 3D positioning enabled is submixed and output from a single point.<br/>
 * This component is used by attaching it to any GameObject.<br/>
 * To enable the feature, it is necessary to set CriAtomRegion to the sound source, listener and transceiver.<br/>
 * All transceiver parameters can be set in the Inspector<br/>
 * or the member functions of embedded CriAtomEx3dTransceiver.<br/>
 * All the information on position and orientation of the transceiver is taken from the attached GameObject.<br/>
 * If "Use Dedicated Input" is enabled,<br/>
 * position and orientation of the separately set GameObject are used for transceiver input.<br/>
 * Only one of this component can be attached to a GameObject.</para>
 * </remarks>
 * <seealso cref='CriAtomRegion'/>
 */
[AddComponentMenu("CRIWARE/CRI Atom Transceiver"), DisallowMultipleComponent]
public class CriAtomTransceiver : CriMonoBehaviour
{
	#region Fields & Properties
	/**
	 * <summary>The CriAtomEx3dTransceiver used internally.</summary>
	 * <remarks>
	 * <para header='Description'>If you want to control CriAtomEx3dTransceiver directly, get CriAtomEx3dTransceiver from this property.</para>
	 * </remarks>
	 */
	public CriAtomEx3dTransceiver transceiverHn { get; protected set; }
	/** <summary>Location of transceiver input (read only)</summary> */
	public Vector3 inputPos { get; private set; }
	/** <summary>Forward vector of transceiver input (read only)</summary> */
	public Vector3 inputFront { get; private set; }
	/** <summary>Upper vector of transceiver input (read only)</summary> */
	public Vector3 inputUp { get; private set; }
	/**
	 * <summary>Sets/gets 3D region of the sound source</summary>
	 */
	public CriAtomRegion region3d
	{
		get { return this.currentRegion; }
		set {
			if (this.currentRegion == value) {
				return;
			}
			/* Remove the reference frome the current region  */
			if (this.currentRegion != null) {
				this.currentRegion.referringTransceivers.Remove(this);
			}
			CriAtomEx3dRegion regionHandle = (value == null) ? null : value.region3dHn;
			if (this.transceiverHn != null) {
				this.transceiverHn.Set3dRegion(regionHandle);
				this.transceiverHn.Update();
				this.currentRegion = value;
				/* Seup a reference from a new region */
				if (this.currentRegion != null) {
					this.currentRegion.referringTransceivers.Add(this);
				}
			} else {
				Debug.LogError("[CRIWARE] Internal: The Transcevier is not initialized correctly.");
				this.currentRegion = null;
			}
		}
	}

	[SerializeField] private CriAtomRegion regionOnStart = null;
	[SerializeField] private bool useDedicatedInput = false;
	[SerializeField] private GameObject dedicatedInput = null;
	[SerializeField, Range(0, 1f)] private float outputVolume = 1f;
	[SerializeField] private float directAudioRadius = 0;
	[SerializeField] private float crossFadeDistance = 10f;
	[SerializeField, Range(0, 360f)] private float coneInsideAngle = 360f;
	[SerializeField, Range(0, 360f)] private float coneOutsideAngle = 360f;
	[SerializeField, Range(0, 1f)] private float coneOutsideVolume = 0f;
	[SerializeField] private float transceiverRadius = 1f;
	[SerializeField] private float interiorDistance = 3f;
	[SerializeField] public float minAttenuation = 1f;
	[SerializeField] public float maxAttenuation = 100f;

	[SerializeField] private string globalAisacName = string.Empty;
	[SerializeField] private float maxAngleAisacDelta = 1f;
	[SerializeField] private string distanceAisacControlId = string.Empty;
	[SerializeField] private string listenerAzimuthAisacControlId = string.Empty;
	[SerializeField] private string listenerElevationAisacControlId = string.Empty;
	[SerializeField] private string outputAzimuthAisacControlId = string.Empty;
	[SerializeField] private string outputElevationAisacControlId = string.Empty;

	[NonSerialized] public bool inspectorAisacSettingFoldout = false;

	private bool isInitialized = false;
	private bool dedicatedInputNotSetWarned = false;
	private CriAtomRegion currentRegion = null;
	#endregion

	#region Methods
	private void Awake()
	{
		this.InternalInitialize();
	}

	private void Start()
	{
		if (this.regionOnStart != null) {
			this.region3d = this.regionOnStart;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		this.InitializeParameters();
	}

	private void OnDestroy()
	{
		this.InternalFinalize();
	}

	protected virtual void InternalInitialize()
	{
		CriAtomPlugin.InitializeLibrary();
		this.transceiverHn = new CriAtomEx3dTransceiver();
		this.isInitialized = true;
	}

	protected virtual void InternalFinalize()
	{
		this.isInitialized = false;
		this.region3d = null;
		this.transceiverHn.Dispose();
		this.transceiverHn = null;
		CriAtomPlugin.FinalizeLibrary();
	}

	protected virtual void InitializeParameters()
	{
		if (this.transceiverHn != null) {
			this.ApplyCurrentPosition();
			this.ApplyParameters();
		} else {
			Debug.LogError("[CRIWARE] Internal: CriAtomEx3dTranceiver is not created correctly.", this);
		}
	}

	public override void CriInternalUpdate() { }

	public override void CriInternalLateUpdate()
	{
		this.ApplyCurrentPosition();
	}

	private void ApplyCurrentPosition()
	{
		if (this.isInitialized == false || this.transceiverHn == null) { return; }

		Vector3 position = this.transform.position;
		Vector3 front = this.transform.forward;
		Vector3 up = this.transform.up;
		this.transceiverHn.SetOutputPosition(position);
		this.transceiverHn.SetOutputOrientation(front, up);

		if (this.useDedicatedInput) {
			if (this.dedicatedInput != null) {
				var listenerTransform = this.dedicatedInput.transform;
				this.inputPos = listenerTransform.position;
				this.inputFront = listenerTransform.forward;
				this.inputUp = listenerTransform.up;
			} else {
				if (dedicatedInputNotSetWarned == false) {
					Debug.LogWarning("[CRIWARE] " + this.GetType().ToString() + " : dedicated input is not specified. The output object will also be used as input.", this);
					this.dedicatedInputNotSetWarned = true;
				}
				this.inputPos = position;
				this.inputFront = -front;
				this.inputUp = up;
			}
		} else {
			this.inputPos = position;
			this.inputFront = -front;
			this.inputUp = up;
		}
		this.transceiverHn.SetInputPosition(this.inputPos);
		this.transceiverHn.SetInputOrientation(this.inputFront, this.inputUp);

		this.transceiverHn.Update();
	}

	private void ApplyParameters()
	{
		if (this.isInitialized == false || this.transceiverHn == null) { return; }

		this.transceiverHn.SetOutputVolume(this.outputVolume);
		this.transceiverHn.SetInputCrossFadeField(this.directAudioRadius, this.crossFadeDistance);
		this.transceiverHn.SetOutputConeParameter(this.coneInsideAngle, this.coneOutsideAngle, this.coneOutsideVolume);
		this.transceiverHn.SetOutputInteriorPanField(this.transceiverRadius, this.interiorDistance);
		this.transceiverHn.SetOutputMinMaxDistance(this.minAttenuation, this.maxAttenuation);

		if (string.IsNullOrEmpty(globalAisacName) == false) {
			this.transceiverHn.AttachAisac(globalAisacName);
		}
		this.transceiverHn.SetMaxAngleAisacDelta(this.maxAngleAisacDelta);
		TrySetAisacControlId(distanceAisacControlId, this.transceiverHn.SetDistanceAisacControlId);
		TrySetAisacControlId(listenerAzimuthAisacControlId, this.transceiverHn.SetListenerBasedAzimuthAngleAisacControlId);
		TrySetAisacControlId(listenerElevationAisacControlId, this.transceiverHn.SetListenerBasedElevationAngleAisacControlId);
		TrySetAisacControlId(outputAzimuthAisacControlId, this.transceiverHn.SetTransceiverOutputBasedAzimuthAngleAisacControlId);
		TrySetAisacControlId(outputElevationAisacControlId, this.transceiverHn.SetTransceiverOutputBasedElevationAngleAisacControlId);

		this.transceiverHn.Update();
	}

	private delegate void SetControlIdMethod(ushort id);
	private void TrySetAisacControlId(string strId, SetControlIdMethod callback)
	{
		if (string.IsNullOrEmpty(strId) == false) {
			ushort controlId;
			if (ushort.TryParse(strId, out controlId)) {
				callback.Invoke(controlId);
			} else {
				Debug.LogError("[CRIWARE] " + this.GetType().ToString() + " : invalid AISAC control ID.", this);
			}
		}
	}

#if UNITY_EDITOR
	public void OnDrawGizmos()
	{
		if (this.enabled == false) { return; }

		Gizmos.color = Color.green;
		Gizmos.DrawLine(this.transform.position, this.transform.position + this.transform.up);
		if (UnityEditor.Selection.activeGameObject != this.gameObject) {
			Gizmos.DrawLine(this.transform.position, this.transform.position + this.transform.forward);
			UnityEditor.Handles.color = Color.green;
			UnityEditor.Handles.ArrowHandleCap(0, this.transform.position + this.transform.forward, this.transform.rotation, 1f, EventType.Repaint);
			UnityEditor.Handles.CircleHandleCap(0, this.transform.position, this.transform.rotation * Quaternion.LookRotation(Vector3.up), 1f, EventType.Repaint);
		}

		if (this.useDedicatedInput && this.dedicatedInput != null) {
			var transformTarget = this.dedicatedInput.transform;
			Gizmos.color = Color.green;
			Gizmos.DrawLine(transformTarget.position, transformTarget.position + transformTarget.forward);
			Gizmos.DrawLine(transformTarget.position, transformTarget.position + transformTarget.up);
			UnityEditor.Handles.color = Color.green;
			UnityEditor.Handles.ArrowHandleCap(0, transformTarget.position + transformTarget.forward, transformTarget.rotation, 1f, EventType.Repaint);
			UnityEditor.Handles.RectangleHandleCap(0, transformTarget.position, transformTarget.rotation * Quaternion.LookRotation(Vector3.up), 1f, EventType.Repaint);
		}
	}
#endif
	#endregion
} // end of class

} //namespace CriWare
/** @} */
/* end of file */

#else
using System;
using UnityEngine;

namespace CriWare
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.AddComponentMenu("CRIWARE/CRI Atom Transceiver")]
	public class CriAtomTransceiver : CriMonoBehaviour
	{
		private delegate void SetControlIdMethod(ushort id);

		[global::UnityEngine.SerializeField]
		private CriAtomRegion regionOnStart;

		[global::UnityEngine.SerializeField]
		private bool useDedicatedInput;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject dedicatedInput;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float outputVolume = 1f;

		[global::UnityEngine.SerializeField]
		private float directAudioRadius;

		[global::UnityEngine.SerializeField]
		private float crossFadeDistance = 10f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 360f)]
		private float coneInsideAngle = 360f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 360f)]
		private float coneOutsideAngle = 360f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float coneOutsideVolume;

		[global::UnityEngine.SerializeField]
		private float transceiverRadius = 1f;

		[global::UnityEngine.SerializeField]
		private float interiorDistance = 3f;

		[global::UnityEngine.SerializeField]
		public float minAttenuation = 1f;

		[global::UnityEngine.SerializeField]
		public float maxAttenuation = 100f;

		[global::UnityEngine.SerializeField]
		private string globalAisacName = string.Empty;

		[global::UnityEngine.SerializeField]
		private float maxAngleAisacDelta = 1f;

		[global::UnityEngine.SerializeField]
		private string distanceAisacControlId = string.Empty;

		[global::UnityEngine.SerializeField]
		private string listenerAzimuthAisacControlId = string.Empty;

		[global::UnityEngine.SerializeField]
		private string listenerElevationAisacControlId = string.Empty;

		[global::UnityEngine.SerializeField]
		private string outputAzimuthAisacControlId = string.Empty;

		[global::UnityEngine.SerializeField]
		private string outputElevationAisacControlId = string.Empty;

		[global::System.NonSerializedAttribute]
		public bool inspectorAisacSettingFoldout;

		private bool isInitialized;

		private bool dedicatedInputNotSetWarned;

		private CriAtomRegion currentRegion;

		public CriAtomEx3dTransceiver transceiverHn { get; protected set; }

		public global::UnityEngine.Vector3 inputPos { get; private set; }

		public global::UnityEngine.Vector3 inputFront { get; private set; }

		public global::UnityEngine.Vector3 inputUp { get; private set; }

		public CriAtomRegion region3d
		{
			get
			{
				return currentRegion;
			}
			set
			{
				if (currentRegion == value)
				{
					return;
				}
				if (currentRegion != null)
				{
					bool flag = currentRegion.referringTransceivers.Remove(this);
				}
				CriAtomEx3dTransceiver criAtomEx3dTransceiver;
				nint ex_3d_region;
				if (value == null)
				{
					criAtomEx3dTransceiver = transceiverHn;
					if (criAtomEx3dTransceiver == null)
					{
						global::UnityEngine.Debug.LogError("[CRIWARE] Internal: The Transcevier is not initialized correctly.");
						currentRegion = null;
						return;
					}
				}
				else
				{
					CriAtomEx3dRegion region3dHn = value.region3dHn;
					criAtomEx3dTransceiver = transceiverHn;
					if (criAtomEx3dTransceiver == null)
					{
						global::UnityEngine.Debug.LogError("[CRIWARE] Internal: The Transcevier is not initialized correctly.");
						currentRegion = null;
						return;
					}
					if (region3dHn != null)
					{
						ex_3d_region = region3dHn.nativeHandle;
						goto IL_0155;
					}
				}
				ex_3d_region = 0;
				IL_0155:
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_Set3dRegionHn(criAtomEx3dTransceiver.nativeHandle, ex_3d_region);
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_Update(transceiverHn.nativeHandle);
				currentRegion = value;
				if (currentRegion != null)
				{
					currentRegion.referringTransceivers.Add(this);
				}
			}
		}

		private void Awake()
		{
			InternalInitialize();
		}

		private void Start()
		{
			if (regionOnStart != null)
			{
				region3d = regionOnStart;
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			InitializeParameters();
		}

		private void OnDestroy()
		{
			InternalFinalize();
		}

		protected virtual void InternalInitialize()
		{
			CriAtomPlugin.InitializeLibrary();
			transceiverHn = new CriAtomEx3dTransceiver();
			isInitialized = true;
		}

		protected virtual void InternalFinalize()
		{
			isInitialized = false;
			region3d = null;
			transceiverHn.Dispose();
			transceiverHn = null;
			CriAtomPlugin.FinalizeLibrary();
		}

		protected virtual void InitializeParameters()
		{
			if (transceiverHn != null)
			{
				ApplyCurrentPosition();
				ApplyParameters();
			}
			else
			{
				global::UnityEngine.Debug.LogError("[CRIWARE] Internal: CriAtomEx3dTranceiver is not created correctly.", this);
			}
		}

		public override void CriInternalUpdate()
		{
		}

		public override void CriInternalLateUpdate()
		{
			ApplyCurrentPosition();
		}

		private void ApplyCurrentPosition()
		{
			if (!isInitialized || transceiverHn == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = base.transform.position;
			global::UnityEngine.Vector3 forward = base.transform.forward;
			global::UnityEngine.Vector3 up = base.transform.up;
			global::System.IntPtr nativeHandle = transceiverHn.nativeHandle;
			CriAtomEx.NativeVector position2 = new CriAtomEx.NativeVector
			{
				x = position.x,
				y = position.y,
				z = position.z
			};
			CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetOutputPosition(nativeHandle, ref position2);
			transceiverHn.SetOutputOrientation(forward, up);
			if (useDedicatedInput)
			{
				if (dedicatedInput != null)
				{
					global::UnityEngine.Transform transform = dedicatedInput.transform;
					inputPos = transform.position;
					inputFront = transform.forward;
					up = transform.up;
				}
				else if (dedicatedInputNotSetWarned)
				{
					inputPos = position;
					inputFront = new global::UnityEngine.Vector3
					{
						x = -forward.x,
						y = -forward.y,
						z = -forward.z
					};
				}
				else
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] " + GetType().ToString() + " : dedicated input is not specified. The output object will also be used as input.", this);
					dedicatedInputNotSetWarned = true;
					inputPos = position;
					inputFront = new global::UnityEngine.Vector3
					{
						x = -forward.x,
						y = -forward.y,
						z = -forward.z
					};
				}
			}
			else
			{
				inputPos = position;
				inputFront = new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				};
			}
			CriAtomEx3dTransceiver criAtomEx3dTransceiver = transceiverHn;
			inputUp = up;
			if (criAtomEx3dTransceiver == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = inputPos.x;
			float y = inputPos.y;
			float z = inputPos.z;
			global::System.IntPtr nativeHandle2 = criAtomEx3dTransceiver.nativeHandle;
			CriAtomEx.NativeVector position3 = new CriAtomEx.NativeVector
			{
				x = x,
				y = y,
				z = z
			};
			CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetInputPosition(nativeHandle2, ref position3);
			transceiverHn.SetInputOrientation(top: inputUp, front: inputFront);
			CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_Update(transceiverHn.nativeHandle);
		}

		private void ApplyParameters()
		{
			if (!isInitialized)
			{
				return;
			}
			CriAtomEx3dTransceiver criAtomEx3dTransceiver = transceiverHn;
			if (criAtomEx3dTransceiver != null)
			{
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetOutputVolume(volume: outputVolume, ex_3d_transceiver: criAtomEx3dTransceiver.nativeHandle);
				CriAtomEx3dTransceiver criAtomEx3dTransceiver2 = transceiverHn;
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetInputCrossFadeField(direct_audio_radius: directAudioRadius, crossfade_distance: crossFadeDistance, ex_3d_transceiver: criAtomEx3dTransceiver2.nativeHandle);
				CriAtomEx3dTransceiver criAtomEx3dTransceiver3 = transceiverHn;
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetOutputConeParameter(outside_angle: coneOutsideAngle, outside_volume: coneOutsideVolume, inside_angle: coneInsideAngle, ex_3d_transceiver: criAtomEx3dTransceiver3.nativeHandle);
				CriAtomEx3dTransceiver criAtomEx3dTransceiver4 = transceiverHn;
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetOutputInteriorPanField(transceiver_radius: transceiverRadius, interior_distance: interiorDistance, ex_3d_transceiver: criAtomEx3dTransceiver4.nativeHandle);
				CriAtomEx3dTransceiver criAtomEx3dTransceiver5 = transceiverHn;
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetOutputMinMaxAttenuationDistance(min_attenuation_distance: minAttenuation, max_attenuation_distance: maxAttenuation, ex_3d_transceiver: criAtomEx3dTransceiver5.nativeHandle);
				if (!string.IsNullOrEmpty(globalAisacName))
				{
					CriAtomEx3dTransceiver criAtomEx3dTransceiver6 = transceiverHn;
					CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_AttachAisac(global_aisac_name: globalAisacName, ex_3d_transceiver: criAtomEx3dTransceiver6.nativeHandle);
				}
				CriAtomEx3dTransceiver criAtomEx3dTransceiver7 = transceiverHn;
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_SetMaxAngleAisacDelta(max_delta: maxAngleAisacDelta, ex_3d_transceiver: criAtomEx3dTransceiver7.nativeHandle);
				TrySetAisacControlId(distanceAisacControlId, transceiverHn.SetDistanceAisacControlId);
				TrySetAisacControlId(listenerAzimuthAisacControlId, transceiverHn.SetListenerBasedAzimuthAngleAisacControlId);
				TrySetAisacControlId(listenerElevationAisacControlId, transceiverHn.SetListenerBasedElevationAngleAisacControlId);
				TrySetAisacControlId(outputAzimuthAisacControlId, transceiverHn.SetTransceiverOutputBasedAzimuthAngleAisacControlId);
				TrySetAisacControlId(outputElevationAisacControlId, transceiverHn.SetTransceiverOutputBasedElevationAngleAisacControlId);
				CriAtomEx3dTransceiver.UnsafeNativeMethods.criAtomEx3dTransceiver_Update(transceiverHn.nativeHandle);
			}
		}

		private void TrySetAisacControlId(string strId, SetControlIdMethod callback)
		{
			if (!string.IsNullOrEmpty(strId))
			{
				if (ushort.TryParse(strId, out var result))
				{
					callback(result);
				}
				else
				{
					global::UnityEngine.Debug.LogError("[CRIWARE] " + GetType().ToString() + " : invalid AISAC control ID.", this);
				}
			}
		}
	}
}

#endif
