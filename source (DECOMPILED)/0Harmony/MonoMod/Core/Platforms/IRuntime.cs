using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004E3 RID: 1251
	[NullableContext(1)]
	internal interface IRuntime
	{
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001B81 RID: 7041
		RuntimeKind Target { get; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001B82 RID: 7042
		RuntimeFeature Features { get; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001B83 RID: 7043
		Abi Abi { get; }

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001B84 RID: 7044
		// (remove) Token: 0x06001B85 RID: 7045
		[Nullable(2)]
		event OnMethodCompiledCallback OnMethodCompiled;

		// Token: 0x06001B86 RID: 7046
		MethodBase GetIdentifiable(MethodBase method);

		// Token: 0x06001B87 RID: 7047
		RuntimeMethodHandle GetMethodHandle(MethodBase method);

		// Token: 0x06001B88 RID: 7048
		bool RequiresGenericContext(MethodBase method);

		// Token: 0x06001B89 RID: 7049
		void DisableInlining(MethodBase method);

		// Token: 0x06001B8A RID: 7050
		[return: Nullable(2)]
		IDisposable PinMethodIfNeeded(MethodBase method);

		// Token: 0x06001B8B RID: 7051
		IntPtr GetMethodEntryPoint(MethodBase method);

		// Token: 0x06001B8C RID: 7052
		void Compile(MethodBase method);
	}
}
