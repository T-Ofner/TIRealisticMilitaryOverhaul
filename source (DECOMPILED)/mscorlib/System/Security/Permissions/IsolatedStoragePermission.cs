using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200059A RID: 1434
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, ControlEvidence = true, ControlPolicy = true)]
	[Serializable]
	public abstract class IsolatedStoragePermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x06003FF2 RID: 16370 RVA: 0x000E4728 File Offset: 0x000E2928
		protected IsolatedStoragePermission(PermissionState state)
		{
			if (CodeAccessPermission.CheckPermissionState(state, true) == PermissionState.Unrestricted)
			{
				this.UsageAllowed = IsolatedStorageContainment.UnrestrictedIsolatedStorage;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06003FF3 RID: 16371 RVA: 0x000E4745 File Offset: 0x000E2945
		// (set) Token: 0x06003FF4 RID: 16372 RVA: 0x000E474D File Offset: 0x000E294D
		public long UserQuota
		{
			get
			{
				return this.m_userQuota;
			}
			set
			{
				this.m_userQuota = value;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06003FF5 RID: 16373 RVA: 0x000E4756 File Offset: 0x000E2956
		// (set) Token: 0x06003FF6 RID: 16374 RVA: 0x000E4760 File Offset: 0x000E2960
		public IsolatedStorageContainment UsageAllowed
		{
			get
			{
				return this.m_allowed;
			}
			set
			{
				if (!Enum.IsDefined(typeof(IsolatedStorageContainment), value))
				{
					throw new ArgumentException(string.Format(Locale.GetText("Invalid enum {0}"), value), "IsolatedStorageContainment");
				}
				this.m_allowed = value;
				if (this.m_allowed == IsolatedStorageContainment.UnrestrictedIsolatedStorage)
				{
					this.m_userQuota = long.MaxValue;
					this.m_machineQuota = long.MaxValue;
					this.m_expirationDays = long.MaxValue;
					this.m_permanentData = true;
				}
			}
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x000E47EC File Offset: 0x000E29EC
		public bool IsUnrestricted()
		{
			return IsolatedStorageContainment.UnrestrictedIsolatedStorage == this.m_allowed;
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x000E47FC File Offset: 0x000E29FC
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = base.Element(1);
			if (this.m_allowed == IsolatedStorageContainment.UnrestrictedIsolatedStorage)
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			else
			{
				securityElement.AddAttribute("Allowed", this.m_allowed.ToString());
				if (this.m_userQuota > 0L)
				{
					securityElement.AddAttribute("UserQuota", this.m_userQuota.ToString());
				}
			}
			return securityElement;
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x000E4870 File Offset: 0x000E2A70
		public override void FromXml(SecurityElement esd)
		{
			CodeAccessPermission.CheckSecurityElement(esd, "esd", 1, 1);
			this.m_userQuota = 0L;
			this.m_machineQuota = 0L;
			this.m_expirationDays = 0L;
			this.m_permanentData = false;
			this.m_allowed = IsolatedStorageContainment.None;
			if (CodeAccessPermission.IsUnrestricted(esd))
			{
				this.UsageAllowed = IsolatedStorageContainment.UnrestrictedIsolatedStorage;
				return;
			}
			string text = esd.Attribute("Allowed");
			if (text != null)
			{
				this.UsageAllowed = (IsolatedStorageContainment)Enum.Parse(typeof(IsolatedStorageContainment), text);
			}
			text = esd.Attribute("UserQuota");
			if (text != null)
			{
				this.m_userQuota = long.Parse(text, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06003FFA RID: 16378 RVA: 0x000E490F File Offset: 0x000E2B0F
		internal bool IsEmpty()
		{
			return this.m_userQuota == 0L && this.m_allowed == IsolatedStorageContainment.None;
		}

		// Token: 0x04002076 RID: 8310
		private const int version = 1;

		// Token: 0x04002077 RID: 8311
		internal long m_userQuota;

		// Token: 0x04002078 RID: 8312
		internal long m_machineQuota;

		// Token: 0x04002079 RID: 8313
		internal long m_expirationDays;

		// Token: 0x0400207A RID: 8314
		internal bool m_permanentData;

		// Token: 0x0400207B RID: 8315
		internal IsolatedStorageContainment m_allowed;
	}
}
