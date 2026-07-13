using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F2 RID: 498
public class TIMissionModifier_TraitModifier : TIMissionModifier
{
	// Token: 0x060006CF RID: 1743 RVA: 0x00021888 File Offset: 0x0001FA88
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (this.attacking)
		{
			return (float)this.trait.ApplyTraitStatValue(this.attribute, attackingCouncilor, attackingCouncilor.faction, WhichStatModifier.ConditionalOnly, true, target);
		}
		if (target != null && target.isCouncilorState)
		{
			return (float)this.trait.ApplyTraitStatValue(this.attribute, target.ref_councilor, attackingCouncilor.faction, WhichStatModifier.ConditionalOnly, true, target);
		}
		return 0f;
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x060006D0 RID: 1744 RVA: 0x000218EC File Offset: 0x0001FAEC
	public override string displayName
	{
		get
		{
			return this.trait.displayName;
		}
	}

	// Token: 0x04000602 RID: 1538
	public TITraitTemplate trait;

	// Token: 0x04000603 RID: 1539
	public CouncilorAttribute attribute;

	// Token: 0x04000604 RID: 1540
	public bool attacking;
}
