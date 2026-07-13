using System;
using System.Reflection;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004E4 RID: 1252
	// (Invoke) Token: 0x06001B8E RID: 7054
	internal delegate void OnMethodCompiledCallback(RuntimeMethodHandle methodHandle, MethodBase method, IntPtr codeStart, IntPtr codeRw, ulong codeSize);
}
