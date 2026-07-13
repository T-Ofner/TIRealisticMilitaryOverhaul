using System;

namespace Zenject
{
	// Token: 0x0200016A RID: 362
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	public class InjectLocalAttribute : InjectAttributeBase
	{
		// Token: 0x06000772 RID: 1906 RVA: 0x00013E4C File Offset: 0x0001204C
		public InjectLocalAttribute()
		{
			base.Source = InjectSources.Local;
		}
	}
}
