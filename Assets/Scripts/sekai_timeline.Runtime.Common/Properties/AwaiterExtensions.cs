internal static class AwaiterExtensions
{
    public static TAwaiter GetAwaiter<TAwaiter>(this TAwaiter awaiter) where TAwaiter : struct, System.Runtime.CompilerServices.INotifyCompletion => awaiter;
}
