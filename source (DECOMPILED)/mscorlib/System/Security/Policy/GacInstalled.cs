using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000567 RID: 1383
	[ComVisible(true)]
	[Serializable]
	public sealed class GacInstalled : EvidenceBase, IIdentityPermissionFactory, IBuiltInEvidence
	{
		// Token: 0x06003E24 RID: 15908 RVA: 0x000DF0A7 File Offset: 0x000DD2A7
		public object Copy()
		{
			return new GacInstalled();
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x000DF0AE File Offset: 0x000DD2AE
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new GacIdentityPermission();
		}

		// Token: 0x06003E26 RID: 15910 RVA: 0x000DF0B5 File Offset: 0x000DD2B5
		public override bool Equals(object o)
		{
			return o != null && o is GacInstalled;
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x000DF0C5 File Offset: 0x000DD2C5
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement(base.GetType().FullName);
			securityElement.AddAttribute("version", "1");
			return securityElement.ToString();
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x00003B29 File Offset: 0x00001D29
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			return 1;
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x0006F4ED File Offset: 0x0006D6ED
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return position;
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x000DF0EC File Offset: 0x000DD2EC
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			buffer[position] = '\t';
			return position + 1;
		}
	}
}
