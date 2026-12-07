using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	[global::System.Runtime.InteropServices.ComVisibleAttribute(true)]
	[global::System.Runtime.InteropServices.GuidAttribute("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	[global::System.Runtime.InteropServices.ClassInterfaceAttribute(global::System.Runtime.InteropServices.ClassInterfaceType.AutoDispatch)]
	public sealed class ZlibCodec
	{
		public byte[] InputBuffer;

		public int NextIn;

		public int AvailableBytesIn;

		public long TotalBytesIn;

		public byte[] OutputBuffer;

		public int NextOut;

		public int AvailableBytesOut;

		public long TotalBytesOut;

		public string Message;

		internal DeflateManager dstate;

		internal InflateManager istate;

		internal uint _Adler32;

		public CompressionLevel CompressLevel = CompressionLevel.Default;

		public int WindowBits = 15;

		public CompressionStrategy Strategy;

		public int InitializeInflate(bool expectRfc1950Header)
		{
			int num = InitializeInflate(WindowBits, expectRfc1950Header);
			return 0;
		}

		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			DeflateManager deflateManager = dstate;
			WindowBits = windowBits;
			if (deflateManager == null)
			{
				InflateManager inflateManager = new InflateManager();
				inflateManager._handleRfc1950HeaderBytes = expectRfc1950Header;
				istate = inflateManager;
				int num = istate.Initialize(this, windowBits);
				return 0;
			}
			throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
		}

		public int Inflate(FlushType flush)
		{
			InflateManager inflateManager = istate;
			if (inflateManager != null)
			{
				return inflateManager.Inflate(flush);
			}
			throw new ZlibException("No Inflate State!");
		}
	}
}
