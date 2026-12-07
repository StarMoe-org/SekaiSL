using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[CustomStyle("SignalEmitter")]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public class SignalEmitter : Marker, global::UnityEngine.Playables.INotification, INotificationOptionProvider
	{
		[global::UnityEngine.SerializeField]
		private bool m_Retroactive;

		[global::UnityEngine.SerializeField]
		private bool m_EmitOnce;

		[global::UnityEngine.SerializeField]
		private SignalAsset m_Asset;

		public bool retroactive
		{
			get
			{
				return m_Retroactive;
			}
			set
			{
				m_Retroactive = value;
			}
		}

		public bool emitOnce
		{
			get
			{
				return m_EmitOnce;
			}
			set
			{
				m_EmitOnce = value;
			}
		}

		public SignalAsset asset
		{
			get
			{
				return m_Asset;
			}
			set
			{
				m_Asset = value;
			}
		}

		global::UnityEngine.PropertyName global::UnityEngine.Playables.INotification.id
		{
			get
			{
				string text = ((!(m_Asset != null)) ? string.Empty : m_Asset.name);
				global::UnityEngine.PropertyName propertyName = default;
				return new global::UnityEngine.PropertyName(text);
			}
		}

		NotificationFlags INotificationOptionProvider.flags
		{
			get
			{
				bool flag = m_Retroactive;
				bool flag2 = m_EmitOnce;
				return (NotificationFlags)((ushort)((!flag) ? 1 : 3) | (ushort)(short)((flag2 ? 1u : 0u) << (2 & 0xF)));
			}
		}
	}
}
