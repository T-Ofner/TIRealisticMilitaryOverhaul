using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200049B RID: 1179
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	internal sealed class InterpolatedStringHandlerArgumentAttribute : Attribute
	{
		// Token: 0x06001A07 RID: 6663 RVA: 0x00055207 File Offset: 0x00053407
		public InterpolatedStringHandlerArgumentAttribute(string argument)
		{
			this.Arguments = new string[] { argument };
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x0005521F File Offset: 0x0005341F
		public InterpolatedStringHandlerArgumentAttribute(params string[] arguments)
		{
			this.Arguments = arguments;
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x0005522E File Offset: 0x0005342E
		public string[] Arguments { get; }
	}
}
