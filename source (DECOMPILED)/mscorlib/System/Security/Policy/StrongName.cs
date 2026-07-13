using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x0200057C RID: 1404
	[ComVisible(true)]
	[Serializable]
	public sealed class StrongName : EvidenceBase, IIdentityPermissionFactory, IBuiltInEvidence
	{
		// Token: 0x06003EE9 RID: 16105 RVA: 0x000E194C File Offset: 0x000DFB4C
		public StrongName(StrongNamePublicKeyBlob blob, string name, Version version)
		{
			if (blob == null)
			{
				throw new ArgumentNullException("blob");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(Locale.GetText("Empty"), "name");
			}
			this.publickey = blob;
			this.name = name;
			this.version = version;
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x000E19C1 File Offset: 0x000DFBC1
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06003EEB RID: 16107 RVA: 0x000E19C9 File Offset: 0x000DFBC9
		public StrongNamePublicKeyBlob PublicKey
		{
			get
			{
				return this.publickey;
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x000E19D1 File Offset: 0x000DFBD1
		public Version Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x000E19D9 File Offset: 0x000DFBD9
		public object Copy()
		{
			return new StrongName(this.publickey, this.name, this.version);
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x000E19F2 File Offset: 0x000DFBF2
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new StrongNameIdentityPermission(this.publickey, this.name, this.version);
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x000E1A0C File Offset: 0x000DFC0C
		public override bool Equals(object o)
		{
			StrongName strongName = o as StrongName;
			return strongName != null && !(this.name != strongName.Name) && this.Version.Equals(strongName.Version) && this.PublicKey.Equals(strongName.PublicKey);
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x000E1A60 File Offset: 0x000DFC60
		public override int GetHashCode()
		{
			return this.publickey.GetHashCode();
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x000E1A70 File Offset: 0x000DFC70
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement(typeof(StrongName).Name);
			securityElement.AddAttribute("version", "1");
			securityElement.AddAttribute("Key", this.publickey.ToString());
			securityElement.AddAttribute("Name", this.name);
			securityElement.AddAttribute("Version", this.version.ToString());
			return securityElement.ToString();
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x000E1AE3 File Offset: 0x000DFCE3
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			return (verbose ? 5 : 1) + this.name.Length;
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return 0;
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			return 0;
		}

		// Token: 0x04002002 RID: 8194
		private StrongNamePublicKeyBlob publickey;

		// Token: 0x04002003 RID: 8195
		private string name;

		// Token: 0x04002004 RID: 8196
		private Version version;
	}
}
