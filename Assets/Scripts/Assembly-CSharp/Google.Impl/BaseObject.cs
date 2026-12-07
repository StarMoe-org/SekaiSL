using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace Google.Impl
{
	internal abstract class BaseObject : global::System.IDisposable
	{
		internal delegate global::System.UIntPtr OutStringMethod([global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] out_bytes, global::System.UIntPtr out_size);

		private global::System.Runtime.InteropServices.HandleRef selfHandleRef;

		private static global::System.Runtime.InteropServices.HandleRef nullSelf;

		public BaseObject(global::System.IntPtr intPtr)
		{
			global::System.Runtime.InteropServices.HandleRef handleRef = default;
			selfHandleRef = new global::System.Runtime.InteropServices.HandleRef(this, intPtr);
		}

		protected global::System.Runtime.InteropServices.HandleRef SelfPtr()
		{
			global::System.Runtime.InteropServices.HandleRef handleRef = nullSelf;
			if (!selfHandleRef.Equals(handleRef))
			{
				return selfHandleRef;
			}
			throw new global::System.InvalidOperationException("Attempted to use object after it was cleaned up");
		}

		public virtual void Dispose()
		{
			selfHandleRef = nullSelf;
		}

		internal static string OutParamsToString(OutStringMethod outStringMethod)
		{
			global::System.UIntPtr out_size = outStringMethod(null, (global::System.UIntPtr)0u);
			if (out_size.Equals((nuint)0u))
			{
				return null;
			}
			try
			{
				byte[] array = new byte[out_size.ToUInt32()];
				global::System.UIntPtr uIntPtr = outStringMethod(array, out_size);
				return global::System.Text.Encoding.UTF8.GetString(array, 0, (int)out_size.ToUInt32() + -1);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("Exception creating string from char array: " + ex);
				return string.Empty;
			}
		}
	}
}
