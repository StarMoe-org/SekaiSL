using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
internal sealed class _003C_003Ef__AnonymousType14<_003Ctype_003Ej__TPar, _003Cmethod_003Ej__TPar>
{
	[global::System.Diagnostics.DebuggerBrowsableAttribute(global::System.Diagnostics.DebuggerBrowsableState.Never)]
	private readonly _003Ctype_003Ej__TPar _003Ctype_003Ei__Field;

	[global::System.Diagnostics.DebuggerBrowsableAttribute(global::System.Diagnostics.DebuggerBrowsableState.Never)]
	private readonly _003Cmethod_003Ej__TPar _003Cmethod_003Ei__Field;

	public _003Ctype_003Ej__TPar type => _003Ctype_003Ei__Field;

	public _003Cmethod_003Ej__TPar method => _003Cmethod_003Ei__Field;

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public _003C_003Ef__AnonymousType14(_003Ctype_003Ej__TPar type, _003Cmethod_003Ej__TPar method)
	{
		_003Ctype_003Ei__Field = type;
		_003Cmethod_003Ei__Field = method;
	}

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public override bool Equals(object value)
	{
		if (value != null)
		{
			_003C_003Ef__AnonymousType14<_003Ctype_003Ej__TPar, _003Cmethod_003Ej__TPar> anon = value as _003C_003Ef__AnonymousType14<_003Ctype_003Ej__TPar, _003Cmethod_003Ej__TPar>;
			if (this != anon)
			{
				if (anon != null)
				{
					if (global::System.Collections.Generic.EqualityComparer<_003Ctype_003Ej__TPar>.Default.Equals(_003Ctype_003Ei__Field, anon._003Ctype_003Ei__Field))
					{
						return global::System.Collections.Generic.EqualityComparer<_003Cmethod_003Ej__TPar>.Default.Equals(x: _003Cmethod_003Ei__Field, y: anon._003Cmethod_003Ei__Field);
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
		int hashCode = global::System.Collections.Generic.EqualityComparer<_003Ctype_003Ej__TPar>.Default.GetHashCode(_003Ctype_003Ei__Field);
		return global::System.Collections.Generic.EqualityComparer<_003Cmethod_003Ej__TPar>.Default.GetHashCode(_003Cmethod_003Ei__Field) + hashCode * -1521134295 + 1528337611;
	}

	[global::System.Diagnostics.DebuggerHiddenAttribute]
	public override string ToString()
	{
		object[] array = new object[2];
		_003Ctype_003Ej__TPar val = _003Ctype_003Ei__Field;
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
		_003Cmethod_003Ej__TPar val2 = _003Cmethod_003Ei__Field;
		if (val2 != null)
		{
			string text2 = val2.ToString();
			if (text2 == null)
			{
				array[1] = null;
				return string.Format(null, "{{ type = {0}, method = {1} }}", array);
			}
			array[1] = text2;
			return string.Format(null, "{{ type = {0}, method = {1} }}", array);
		}
		array[1] = null;
		return string.Format(null, "{{ type = {0}, method = {1} }}", array);
	}
}
