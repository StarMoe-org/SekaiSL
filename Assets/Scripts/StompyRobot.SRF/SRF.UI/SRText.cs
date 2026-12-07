using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/SRText")]
	public class SRText : global::UnityEngine.UI.Text
	{
		public event global::System.Action<global::SRF.UI.SRText> LayoutDirty;

		public override void SetLayoutDirty()
		{
			base.SetLayoutDirty();
			this.LayoutDirty?.Invoke(this);
		}
	}
}
