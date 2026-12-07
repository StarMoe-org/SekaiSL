using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerMessageBox : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		private global::UnityEngine.Rendering.DebugUI.MessageBox m_Field;

		private static global::UnityEngine.Color32 k_WarningBackgroundColor = new global::UnityEngine.Color32
		{
			r = 231,
			g = 180,
			b = 3,
			a = 30
		};

		private static global::UnityEngine.Color32 k_WarningTextColor = new global::UnityEngine.Color32
		{
			r = 231,
			g = 180,
			b = 3,
			a = byte.MaxValue
		};

		private static global::UnityEngine.Color32 k_ErrorBackgroundColor = new global::UnityEngine.Color32
		{
			r = 231,
			g = 75,
			b = 3,
			a = 30
		};

		private static global::UnityEngine.Color32 k_ErrorTextColor = new global::UnityEngine.Color32
		{
			r = 231,
			g = 75,
			b = 3,
			a = byte.MaxValue
		};

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.MessageBox>();
			global::UnityEngine.Rendering.DebugUI.MessageBox field = m_Field;
			nameLabel.text = field.displayName;
			global::UnityEngine.UI.Image component = GetComponent<global::UnityEngine.UI.Image>();
			uint num;
			byte b4;
			byte b5;
			byte b6;
			switch (m_Field.style)
			{
			default:
				return;
			case global::UnityEngine.Rendering.DebugUI.MessageBox.Style.Warning:
			{
				global::UnityEngine.Color32 color2 = k_WarningBackgroundColor;
				byte b7 = (byte)((color2.r | (color2.g << 8) | (color2.b << 16) | (color2.a << 24)) & 0xFF);
				byte b8 = (byte)(((uint)(color2.r | (color2.g << 8) | (color2.b << 16) | (color2.a << 24)) >> 8) & 0xFF);
				byte b9 = (byte)(((uint)(color2.r | (color2.g << 8) | (color2.b << 16) | (color2.a << 24)) >> 16) & 0xFF);
				num = (uint)(color2.r | (color2.g << 8) | (color2.b << 16) | (color2.a << 24)) >> 24;
				b4 = b9;
				b5 = b8;
				b6 = b7;
				break;
			}
			case global::UnityEngine.Rendering.DebugUI.MessageBox.Style.Error:
			{
				global::UnityEngine.Color32 color = k_ErrorBackgroundColor;
				byte b = (byte)((color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) & 0xFF);
				byte b2 = (byte)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 8) & 0xFF);
				byte b3 = (byte)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 16) & 0xFF);
				num = (uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 24;
				b4 = b3;
				b5 = b2;
				b6 = b;
				break;
			}
			}
			component.color = new global::UnityEngine.Color
			{
				r = (float)b6 / 255f,
				g = (float)b5 / 255f,
				b = (float)b4 / 255f,
				a = (float)num / 255f
			};
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			return false;
		}
	}
}
