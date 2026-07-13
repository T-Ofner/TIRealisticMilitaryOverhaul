using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000554 RID: 1364
	[ComVisible(true)]
	[Serializable]
	public sealed class AllMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition
	{
		// Token: 0x06003D61 RID: 15713 RVA: 0x00003B29 File Offset: 0x00001D29
		public bool Check(Evidence evidence)
		{
			return true;
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x000DCE76 File Offset: 0x000DB076
		public IMembershipCondition Copy()
		{
			return new AllMembershipCondition();
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x000DCE7D File Offset: 0x000DB07D
		public override bool Equals(object o)
		{
			return o is AllMembershipCondition;
		}

		// Token: 0x06003D64 RID: 15716 RVA: 0x000DCE88 File Offset: 0x000DB088
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003D65 RID: 15717 RVA: 0x000DCE92 File Offset: 0x000DB092
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x000DCEAC File Offset: 0x000DB0AC
		public override int GetHashCode()
		{
			return typeof(AllMembershipCondition).GetHashCode();
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x000DCEBD File Offset: 0x000DB0BD
		public override string ToString()
		{
			return "All code";
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x000DCEC4 File Offset: 0x000DB0C4
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x000DCECD File Offset: 0x000DB0CD
		public SecurityElement ToXml(PolicyLevel level)
		{
			return MembershipConditionHelper.Element(typeof(AllMembershipCondition), this.version);
		}

		// Token: 0x04001F95 RID: 8085
		private readonly int version = 1;
	}
}
