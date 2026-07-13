using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000565 RID: 1381
	[ComVisible(true)]
	[Serializable]
	public sealed class FileCodeGroup : CodeGroup
	{
		// Token: 0x06003E10 RID: 15888 RVA: 0x000DEBFE File Offset: 0x000DCDFE
		public FileCodeGroup(IMembershipCondition membershipCondition, FileIOPermissionAccess access)
			: base(membershipCondition, null)
		{
			this.m_access = access;
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x000DEC0F File Offset: 0x000DCE0F
		internal FileCodeGroup(SecurityElement e, PolicyLevel level)
			: base(e, level)
		{
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x000DEC1C File Offset: 0x000DCE1C
		public override CodeGroup Copy()
		{
			FileCodeGroup fileCodeGroup = new FileCodeGroup(base.MembershipCondition, this.m_access);
			fileCodeGroup.Name = base.Name;
			fileCodeGroup.Description = base.Description;
			foreach (object obj in base.Children)
			{
				CodeGroup codeGroup = (CodeGroup)obj;
				fileCodeGroup.AddChild(codeGroup.Copy());
			}
			return fileCodeGroup;
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06003E13 RID: 15891 RVA: 0x000DECA8 File Offset: 0x000DCEA8
		public override string MergeLogic
		{
			get
			{
				return "Union";
			}
		}

		// Token: 0x06003E14 RID: 15892 RVA: 0x000DECB0 File Offset: 0x000DCEB0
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
			PermissionSet permissionSet = null;
			if (base.PolicyStatement == null)
			{
				permissionSet = new PermissionSet(PermissionState.None);
			}
			else
			{
				permissionSet = base.PolicyStatement.PermissionSet.Copy();
			}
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
			PolicyStatement policyStatement2;
			if (base.PolicyStatement != null)
			{
				policyStatement2 = base.PolicyStatement.Copy();
			}
			else
			{
				policyStatement2 = PolicyStatement.Empty();
			}
			policyStatement2.PermissionSet = permissionSet;
			return policyStatement2;
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x000DED94 File Offset: 0x000DCF94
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
			FileCodeGroup fileCodeGroup = new FileCodeGroup(base.MembershipCondition, this.m_access);
			foreach (object obj in base.Children)
			{
				CodeGroup codeGroup = ((CodeGroup)obj).ResolveMatchingCodeGroups(evidence);
				if (codeGroup != null)
				{
					fileCodeGroup.AddChild(codeGroup);
				}
			}
			return fileCodeGroup;
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string AttributeString
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06003E17 RID: 15895 RVA: 0x000DEE28 File Offset: 0x000DD028
		public override string PermissionSetName
		{
			get
			{
				return "Same directory FileIO - " + this.m_access.ToString();
			}
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x000DEE45 File Offset: 0x000DD045
		public override bool Equals(object o)
		{
			return o is FileCodeGroup && this.m_access == ((FileCodeGroup)o).m_access && base.Equals((CodeGroup)o, false);
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x000DEE73 File Offset: 0x000DD073
		public override int GetHashCode()
		{
			return this.m_access.GetHashCode();
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x000DEE88 File Offset: 0x000DD088
		protected override void ParseXml(SecurityElement e, PolicyLevel level)
		{
			string text = e.Attribute("Access");
			if (text != null)
			{
				this.m_access = (FileIOPermissionAccess)Enum.Parse(typeof(FileIOPermissionAccess), text, true);
				return;
			}
			this.m_access = FileIOPermissionAccess.NoAccess;
		}

		// Token: 0x06003E1B RID: 15899 RVA: 0x000DEEC8 File Offset: 0x000DD0C8
		protected override void CreateXml(SecurityElement element, PolicyLevel level)
		{
			element.AddAttribute("Access", this.m_access.ToString());
		}

		// Token: 0x04001FDB RID: 8155
		private FileIOPermissionAccess m_access;
	}
}
