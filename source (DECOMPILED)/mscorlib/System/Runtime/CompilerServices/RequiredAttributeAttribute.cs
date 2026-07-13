using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200088E RID: 2190
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class RequiredAttributeAttribute : Attribute
	{
		// Token: 0x06005471 RID: 21617 RVA: 0x001279E1 File Offset: 0x00125BE1
		public RequiredAttributeAttribute(Type requiredContract)
		{
			this.requiredContract = requiredContract;
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06005472 RID: 21618 RVA: 0x001279F0 File Offset: 0x00125BF0
		public Type RequiredContract
		{
			get
			{
				return this.requiredContract;
			}
		}

		// Token: 0x04002BD6 RID: 11222
		private Type requiredContract;
	}
}
