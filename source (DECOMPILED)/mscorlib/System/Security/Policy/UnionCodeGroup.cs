using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000580 RID: 1408
	[ComVisible(true)]
	[Serializable]
	public sealed class UnionCodeGroup : CodeGroup
	{
		// Token: 0x06003F15 RID: 16149 RVA: 0x000DEEE6 File Offset: 0x000DD0E6
		public UnionCodeGroup(IMembershipCondition membershipCondition, PolicyStatement policy)
			: base(membershipCondition, policy)
		{
		}

		// Token: 0x06003F16 RID: 16150 RVA: 0x000DEC0F File Offset: 0x000DCE0F
		internal UnionCodeGroup(SecurityElement e, PolicyLevel level)
			: base(e, level)
		{
		}

		// Token: 0x06003F17 RID: 16151 RVA: 0x000E1EE4 File Offset: 0x000E00E4
		public override CodeGroup Copy()
		{
			return this.Copy(true);
		}

		// Token: 0x06003F18 RID: 16152 RVA: 0x000E1EF0 File Offset: 0x000E00F0
		internal CodeGroup Copy(bool childs)
		{
			UnionCodeGroup unionCodeGroup = new UnionCodeGroup(base.MembershipCondition, base.PolicyStatement);
			unionCodeGroup.Name = base.Name;
			unionCodeGroup.Description = base.Description;
			if (childs)
			{
				foreach (object obj in base.Children)
				{
					CodeGroup codeGroup = (CodeGroup)obj;
					unionCodeGroup.AddChild(codeGroup.Copy());
				}
			}
			return unionCodeGroup;
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x000E1F7C File Offset: 0x000E017C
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
			PermissionSet permissionSet = base.PolicyStatement.PermissionSet.Copy();
			if (base.Children.Count > 0)
			{
				foreach (object obj in base.Children)
				{
					PolicyStatement policyStatement = ((CodeGroup)obj).Resolve(evidence);
					if (policyStatement != null)
					{
						permissionSet = permissionSet.Union(policyStatement.PermissionSet);
					}
				}
			}
			PolicyStatement policyStatement2 = base.PolicyStatement.Copy();
			policyStatement2.PermissionSet = permissionSet;
			return policyStatement2;
		}

		// Token: 0x06003F1A RID: 16154 RVA: 0x000E2034 File Offset: 0x000E0234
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
			CodeGroup codeGroup = this.Copy(false);
			if (base.Children.Count > 0)
			{
				foreach (object obj in base.Children)
				{
					CodeGroup codeGroup2 = ((CodeGroup)obj).ResolveMatchingCodeGroups(evidence);
					if (codeGroup2 != null)
					{
						codeGroup.AddChild(codeGroup2);
					}
				}
			}
			return codeGroup;
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x000DECA8 File Offset: 0x000DCEA8
		public override string MergeLogic
		{
			get
			{
				return "Union";
			}
		}
	}
}
