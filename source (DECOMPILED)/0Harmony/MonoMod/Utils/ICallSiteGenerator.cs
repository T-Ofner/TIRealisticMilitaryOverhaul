using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils
{
	// Token: 0x020008A1 RID: 2209
	[NullableContext(1)]
	internal interface ICallSiteGenerator
	{
		// Token: 0x06002D56 RID: 11606
		Mono.Cecil.CallSite ToCallSite(ModuleDefinition module);
	}
}
