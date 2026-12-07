using System;
using System.Runtime.CompilerServices;

namespace NaughtyAttributes
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public class ButtonAttribute : SpecialCaseDrawerAttribute
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private string Text__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private EButtonEnableMode SelectedEnableMode__BackingField;

		private string Text
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				Text__BackingField = value;
			}
		}

		private EButtonEnableMode SelectedEnableMode
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				SelectedEnableMode__BackingField = value;
			}
		}

		public ButtonAttribute(string text = null, EButtonEnableMode enabledMode = EButtonEnableMode.Always)
		{
			Text = text;
			SelectedEnableMode = enabledMode;
		}
	}
}
