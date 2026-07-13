using System;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x02000168 RID: 360
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	[MeansImplicitUse(ImplicitUseKindFlags.Assign)]
	public class InjectAttribute : InjectAttributeBase
	{
	}
}
