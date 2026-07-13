using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000584 RID: 1412
	[ComVisible(true)]
	[Serializable]
	public sealed class ZoneMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IConstantMembershipCondition
	{
		// Token: 0x06003F41 RID: 16193 RVA: 0x000E26F1 File Offset: 0x000E08F1
		internal ZoneMembershipCondition()
		{
		}

		// Token: 0x06003F42 RID: 16194 RVA: 0x000E2700 File Offset: 0x000E0900
		public ZoneMembershipCondition(SecurityZone zone)
		{
			this.SecurityZone = zone;
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06003F43 RID: 16195 RVA: 0x000E2716 File Offset: 0x000E0916
		// (set) Token: 0x06003F44 RID: 16196 RVA: 0x000E2720 File Offset: 0x000E0920
		public SecurityZone SecurityZone
		{
			get
			{
				return this.zone;
			}
			set
			{
				if (!Enum.IsDefined(typeof(SecurityZone), value))
				{
					throw new ArgumentException(Locale.GetText("invalid zone"));
				}
				if (value == SecurityZone.NoZone)
				{
					throw new ArgumentException(Locale.GetText("NoZone isn't valid for membership condition"));
				}
				this.zone = value;
			}
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x000E2770 File Offset: 0x000E0970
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
				Zone zone = obj as Zone;
				if (zone != null && zone.SecurityZone == this.zone)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x000E27B3 File Offset: 0x000E09B3
		public IMembershipCondition Copy()
		{
			return new ZoneMembershipCondition(this.zone);
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x000E27C0 File Offset: 0x000E09C0
		public override bool Equals(object o)
		{
			ZoneMembershipCondition zoneMembershipCondition = o as ZoneMembershipCondition;
			return zoneMembershipCondition != null && zoneMembershipCondition.SecurityZone == this.zone;
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x000E27E7 File Offset: 0x000E09E7
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x000E27F4 File Offset: 0x000E09F4
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
			string text = e.Attribute("Zone");
			if (text != null)
			{
				this.zone = (SecurityZone)Enum.Parse(typeof(SecurityZone), text);
			}
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x000E2843 File Offset: 0x000E0A43
		public override int GetHashCode()
		{
			return this.zone.GetHashCode();
		}

		// Token: 0x06003F4B RID: 16203 RVA: 0x000E2856 File Offset: 0x000E0A56
		public override string ToString()
		{
			return "Zone - " + this.zone;
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x000E286D File Offset: 0x000E0A6D
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x000E2876 File Offset: 0x000E0A76
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = MembershipConditionHelper.Element(typeof(ZoneMembershipCondition), this.version);
			securityElement.AddAttribute("Zone", this.zone.ToString());
			return securityElement;
		}

		// Token: 0x04002018 RID: 8216
		private readonly int version = 1;

		// Token: 0x04002019 RID: 8217
		private SecurityZone zone;
	}
}
