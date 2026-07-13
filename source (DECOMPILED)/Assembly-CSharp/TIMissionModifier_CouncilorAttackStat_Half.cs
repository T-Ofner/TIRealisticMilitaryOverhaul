using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001FA RID: 506
public class TIMissionModifier_CouncilorAttackStat_Half : TIMissionModifier_CouncilorAttackStat
{
	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00021A84 File Offset: 0x0001FC84
	public override float multiplier
	{
		get
		{
			return 0.5f;
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00021A8B File Offset: 0x0001FC8B
	public override string displayName
	{
		get
		{
			return Loc.T("TIMissionModifier_ScaledStat", new object[] { TIUtilities.GetAttributeString(this.attackerAttribute) });
		}
	}
}
