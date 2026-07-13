using System;

namespace FullSerializer
{
	// Token: 0x02000454 RID: 1108
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class fsForwardAttribute : Attribute
	{
		// Token: 0x06001758 RID: 5976 RVA: 0x00079764 File Offset: 0x00077964
		public fsForwardAttribute(string memberName)
		{
			this.MemberName = memberName;
		}

		// Token: 0x0400155C RID: 5468
		public string MemberName;
	}
}
