using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Security.Policy
{
	// Token: 0x0200057D RID: 1405
	[ComVisible(true)]
	[Serializable]
	public sealed class StrongNameMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition
	{
		// Token: 0x06003EF5 RID: 16117 RVA: 0x000E1AF8 File Offset: 0x000DFCF8
		public StrongNameMembershipCondition(StrongNamePublicKeyBlob blob, string name, Version version)
		{
			if (blob == null)
			{
				throw new ArgumentNullException("blob");
			}
			this.blob = blob;
			this.name = name;
			if (version != null)
			{
				this.assemblyVersion = (Version)version.Clone();
			}
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x000E1B48 File Offset: 0x000DFD48
		internal StrongNameMembershipCondition(SecurityElement e)
		{
			this.FromXml(e);
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x000E1B5E File Offset: 0x000DFD5E
		internal StrongNameMembershipCondition()
		{
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x000E1B6D File Offset: 0x000DFD6D
		// (set) Token: 0x06003EF9 RID: 16121 RVA: 0x000E1B75 File Offset: 0x000DFD75
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x000E1B7E File Offset: 0x000DFD7E
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x000E1B86 File Offset: 0x000DFD86
		public Version Version
		{
			get
			{
				return this.assemblyVersion;
			}
			set
			{
				this.assemblyVersion = value;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x000E1B8F File Offset: 0x000DFD8F
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x000E1B97 File Offset: 0x000DFD97
		public StrongNamePublicKeyBlob PublicKey
		{
			get
			{
				return this.blob;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PublicKey");
				}
				this.blob = value;
			}
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x000E1BB0 File Offset: 0x000DFDB0
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				object obj = hostEnumerator.Current;
				StrongName strongName = obj as StrongName;
				if (strongName != null)
				{
					return strongName.PublicKey.Equals(this.blob) && (this.name == null || !(this.name != strongName.Name)) && (!(this.assemblyVersion != null) || this.assemblyVersion.Equals(strongName.Version));
				}
			}
			return false;
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x000E1C3A File Offset: 0x000DFE3A
		public IMembershipCondition Copy()
		{
			return new StrongNameMembershipCondition(this.blob, this.name, this.assemblyVersion);
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x000E1C54 File Offset: 0x000DFE54
		public override bool Equals(object o)
		{
			StrongNameMembershipCondition strongNameMembershipCondition = o as StrongNameMembershipCondition;
			if (strongNameMembershipCondition == null)
			{
				return false;
			}
			if (!strongNameMembershipCondition.PublicKey.Equals(this.PublicKey))
			{
				return false;
			}
			if (this.name != strongNameMembershipCondition.Name)
			{
				return false;
			}
			if (this.assemblyVersion != null)
			{
				return this.assemblyVersion.Equals(strongNameMembershipCondition.Version);
			}
			return strongNameMembershipCondition.Version == null;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x000E1CC3 File Offset: 0x000DFEC3
		public override int GetHashCode()
		{
			return this.blob.GetHashCode();
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x000E1CD0 File Offset: 0x000DFED0
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x000E1CDC File Offset: 0x000DFEDC
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
			this.blob = StrongNamePublicKeyBlob.FromString(e.Attribute("PublicKeyBlob"));
			this.name = e.Attribute("Name");
			string text = e.Attribute("AssemblyVersion");
			if (text == null)
			{
				this.assemblyVersion = null;
				return;
			}
			this.assemblyVersion = new Version(text);
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x000E1D4C File Offset: 0x000DFF4C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("StrongName - ");
			stringBuilder.Append(this.blob);
			if (this.name != null)
			{
				stringBuilder.AppendFormat(" name = {0}", this.name);
			}
			if (this.assemblyVersion != null)
			{
				stringBuilder.AppendFormat(" version = {0}", this.assemblyVersion);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x000E1DB1 File Offset: 0x000DFFB1
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x000E1DBC File Offset: 0x000DFFBC
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = MembershipConditionHelper.Element(typeof(StrongNameMembershipCondition), this.version);
			if (this.blob != null)
			{
				securityElement.AddAttribute("PublicKeyBlob", this.blob.ToString());
			}
			if (this.name != null)
			{
				securityElement.AddAttribute("Name", this.name);
			}
			if (this.assemblyVersion != null)
			{
				string text = this.assemblyVersion.ToString();
				if (text != "0.0")
				{
					securityElement.AddAttribute("AssemblyVersion", text);
				}
			}
			return securityElement;
		}

		// Token: 0x04002005 RID: 8197
		private readonly int version = 1;

		// Token: 0x04002006 RID: 8198
		private StrongNamePublicKeyBlob blob;

		// Token: 0x04002007 RID: 8199
		private string name;

		// Token: 0x04002008 RID: 8200
		private Version assemblyVersion;
	}
}
