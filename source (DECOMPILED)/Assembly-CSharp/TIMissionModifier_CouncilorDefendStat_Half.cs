using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001FD RID: 509
public class TIMissionModifier_CouncilorDefendStat_Half : TIMissionModifier_CouncilorDefendStat
{
	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x060006ED RID: 1773 RVA: 0x00021B88 File Offset: 0x0001FD88
	public override float multiplier
	{
		get
		{
			return 0.5f;
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x060006EE RID: 1774 RVA: 0x00021B8F File Offset: 0x0001FD8F
	public override string displayName
	{
		get
		{
			return Loc.T("TIMissionModifier_ScaledStat", new object[] { TIUtilities.GetAttributeString(this.defenderAttribute) });
		}
	}
}
