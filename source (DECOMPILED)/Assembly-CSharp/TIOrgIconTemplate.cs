using System;
using System.Collections.Generic;

// Token: 0x0200028C RID: 652
public class TIOrgIconTemplate : TIDataTemplate
{
	// Token: 0x060008F3 RID: 2291 RVA: 0x0002A774 File Offset: 0x00028974
	public override bool IsValid(out string error)
	{
		if (this.primaryOrgType == OrgType.Any)
		{
			error = "Primary org type not set for " + base.dataName;
			return false;
		}
		error = string.Empty;
		return true;
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x0002A79C File Offset: 0x0002899C
	public bool ValidIconForOrg(string orgName, OrgType orgType, int tier)
	{
		return tier >= this.minTier && tier <= this.maxTier && (string.IsNullOrEmpty(this.firstLetters) || orgName.StartsWith(this.firstLetters)) && (this.primaryOrgType == orgType || this.allowedOrgTypes.Contains(orgType));
	}

	// Token: 0x04000653 RID: 1619
	public string path;

	// Token: 0x04000654 RID: 1620
	public string firstLetters;

	// Token: 0x04000655 RID: 1621
	public OrgType primaryOrgType;

	// Token: 0x04000656 RID: 1622
	public List<OrgType> allowedOrgTypes = new List<OrgType>();

	// Token: 0x04000657 RID: 1623
	public int minTier;

	// Token: 0x04000658 RID: 1624
	public int maxTier;
}
