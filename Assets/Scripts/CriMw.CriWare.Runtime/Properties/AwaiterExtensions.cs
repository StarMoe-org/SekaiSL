#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
internal static class AwaiterExtensions
{
    public static TAwaiter GetAwaiter<TAwaiter>(this TAwaiter awaiter) where TAwaiter : struct, System.Runtime.CompilerServices.INotifyCompletion => awaiter;
}

#endif
