#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAudioWriteStream
	{
		[global::System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute(global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		private delegate uint InternalDelegate(global::System.IntPtr cbobj, global::System.IntPtr data, uint numSamples);

		public delegate uint Delegate(float[][] buffer, uint numSamples);

		private InternalDelegate internalDelegate;

		public global::System.IntPtr callbackFunction { get; private set; }

		public global::System.IntPtr callbackPointer { get; private set; }

		public CriAudioWriteStream(global::System.IntPtr callbackFunction, global::System.IntPtr callbackPointer)
		{
			this.callbackFunction = callbackFunction;
			this.callbackPointer = callbackPointer;
		}

		public CriAudioWriteStream(Delegate callback, int numChannels, int bufferSize = 256)
		{
			float[][] buffer = new float[numChannels][];
			if (numChannels >= 1)
			{
				long num = 0L;
				while (true)
				{
					int num2 = bufferSize;
					buffer[(nint)num] = new float[num2];
					if (num + 1L >= numChannels)
					{
						break;
					}
					num++;
				}
			}
			internalDelegate = (global::System.IntPtr cbobj, global::System.IntPtr data, uint numSamples) =>
			{
				int num3 = bufferSize;
				if (numChannels >= 1)
				{
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						global::System.Runtime.InteropServices.Marshal.Copy(global::System.Runtime.InteropServices.Marshal.ReadIntPtr(data, global::System.IntPtr.Size * num4), buffer[(nint)num5], 0, (numSamples <= num3) ? ((int)numSamples) : num3);
						if (num5 + 1L >= numChannels)
						{
							break;
						}
						num4++;
						num5++;
					}
					return callback(buffer, (numSamples <= num3) ? numSamples : ((uint)num3));
				}
				return callback(buffer, (numSamples <= num3) ? numSamples : ((uint)num3));
			};
			callbackFunction = global::System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate(internalDelegate);
		}
	}
}

#endif
