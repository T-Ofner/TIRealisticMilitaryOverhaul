using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Interop.Attributes
{
	// Token: 0x020005D6 RID: 1494
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false)]
	internal sealed class FatInterfaceImplAttribute : Attribute
	{
		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x00063DD5 File Offset: 0x00061FD5
		public Type FatInterface { get; }

		// Token: 0x06001F5A RID: 8026 RVA: 0x00063DDD File Offset: 0x00061FDD
		public FatInterfaceImplAttribute(Type fatInterface)
		{
			this.FatInterface = fatInterface;
		}
	}
}
