using System;
using System.Diagnostics;

namespace System.Runtime.Versioning
{
	// Token: 0x020006C0 RID: 1728
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property, Inherited = false)]
	[Conditional("RESOURCE_ANNOTATION_WORK")]
	public sealed class ResourceConsumptionAttribute : Attribute
	{
		// Token: 0x06004984 RID: 18820 RVA: 0x00107FA2 File Offset: 0x001061A2
		public ResourceConsumptionAttribute(ResourceScope resourceScope)
		{
			this._resourceScope = resourceScope;
			this._consumptionScope = this._resourceScope;
		}

		// Token: 0x06004985 RID: 18821 RVA: 0x00107FBD File Offset: 0x001061BD
		public ResourceConsumptionAttribute(ResourceScope resourceScope, ResourceScope consumptionScope)
		{
			this._resourceScope = resourceScope;
			this._consumptionScope = consumptionScope;
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06004986 RID: 18822 RVA: 0x00107FD3 File Offset: 0x001061D3
		public ResourceScope ResourceScope
		{
			get
			{
				return this._resourceScope;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06004987 RID: 18823 RVA: 0x00107FDB File Offset: 0x001061DB
		public ResourceScope ConsumptionScope
		{
			get
			{
				return this._consumptionScope;
			}
		}

		// Token: 0x0400268A RID: 9866
		private ResourceScope _consumptionScope;

		// Token: 0x0400268B RID: 9867
		private ResourceScope _resourceScope;
	}
}
