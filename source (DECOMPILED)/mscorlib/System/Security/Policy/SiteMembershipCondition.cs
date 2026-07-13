using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200057B RID: 1403
	[ComVisible(true)]
	[Serializable]
	public sealed class SiteMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition
	{
		// Token: 0x06003EDC RID: 16092 RVA: 0x000E176F File Offset: 0x000DF96F
		internal SiteMembershipCondition()
		{
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x000E177E File Offset: 0x000DF97E
		public SiteMembershipCondition(string site)
		{
			this.Site = site;
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x000E1794 File Offset: 0x000DF994
		// (set) Token: 0x06003EDF RID: 16095 RVA: 0x000E179C File Offset: 0x000DF99C
		public string Site
		{
			get
			{
				return this._site;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("site");
				}
				if (!global::System.Security.Policy.Site.IsValid(value))
				{
					throw new ArgumentException("invalid site");
				}
				this._site = value;
			}
		}

		// Token: 0x06003EE0 RID: 16096 RVA: 0x000E17C8 File Offset: 0x000DF9C8
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				if (hostEnumerator.Current is Site)
				{
					string[] array = this._site.Split(new char[] { '.' });
					string[] array2 = (hostEnumerator.Current as Site).origin_site.Split(new char[] { '.' });
					int i = array.Length - 1;
					int num = array2.Length - 1;
					while (i >= 0)
					{
						if (i == 0)
						{
							return string.Compare(array[0], "*", true, CultureInfo.InvariantCulture) == 0;
						}
						if (string.Compare(array[i], array2[num], true, CultureInfo.InvariantCulture) != 0)
						{
							return false;
						}
						i--;
						num--;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003EE1 RID: 16097 RVA: 0x000E1889 File Offset: 0x000DFA89
		public IMembershipCondition Copy()
		{
			return new SiteMembershipCondition(this._site);
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x000E1896 File Offset: 0x000DFA96
		public override bool Equals(object o)
		{
			return o != null && o is SiteMembershipCondition && new Site((o as SiteMembershipCondition)._site).Equals(new Site(this._site));
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x000E18C7 File Offset: 0x000DFAC7
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x000E18D1 File Offset: 0x000DFAD1
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
			this._site = e.Attribute("Site");
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x000E18FC File Offset: 0x000DFAFC
		public override int GetHashCode()
		{
			return this._site.GetHashCode();
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x000E1909 File Offset: 0x000DFB09
		public override string ToString()
		{
			return "Site - " + this._site;
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x000E191B File Offset: 0x000DFB1B
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x000E1924 File Offset: 0x000DFB24
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = MembershipConditionHelper.Element(typeof(SiteMembershipCondition), this.version);
			securityElement.AddAttribute("Site", this._site);
			return securityElement;
		}

		// Token: 0x04002000 RID: 8192
		private readonly int version = 1;

		// Token: 0x04002001 RID: 8193
		private string _site;
	}
}
