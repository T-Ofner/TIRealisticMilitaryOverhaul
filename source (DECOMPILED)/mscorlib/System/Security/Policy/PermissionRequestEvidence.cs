using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000573 RID: 1395
	[ComVisible(true)]
	[Serializable]
	public sealed class PermissionRequestEvidence : EvidenceBase, IBuiltInEvidence
	{
		// Token: 0x06003E7A RID: 15994 RVA: 0x000DFD62 File Offset: 0x000DDF62
		public PermissionRequestEvidence(PermissionSet request, PermissionSet optional, PermissionSet denied)
		{
			if (request != null)
			{
				this.requested = new PermissionSet(request);
			}
			if (optional != null)
			{
				this.optional = new PermissionSet(optional);
			}
			if (denied != null)
			{
				this.denied = new PermissionSet(denied);
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06003E7B RID: 15995 RVA: 0x000DFD97 File Offset: 0x000DDF97
		public PermissionSet DeniedPermissions
		{
			get
			{
				return this.denied;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06003E7C RID: 15996 RVA: 0x000DFD9F File Offset: 0x000DDF9F
		public PermissionSet OptionalPermissions
		{
			get
			{
				return this.optional;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06003E7D RID: 15997 RVA: 0x000DFDA7 File Offset: 0x000DDFA7
		public PermissionSet RequestedPermissions
		{
			get
			{
				return this.requested;
			}
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x000DFDAF File Offset: 0x000DDFAF
		public PermissionRequestEvidence Copy()
		{
			return new PermissionRequestEvidence(this.requested, this.optional, this.denied);
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x000DFDC8 File Offset: 0x000DDFC8
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.PermissionRequestEvidence");
			securityElement.AddAttribute("version", "1");
			if (this.requested != null)
			{
				SecurityElement securityElement2 = new SecurityElement("Request");
				securityElement2.AddChild(this.requested.ToXml());
				securityElement.AddChild(securityElement2);
			}
			if (this.optional != null)
			{
				SecurityElement securityElement3 = new SecurityElement("Optional");
				securityElement3.AddChild(this.optional.ToXml());
				securityElement.AddChild(securityElement3);
			}
			if (this.denied != null)
			{
				SecurityElement securityElement4 = new SecurityElement("Denied");
				securityElement4.AddChild(this.denied.ToXml());
				securityElement.AddChild(securityElement4);
			}
			return securityElement.ToString();
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x000DFE78 File Offset: 0x000DE078
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			int num = (verbose ? 3 : 1);
			if (this.requested != null)
			{
				int num2 = this.requested.ToXml().ToString().Length + (verbose ? 5 : 0);
				num += num2;
			}
			if (this.optional != null)
			{
				int num3 = this.optional.ToXml().ToString().Length + (verbose ? 5 : 0);
				num += num3;
			}
			if (this.denied != null)
			{
				int num4 = this.denied.ToXml().ToString().Length + (verbose ? 5 : 0);
				num += num4;
			}
			return num;
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return 0;
		}

		// Token: 0x06003E82 RID: 16002 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			return 0;
		}

		// Token: 0x04001FEA RID: 8170
		private PermissionSet requested;

		// Token: 0x04001FEB RID: 8171
		private PermissionSet optional;

		// Token: 0x04001FEC RID: 8172
		private PermissionSet denied;
	}
}
