using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000566 RID: 1382
	[ComVisible(true)]
	[Serializable]
	public sealed class FirstMatchCodeGroup : CodeGroup
	{
		// Token: 0x06003E1C RID: 15900 RVA: 0x000DEEE6 File Offset: 0x000DD0E6
		public FirstMatchCodeGroup(IMembershipCondition membershipCondition, PolicyStatement policy)
			: base(membershipCondition, policy)
		{
		}

		// Token: 0x06003E1D RID: 15901 RVA: 0x000DEC0F File Offset: 0x000DCE0F
		internal FirstMatchCodeGroup(SecurityElement e, PolicyLevel level)
			: base(e, level)
		{
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x000DEEF0 File Offset: 0x000DD0F0
		public override string MergeLogic
		{
			get
			{
				return "First Match";
			}
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x000DEEF8 File Offset: 0x000DD0F8
		public override CodeGroup Copy()
		{
			FirstMatchCodeGroup firstMatchCodeGroup = this.CopyNoChildren();
			foreach (object obj in base.Children)
			{
				CodeGroup codeGroup = (CodeGroup)obj;
				firstMatchCodeGroup.AddChild(codeGroup.Copy());
			}
			return firstMatchCodeGroup;
		}

		// Token: 0x06003E20 RID: 15904 RVA: 0x000DEF60 File Offset: 0x000DD160
		public override PolicyStatement Resolve(Evidence evidence)
		{
			if (evidence == null)
			{
				throw new ArgumentNullException("evidence");
			}
			if (!base.MembershipCondition.Check(evidence))
			{
				return null;
			}
			foreach (object obj in base.Children)
			{
				PolicyStatement policyStatement = ((CodeGroup)obj).Resolve(evidence);
				if (policyStatement != null)
				{
					return policyStatement;
				}
			}
			return base.PolicyStatement;
		}

		// Token: 0x06003E21 RID: 15905 RVA: 0x000DEFE8 File Offset: 0x000DD1E8
		public override CodeGroup ResolveMatchingCodeGroups(Evidence evidence)
		{
			if (evidence == null)
			{
				throw new ArgumentNullException("evidence");
			}
			if (!base.MembershipCondition.Check(evidence))
			{
				return null;
			}
			foreach (object obj in base.Children)
			{
				CodeGroup codeGroup = (CodeGroup)obj;
				if (codeGroup.Resolve(evidence) != null)
				{
					return codeGroup.Copy();
				}
			}
			return this.CopyNoChildren();
		}

		// Token: 0x06003E22 RID: 15906 RVA: 0x000DF074 File Offset: 0x000DD274
		private FirstMatchCodeGroup CopyNoChildren()
		{
			return new FirstMatchCodeGroup(base.MembershipCondition, base.PolicyStatement)
			{
				Name = base.Name,
				Description = base.Description
			};
		}
	}
}
