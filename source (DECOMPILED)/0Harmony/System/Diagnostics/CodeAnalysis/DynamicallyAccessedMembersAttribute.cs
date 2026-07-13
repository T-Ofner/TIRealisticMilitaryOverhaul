using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004AA RID: 1194
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
	internal sealed class DynamicallyAccessedMembersAttribute : Attribute
	{
		// Token: 0x06001A21 RID: 6689 RVA: 0x00055306 File Offset: 0x00053506
		public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes)
		{
			this.MemberTypes = memberTypes;
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001A22 RID: 6690 RVA: 0x00055315 File Offset: 0x00053515
		public DynamicallyAccessedMemberTypes MemberTypes { get; }
	}
}
