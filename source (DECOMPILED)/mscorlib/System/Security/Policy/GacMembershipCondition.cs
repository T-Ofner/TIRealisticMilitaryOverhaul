using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000568 RID: 1384
	[ComVisible(true)]
	[Serializable]
	public sealed class GacMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition
	{
		// Token: 0x06003E2D RID: 15917 RVA: 0x000DF108 File Offset: 0x000DD308
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				if (hostEnumerator.Current is GacInstalled)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003E2E RID: 15918 RVA: 0x000DF13B File Offset: 0x000DD33B
		public IMembershipCondition Copy()
		{
			return new GacMembershipCondition();
		}

		// Token: 0x06003E2F RID: 15919 RVA: 0x000DF142 File Offset: 0x000DD342
		public override bool Equals(object o)
		{
			return o != null && o is GacMembershipCondition;
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x000DF152 File Offset: 0x000DD352
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x000DF15C File Offset: 0x000DD35C
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x000DF176 File Offset: 0x000DD376
		public override string ToString()
		{
			return "GAC";
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x000DF17D File Offset: 0x000DD37D
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x000DF186 File Offset: 0x000DD386
		public SecurityElement ToXml(PolicyLevel level)
		{
			return MembershipConditionHelper.Element(typeof(GacMembershipCondition), this.version);
		}

		// Token: 0x04001FDC RID: 8156
		private readonly int version = 1;
	}
}
