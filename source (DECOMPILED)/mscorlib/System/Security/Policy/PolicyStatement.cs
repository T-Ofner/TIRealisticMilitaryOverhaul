using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000576 RID: 1398
	[ComVisible(true)]
	[Serializable]
	public sealed class PolicyStatement : ISecurityEncodable, ISecurityPolicyEncodable
	{
		// Token: 0x06003EA9 RID: 16041 RVA: 0x000E1008 File Offset: 0x000DF208
		public PolicyStatement(PermissionSet permSet)
			: this(permSet, PolicyStatementAttribute.Nothing)
		{
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x000E1012 File Offset: 0x000DF212
		public PolicyStatement(PermissionSet permSet, PolicyStatementAttribute attributes)
		{
			if (permSet != null)
			{
				this.perms = permSet.Copy();
				this.perms.SetReadOnly(true);
			}
			this.attrs = attributes;
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x000E103C File Offset: 0x000DF23C
		// (set) Token: 0x06003EAC RID: 16044 RVA: 0x000E1064 File Offset: 0x000DF264
		public PermissionSet PermissionSet
		{
			get
			{
				if (this.perms == null)
				{
					this.perms = new PermissionSet(PermissionState.None);
					this.perms.SetReadOnly(true);
				}
				return this.perms;
			}
			set
			{
				this.perms = value;
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x000E106D File Offset: 0x000DF26D
		// (set) Token: 0x06003EAE RID: 16046 RVA: 0x000E1075 File Offset: 0x000DF275
		public PolicyStatementAttribute Attributes
		{
			get
			{
				return this.attrs;
			}
			set
			{
				if (value <= PolicyStatementAttribute.All)
				{
					this.attrs = value;
					return;
				}
				throw new ArgumentException(string.Format(Locale.GetText("Invalid value for {0}."), "PolicyStatementAttribute"));
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x000E109C File Offset: 0x000DF29C
		public string AttributeString
		{
			get
			{
				switch (this.attrs)
				{
				case PolicyStatementAttribute.Exclusive:
					return "Exclusive";
				case PolicyStatementAttribute.LevelFinal:
					return "LevelFinal";
				case PolicyStatementAttribute.All:
					return "Exclusive LevelFinal";
				default:
					return string.Empty;
				}
			}
		}

		// Token: 0x06003EB0 RID: 16048 RVA: 0x000E10DD File Offset: 0x000DF2DD
		public PolicyStatement Copy()
		{
			return new PolicyStatement(this.perms, this.attrs);
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x000E10F0 File Offset: 0x000DF2F0
		public void FromXml(SecurityElement et)
		{
			this.FromXml(et, null);
		}

		// Token: 0x06003EB2 RID: 16050 RVA: 0x000E10FC File Offset: 0x000DF2FC
		[SecuritySafeCritical]
		public void FromXml(SecurityElement et, PolicyLevel level)
		{
			if (et == null)
			{
				throw new ArgumentNullException("et");
			}
			if (et.Tag != "PolicyStatement")
			{
				throw new ArgumentException(Locale.GetText("Invalid tag."));
			}
			string text = et.Attribute("Attributes");
			if (text != null)
			{
				this.attrs = (PolicyStatementAttribute)Enum.Parse(typeof(PolicyStatementAttribute), text);
			}
			SecurityElement securityElement = et.SearchForChildByTag("PermissionSet");
			this.PermissionSet.FromXml(securityElement);
		}

		// Token: 0x06003EB3 RID: 16051 RVA: 0x000E117B File Offset: 0x000DF37B
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x000E1184 File Offset: 0x000DF384
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = new SecurityElement("PolicyStatement");
			securityElement.AddAttribute("version", "1");
			if (this.attrs != PolicyStatementAttribute.Nothing)
			{
				securityElement.AddAttribute("Attributes", this.attrs.ToString());
			}
			securityElement.AddChild(this.PermissionSet.ToXml());
			return securityElement;
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x000E11E4 File Offset: 0x000DF3E4
		[ComVisible(false)]
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			PolicyStatement policyStatement = obj as PolicyStatement;
			return policyStatement != null && this.PermissionSet.Equals(obj) && this.attrs == policyStatement.attrs;
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x000E1220 File Offset: 0x000DF420
		[ComVisible(false)]
		public override int GetHashCode()
		{
			return this.PermissionSet.GetHashCode() ^ (int)this.attrs;
		}

		// Token: 0x06003EB7 RID: 16055 RVA: 0x000DD5D4 File Offset: 0x000DB7D4
		internal static PolicyStatement Empty()
		{
			return new PolicyStatement(new PermissionSet(PermissionState.None));
		}

		// Token: 0x04001FF5 RID: 8181
		private PermissionSet perms;

		// Token: 0x04001FF6 RID: 8182
		private PolicyStatementAttribute attrs;
	}
}
