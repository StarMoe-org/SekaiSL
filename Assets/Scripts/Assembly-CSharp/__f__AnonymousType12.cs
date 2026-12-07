using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
internal sealed class _003C_003Ef__AnonymousType12<_003CLabel_003Ej__TPar, _003CAttr_003Ej__TPar>
{
	[global::System.Diagnostics.DebuggerBrowsableAttribute(global::System.Diagnostics.DebuggerBrowsableState.Never)]
	private _003CLabel_003Ej__TPar _003CLabel_003Ei__Field;

	[global::System.Diagnostics.DebuggerBrowsableAttribute(global::System.Diagnostics.DebuggerBrowsableState.Never)]
	private _003CAttr_003Ej__TPar _003CAttr_003Ei__Field;

	public _003CLabel_003Ej__TPar Label => _003CLabel_003Ei__Field;

	public _003CAttr_003Ej__TPar Attr => _003CAttr_003Ei__Field;

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public _003C_003Ef__AnonymousType12(_003CLabel_003Ej__TPar Label, _003CAttr_003Ej__TPar Attr)
	{
		_003CLabel_003Ei__Field = Label;
		_003CAttr_003Ei__Field = Attr;
	}

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public override bool Equals(object value)
	{
		if (value != null)
		{
			_003C_003Ef__AnonymousType12<_003CLabel_003Ej__TPar, _003CAttr_003Ej__TPar> anon = value as _003C_003Ef__AnonymousType12<_003CLabel_003Ej__TPar, _003CAttr_003Ej__TPar>;
			if (this != anon)
			{
				if (anon != null)
				{
					if (global::System.Collections.Generic.EqualityComparer<_003CLabel_003Ej__TPar>.Default.Equals(_003CLabel_003Ei__Field, anon._003CLabel_003Ei__Field))
					{
						return global::System.Collections.Generic.EqualityComparer<_003CAttr_003Ej__TPar>.Default.Equals(_003CAttr_003Ei__Field, anon._003CAttr_003Ei__Field);
					}
					return false;
				}
				return false;
			}
			return true;
		}
		return this == null;
	}

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public override int GetHashCode()
	{
		int hashCode = global::System.Collections.Generic.EqualityComparer<_003CLabel_003Ej__TPar>.Default.GetHashCode(_003CLabel_003Ei__Field);
		return global::System.Collections.Generic.EqualityComparer<_003CAttr_003Ej__TPar>.Default.GetHashCode(_003CAttr_003Ei__Field) + hashCode * -1521134295 + -1414999063;
	}

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public override string ToString()
	{
		_003CLabel_003Ej__TPar val = default;
		_003CAttr_003Ej__TPar val2 = default;
		val = default;
		val2 = default;
		object[] array = new object[2];
		val = _003CLabel_003Ei__Field;
		string text;
		if (val != null)
		{
			text = val.ToString();
			if (text == null)
			{
				text = null;
			}
		}
		else
		{
			text = null;
		}
		array[0] = text;
		val2 = _003CAttr_003Ei__Field;
		if (val2 != null)
		{
			string text2 = val2.ToString();
			if (text2 == null)
			{
				array[1] = null;
				return string.Format(null, "{{ Label = {0}, Attr = {1} }}", array);
			}
			array[1] = text2;
			return string.Format(null, "{{ Label = {0}, Attr = {1} }}", array);
		}
		array[1] = null;
		return string.Format(null, "{{ Label = {0}, Attr = {1} }}", array);
	}
}
