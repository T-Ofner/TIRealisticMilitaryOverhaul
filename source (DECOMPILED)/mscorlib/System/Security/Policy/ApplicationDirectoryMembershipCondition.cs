using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Mono.Security;

namespace System.Security.Policy
{
	// Token: 0x02000556 RID: 1366
	[ComVisible(true)]
	[Serializable]
	public sealed class ApplicationDirectoryMembershipCondition : IConstantMembershipCondition, IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable
	{
		// Token: 0x06003D75 RID: 15733 RVA: 0x000DD014 File Offset: 0x000DB214
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			string codeBase = Assembly.GetCallingAssembly().CodeBase;
			Uri uri = new Uri(codeBase);
			Url url = new Url(codeBase);
			bool flag = false;
			bool flag2 = false;
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				object obj = hostEnumerator.Current;
				if (!flag && obj is ApplicationDirectory)
				{
					string directory = (obj as ApplicationDirectory).Directory;
					flag = string.Compare(directory, 0, uri.ToString(), 0, directory.Length, true, CultureInfo.InvariantCulture) == 0;
				}
				else if (!flag2 && obj is Url)
				{
					flag2 = url.Equals(obj);
				}
				if (flag && flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x000DD0B6 File Offset: 0x000DB2B6
		public IMembershipCondition Copy()
		{
			return new ApplicationDirectoryMembershipCondition();
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x000DD0BD File Offset: 0x000DB2BD
		public override bool Equals(object o)
		{
			return o is ApplicationDirectoryMembershipCondition;
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x000DD0C8 File Offset: 0x000DB2C8
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x000DD0D2 File Offset: 0x000DB2D2
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x000DD0EC File Offset: 0x000DB2EC
		public override int GetHashCode()
		{
			return typeof(ApplicationDirectoryMembershipCondition).GetHashCode();
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x000DD0FD File Offset: 0x000DB2FD
		public override string ToString()
		{
			return "ApplicationDirectory";
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x000DD104 File Offset: 0x000DB304
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x000DD10D File Offset: 0x000DB30D
		public SecurityElement ToXml(PolicyLevel level)
		{
			return MembershipConditionHelper.Element(typeof(ApplicationDirectoryMembershipCondition), this.version);
		}

		// Token: 0x04001F97 RID: 8087
		private readonly int version = 1;
	}
}
