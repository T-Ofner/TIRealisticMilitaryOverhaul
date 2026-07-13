using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000831 RID: 2097
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false, AllowMultiple = false)]
	public sealed class AsyncMethodBuilderAttribute : Attribute
	{
		// Token: 0x06005391 RID: 21393 RVA: 0x00125CE6 File Offset: 0x00123EE6
		public AsyncMethodBuilderAttribute(Type builderType)
		{
			this.BuilderType = builderType;
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06005392 RID: 21394 RVA: 0x00125CF5 File Offset: 0x00123EF5
		public Type BuilderType { get; }
	}
}
