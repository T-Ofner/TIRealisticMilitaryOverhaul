using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x0200055E RID: 1374
	[ComVisible(true)]
	[Serializable]
	public abstract class CodeGroup
	{
		// Token: 0x06003DBD RID: 15805 RVA: 0x000DDA92 File Offset: 0x000DBC92
		protected CodeGroup(IMembershipCondition membershipCondition, PolicyStatement policy)
		{
			if (membershipCondition == null)
			{
				throw new ArgumentNullException("membershipCondition");
			}
			if (policy != null)
			{
				this.m_policy = policy.Copy();
			}
			this.m_membershipCondition = membershipCondition.Copy();
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x000DDACE File Offset: 0x000DBCCE
		internal CodeGroup(SecurityElement e, PolicyLevel level)
		{
			this.FromXml(e, level);
		}

		// Token: 0x06003DBF RID: 15807
		public abstract CodeGroup Copy();

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06003DC0 RID: 15808
		public abstract string MergeLogic { get; }

		// Token: 0x06003DC1 RID: 15809
		public abstract PolicyStatement Resolve(Evidence evidence);

		// Token: 0x06003DC2 RID: 15810
		public abstract CodeGroup ResolveMatchingCodeGroups(Evidence evidence);

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06003DC3 RID: 15811 RVA: 0x000DDAE9 File Offset: 0x000DBCE9
		// (set) Token: 0x06003DC4 RID: 15812 RVA: 0x000DDAF1 File Offset: 0x000DBCF1
		public PolicyStatement PolicyStatement
		{
			get
			{
				return this.m_policy;
			}
			set
			{
				this.m_policy = value;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06003DC5 RID: 15813 RVA: 0x000DDAFA File Offset: 0x000DBCFA
		// (set) Token: 0x06003DC6 RID: 15814 RVA: 0x000DDB02 File Offset: 0x000DBD02
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06003DC7 RID: 15815 RVA: 0x000DDB0B File Offset: 0x000DBD0B
		// (set) Token: 0x06003DC8 RID: 15816 RVA: 0x000DDB13 File Offset: 0x000DBD13
		public IMembershipCondition MembershipCondition
		{
			get
			{
				return this.m_membershipCondition;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException("value");
				}
				this.m_membershipCondition = value;
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06003DC9 RID: 15817 RVA: 0x000DDB2A File Offset: 0x000DBD2A
		// (set) Token: 0x06003DCA RID: 15818 RVA: 0x000DDB32 File Offset: 0x000DBD32
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06003DCB RID: 15819 RVA: 0x000DDB3B File Offset: 0x000DBD3B
		// (set) Token: 0x06003DCC RID: 15820 RVA: 0x000DDB43 File Offset: 0x000DBD43
		public IList Children
		{
			get
			{
				return this.m_children;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_children = new ArrayList(value);
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06003DCD RID: 15821 RVA: 0x000DDB5F File Offset: 0x000DBD5F
		public virtual string AttributeString
		{
			get
			{
				if (this.m_policy != null)
				{
					return this.m_policy.AttributeString;
				}
				return null;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x000DDB76 File Offset: 0x000DBD76
		public virtual string PermissionSetName
		{
			get
			{
				if (this.m_policy == null)
				{
					return null;
				}
				if (this.m_policy.PermissionSet is NamedPermissionSet)
				{
					return ((NamedPermissionSet)this.m_policy.PermissionSet).Name;
				}
				return null;
			}
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x000DDBAB File Offset: 0x000DBDAB
		public void AddChild(CodeGroup group)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.m_children.Add(group.Copy());
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x000DDBD0 File Offset: 0x000DBDD0
		public override bool Equals(object o)
		{
			CodeGroup codeGroup = o as CodeGroup;
			return codeGroup != null && this.Equals(codeGroup, false);
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x000DDBF4 File Offset: 0x000DBDF4
		public bool Equals(CodeGroup cg, bool compareChildren)
		{
			if (cg.Name != this.Name)
			{
				return false;
			}
			if (cg.Description != this.Description)
			{
				return false;
			}
			if (!cg.MembershipCondition.Equals(this.m_membershipCondition))
			{
				return false;
			}
			if (compareChildren)
			{
				int count = cg.Children.Count;
				if (this.Children.Count != count)
				{
					return false;
				}
				for (int i = 0; i < count; i++)
				{
					if (!((CodeGroup)this.Children[i]).Equals((CodeGroup)cg.Children[i], false))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x000DDC98 File Offset: 0x000DBE98
		public void RemoveChild(CodeGroup group)
		{
			if (group != null)
			{
				this.m_children.Remove(group);
			}
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x000DDCAC File Offset: 0x000DBEAC
		public override int GetHashCode()
		{
			int num = this.m_membershipCondition.GetHashCode();
			if (this.m_policy != null)
			{
				num += this.m_policy.GetHashCode();
			}
			return num;
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x000DDCDC File Offset: 0x000DBEDC
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003DD5 RID: 15829 RVA: 0x000DDCE8 File Offset: 0x000DBEE8
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			string text = e.Attribute("PermissionSetName");
			PermissionSet permissionSet;
			if (text != null && level != null)
			{
				permissionSet = level.GetNamedPermissionSet(text);
			}
			else
			{
				SecurityElement securityElement = e.SearchForChildByTag("PermissionSet");
				if (securityElement != null)
				{
					permissionSet = (PermissionSet)Activator.CreateInstance(Type.GetType(securityElement.Attribute("class")), true);
					permissionSet.FromXml(securityElement);
				}
				else
				{
					permissionSet = new PermissionSet(new PermissionSet(PermissionState.None));
				}
			}
			this.m_policy = new PolicyStatement(permissionSet);
			this.m_children.Clear();
			if (e.Children != null && e.Children.Count > 0)
			{
				foreach (object obj in e.Children)
				{
					SecurityElement securityElement2 = (SecurityElement)obj;
					if (securityElement2.Tag == "CodeGroup")
					{
						this.AddChild(CodeGroup.CreateFromXml(securityElement2, level));
					}
				}
			}
			this.m_membershipCondition = null;
			SecurityElement securityElement3 = e.SearchForChildByTag("IMembershipCondition");
			if (securityElement3 != null)
			{
				string text2 = securityElement3.Attribute("class");
				Type type = Type.GetType(text2);
				if (type == null)
				{
					type = Type.GetType("System.Security.Policy." + text2);
				}
				this.m_membershipCondition = (IMembershipCondition)Activator.CreateInstance(type, true);
				this.m_membershipCondition.FromXml(securityElement3, level);
			}
			this.m_name = e.Attribute("Name");
			this.m_description = e.Attribute("Description");
			this.ParseXml(e, level);
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void ParseXml(SecurityElement e, PolicyLevel level)
		{
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x000DDE90 File Offset: 0x000DC090
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x000DDE9C File Offset: 0x000DC09C
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = new SecurityElement("CodeGroup");
			securityElement.AddAttribute("class", base.GetType().AssemblyQualifiedName);
			securityElement.AddAttribute("version", "1");
			if (this.Name != null)
			{
				securityElement.AddAttribute("Name", this.Name);
			}
			if (this.Description != null)
			{
				securityElement.AddAttribute("Description", this.Description);
			}
			if (this.MembershipCondition != null)
			{
				securityElement.AddChild(this.MembershipCondition.ToXml());
			}
			if (this.PolicyStatement != null && this.PolicyStatement.PermissionSet != null)
			{
				securityElement.AddChild(this.PolicyStatement.PermissionSet.ToXml());
			}
			foreach (object obj in this.Children)
			{
				CodeGroup codeGroup = (CodeGroup)obj;
				securityElement.AddChild(codeGroup.ToXml());
			}
			this.CreateXml(securityElement, level);
			return securityElement;
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void CreateXml(SecurityElement element, PolicyLevel level)
		{
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x000DDFAC File Offset: 0x000DC1AC
		internal static CodeGroup CreateFromXml(SecurityElement se, PolicyLevel level)
		{
			string text = se.Attribute("class");
			string text2 = text;
			int num = text2.IndexOf(",");
			if (num > 0)
			{
				text2 = text2.Substring(0, num);
			}
			num = text2.LastIndexOf(".");
			if (num > 0)
			{
				text2 = text2.Substring(num + 1);
			}
			if (text2 == "FileCodeGroup")
			{
				return new FileCodeGroup(se, level);
			}
			if (text2 == "FirstMatchCodeGroup")
			{
				return new FirstMatchCodeGroup(se, level);
			}
			if (text2 == "NetCodeGroup")
			{
				return new NetCodeGroup(se, level);
			}
			if (!(text2 == "UnionCodeGroup"))
			{
				CodeGroup codeGroup = (CodeGroup)Activator.CreateInstance(Type.GetType(text), true);
				codeGroup.FromXml(se, level);
				return codeGroup;
			}
			return new UnionCodeGroup(se, level);
		}

		// Token: 0x04001FAF RID: 8111
		private PolicyStatement m_policy;

		// Token: 0x04001FB0 RID: 8112
		private IMembershipCondition m_membershipCondition;

		// Token: 0x04001FB1 RID: 8113
		private string m_description;

		// Token: 0x04001FB2 RID: 8114
		private string m_name;

		// Token: 0x04001FB3 RID: 8115
		private ArrayList m_children = new ArrayList();
	}
}
