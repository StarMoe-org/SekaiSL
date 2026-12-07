using System;

namespace UnityEngine.Timeline
{
	public abstract class Marker : global::UnityEngine.ScriptableObject, IMarker
	{
		[global::UnityEngine.SerializeField]
		[TimeField(TimeFieldAttribute.UseEditMode.ApplyEditMode)]
		[global::UnityEngine.TooltipAttribute("Time for the marker")]
		private double m_Time;

		public TrackAsset parent { get; private set; }

		public double time
		{
			get
			{
				return m_Time;
			}
			set
			{
				m_Time = global::System.Math.Max(value, 0.0);
			}
		}

		void IMarker.Initialize(TrackAsset parentTrack)
		{
			if (!(parent == null))
			{
				return;
			}
			parent = parentTrack;
			try
			{
				OnInitialize(parentTrack);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError(ex.Message, this);
			}
		}

		public virtual void OnInitialize(TrackAsset aPent)
		{
		}
	}
}
