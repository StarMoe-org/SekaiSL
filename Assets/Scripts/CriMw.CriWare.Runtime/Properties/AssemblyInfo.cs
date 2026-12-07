#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

[assembly: global::System.Diagnostics.DebuggableAttribute(global::System.Diagnostics.DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: global::System.Runtime.CompilerServices.CompilationRelaxationsAttribute(8)]
[assembly: global::System.Runtime.CompilerServices.RuntimeCompatibilityAttribute(WrapNonExceptionThrows = true)]

#endif
