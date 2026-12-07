using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal static class ConvertObservable
	{
		public static global::System.IObservable<TDst> Convert<TSrc, TDst>(this global::System.IObservable<TSrc> source, global::System.Func<TSrc, TDst> converter)
		{
			return new ConvertObservable<TSrc, TDst>(source, converter);
		}
	}
	internal class ConvertObservable<TSrc, TDst> : global::System.IObservable<TDst>
	{
		private readonly global::System.IObservable<TSrc> _source;

		private readonly global::System.Func<TSrc, TDst> _converter;

		public ConvertObservable(global::System.IObservable<TSrc> source, global::System.Func<TSrc, TDst> converter)
		{
			_source = source;
			_converter = converter;
		}

		public global::System.IDisposable Subscribe(global::System.IObserver<TDst> observer)
		{
			return _source.Subscribe((TSrc x) =>
			{
				TDst val = default;
				global::System.Func<TSrc, TDst> converter = _converter;
				if (converter == null)
				{
					throw new global::System.NullReferenceException();
				}
				val = converter(x);
				observer.OnNext(val);
			});
		}
	}
}
