using System;
using System.Linq;
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyCellGroup<TItemData, TContext> : FancyCell<TItemData[], TContext> where TContext : class, IFancyCellGroupContext, new()
	{
		protected virtual FancyCell<TItemData, TContext>[] Cells { get; private set; }

		protected virtual FancyCell<TItemData, TContext>[] InstantiateCells()
		{
			TContext context = Context;
			return global::System.Linq.Enumerable.Range(0, context.GetGroupCount()).Select((int _) =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				TContext context2 = Context;
				return UnityEngine.Object.Instantiate(context2.CellTemplate, transform);
			}).Select((global::UnityEngine.GameObject x) =>
			{
				if (x is null)
				{
					throw new global::System.NullReferenceException();
				}
				return x.GetComponent<FancyCell<TItemData, TContext>>();
			})
				.ToArray();
		}

		public override void Initialize()
		{
			Cells = InstantiateCells();
			int num = Cells.Length;
			int num2 = 4;
			long num3 = 4L;
			while (true)
			{
				if (num2 + -4 >= num)
				{
					return;
				}
				FancyCell<TItemData, TContext>[] cells = Cells;
				if ((uint)(num2 + -4) >= (uint)cells.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cells[(nint)(num3 + -4L)].SetContext(Context);
				FancyCell<TItemData, TContext>[] cells2 = Cells;
				if ((uint)(num2 + -4) >= (uint)cells2.Length)
				{
					break;
				}
				cells2[(nint)(num3 + -4L)].Initialize();
				num = Cells.Length;
				num2++;
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public override void UpdateContent(TItemData[] contents)
		{
			int index = Index;
			TContext context = Context;
			int num = context.GetGroupCount();
			int num2 = Cells.Length;
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				if (num3 >= num2)
				{
					return;
				}
				Cells[(nint)num4].Index = num * index + num3;
				FancyCell<TItemData, TContext>[] cells = Cells;
				if ((uint)num3 >= (uint)cells.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (contents == null)
				{
					throw new global::System.NullReferenceException();
				}
				cells[(nint)num4].SetVisible(num3 < contents.Length);
				if (Cells[(nint)num4].IsVisible)
				{
					FancyCell<TItemData, TContext>[] cells2 = Cells;
					if ((uint)num3 >= (uint)cells2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num3 >= (uint)contents.Length)
					{
						break;
					}
					cells2[(nint)num4].UpdateContent(contents[(nint)num4]);
				}
				num2 = Cells.Length;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public override void UpdatePosition(float position)
		{
			int num = Cells.Length;
			int num2 = 0;
			long num3 = 0L;
			while (num2 < num)
			{
				Cells[(nint)num3].UpdatePosition(position);
				num = Cells.Length;
				num2++;
				num3++;
			}
		}
	}
}
