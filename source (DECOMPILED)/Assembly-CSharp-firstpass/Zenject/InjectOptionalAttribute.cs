using System;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x0200016B RID: 363
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	[MeansImplicitUse(ImplicitUseKindFlags.Assign)]
	public class InjectOptionalAttribute : InjectAttributeBase
	{
		// Token: 0x06000773 RID: 1907 RVA: 0x00013E5B File Offset: 0x0001205B
		public InjectOptionalAttribute()
		{
			base.Optional = true;
		}
	}
}
