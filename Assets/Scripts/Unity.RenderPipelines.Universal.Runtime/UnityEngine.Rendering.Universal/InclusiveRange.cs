using System;

namespace UnityEngine.Rendering.Universal
{
	internal struct InclusiveRange
	{
		public short start;

		public short end;

		public bool isEmpty => end < start;

		public static InclusiveRange empty => new InclusiveRange
		{
			start = short.MaxValue,
			end = short.MinValue
		};

		public InclusiveRange(short startEnd)
		{
			this.start = startEnd;
			this.end = startEnd;
		}

		public InclusiveRange(short start, short end)
		{
			this.start = start;
			this.end = end;
		}

		public void Expand(short index)
		{
			short num = global::System.Math.Min(start, index);
			short val = end;
			start = num;
			end = global::System.Math.Max(val, index);
		}

		public void Clamp(short min, short max)
		{
			short num = global::System.Math.Max(min, start);
			short val = end;
			start = num;
			end = global::System.Math.Min(max, val);
		}

		public bool Contains(short index)
		{
			if (start > index)
			{
				return false;
			}
			return end >= index;
		}

		public static InclusiveRange Merge(InclusiveRange a, InclusiveRange b)
		{
			short num = global::System.Math.Min(a.start, b.start);
			short num2 = global::System.Math.Max(a.end, b.end);
			return new InclusiveRange
			{
				start = num,
				end = num2
			};
		}

		public override string ToString()
		{
			return $"[{start}, {end}]";
		}
	}
}
