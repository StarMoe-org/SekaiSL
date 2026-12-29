using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The zip files songs are shared as (SLPack): reads stored and deflated entries, writes stored ones, all in memory.
	/// System.IO.Compression.ZipArchive is in an assembly Unity does not reference; DeflateStream is in System.dll.
	/// </summary>
	public sealed class SLZip
	{
		public sealed class Entry
		{
			public string Name;
			public long Size;
			internal long Packed;
			internal int Method;
			internal int Header;
		}

		private readonly byte[] data;

		public readonly List<Entry> Entries = new List<Entry>();

		public static bool Is(byte[] d) => d.Length > 4 && d[0] == 'P' && d[1] == 'K' && d[2] == 3 && d[3] == 4;

		public SLZip(byte[] zip)
		{
			data = zip;
			int end = -1;
			for (int i = zip.Length - 22; i >= 0 && i >= zip.Length - 22 - 0xFFFF; i--)
			{
				if (U32(i) == 0x06054b50u)
				{
					end = i;
					break;
				}
			}
			if (end < 0) throw new InvalidDataException("zip 文件不完整");
			int count = U16(end + 10);
			long at = U32(end + 16);
			if (count == 0xFFFF || at == 0xFFFFFFFFL) throw new InvalidDataException("zip 文件太大");
			for (int n = 0; n < count; n++)
			{
				if (at + 46 > zip.Length || U32((int)at) != 0x02014b50u) throw new InvalidDataException("zip 目录损坏");
				int p = (int)at, flags = U16(p + 8), nameLength = U16(p + 28);
				if (p + 46 + nameLength > zip.Length) throw new InvalidDataException("zip 目录损坏");
				if ((flags & 1) != 0) throw new InvalidDataException("zip 文件设有密码，无法读取");
				var e = new Entry { Method = U16(p + 10), Packed = U32(p + 20), Size = U32(p + 24), Header = (int)Math.Min(int.MaxValue, U32(p + 42)) };
				e.Name = NameOf(zip, p + 46, nameLength, (flags & 0x800) != 0).Replace('\\', '/');
				if (!e.Name.EndsWith("/", StringComparison.Ordinal)) Entries.Add(e);
				at += 46 + nameLength + U16(p + 30) + U16(p + 32);
			}
		}

		/// <summary>UTF-8 (marked or not), else bytes as they are: such a name only has to match itself.</summary>
		private static string NameOf(byte[] d, int at, int length, bool utf8)
		{
			try
			{
				return new UTF8Encoding(false, !utf8).GetString(d, at, length);
			}
			catch (ArgumentException)
			{
				var sb = new StringBuilder(length);
				for (int i = 0; i < length; i++) sb.Append((char)d[at + i]);
				return sb.ToString();
			}
		}

		public byte[] Read(Entry e, int max)
		{
			if (e.Size > max) throw new InvalidDataException($"{e.Name} 太大（{e.Size / 1048576} MB）");
			if (e.Header + 30L > data.Length || U32(e.Header) != 0x04034b50u) throw new InvalidDataException("zip 损坏：" + e.Name);
			long start = e.Header + 30L + U16(e.Header + 26) + U16(e.Header + 28);
			if (start + e.Packed > data.Length) throw new InvalidDataException("zip 不完整：" + e.Name);
			var result = new byte[e.Size];
			if (e.Method == 0)
			{
				if (e.Packed != e.Size) throw new InvalidDataException("zip 损坏：" + e.Name);
				Buffer.BlockCopy(data, (int)start, result, 0, result.Length);
			}
			else if (e.Method == 8)
			{
				using (var deflate = new DeflateStream(new MemoryStream(data, (int)start, (int)e.Packed, false), CompressionMode.Decompress))
				{
					// No more than the size the directory gives is ever taken out.
					int got = 0, n;
					while (got < result.Length && (n = deflate.Read(result, got, result.Length - got)) > 0) got += n;
					if (got != result.Length) throw new InvalidDataException("zip 损坏：" + e.Name);
				}
			}
			else
			{
				throw new InvalidDataException("zip 用了不支持的压缩方式");
			}
			return result;
		}

		public static void Write(string path, IEnumerable<KeyValuePair<string, byte[]>> files)
		{
			using (FileStream f = File.Create(path))
			using (var w = new BinaryWriter(f))
			{
				var directory = new MemoryStream();
				var d = new BinaryWriter(directory);
				int count = 0;
				DateTime now = DateTime.Now;
				uint time = (uint)((now.Hour << 11) | (now.Minute << 5) | (now.Second / 2) | ((now.Year - 1980) << 25) | (now.Month << 21) | (now.Day << 16));
				foreach (KeyValuePair<string, byte[]> file in files)
				{
					byte[] name = Encoding.UTF8.GetBytes(file.Key);
					uint at = (uint)f.Position, crc = Crc(file.Value), size = (uint)file.Value.Length;
					w.Write(0x04034b50u);
					Common(w);
					w.Write(name);
					w.Write(file.Value);
					d.Write(0x02014b50u);
					d.Write((ushort)20);
					Common(d);
					d.Write((ushort)0); // comment
					d.Write((ushort)0); // disk
					d.Write((ushort)0); // attributes
					d.Write(0u);
					d.Write(at);
					d.Write(name);
					count++;

					void Common(BinaryWriter to)
					{
						to.Write((ushort)20);
						to.Write((ushort)0x800); // the name is UTF-8
						to.Write((ushort)0); // stored
						to.Write(time);
						to.Write(crc);
						to.Write(size);
						to.Write(size);
						to.Write((ushort)name.Length);
						to.Write((ushort)0);
					}
				}
				d.Flush();
				uint start = (uint)f.Position;
				byte[] list = directory.ToArray();
				w.Write(list);
				w.Write(0x06054b50u);
				w.Write(0u);
				w.Write((ushort)count);
				w.Write((ushort)count);
				w.Write((uint)list.Length);
				w.Write(start);
				w.Write((ushort)0);
			}
		}

		private static uint[] table;

		private static uint Crc(byte[] d)
		{
			if (table == null)
			{
				var t = new uint[256];
				for (uint i = 0; i < 256; i++)
				{
					uint c = i;
					for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
					t[i] = c;
				}
				table = t;
			}
			uint crc = 0xFFFFFFFFu;
			foreach (byte b in d) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
			return ~crc;
		}

		private int U16(int at) => data[at] | (data[at + 1] << 8);

		private uint U32(int at) => (uint)(data[at] | (data[at + 1] << 8) | (data[at + 2] << 16) | (data[at + 3] << 24));
	}
}
