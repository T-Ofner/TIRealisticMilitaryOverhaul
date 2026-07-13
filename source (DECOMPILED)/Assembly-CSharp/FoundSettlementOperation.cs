using System;

// Token: 0x02000347 RID: 839
public class FoundSettlementOperation : FoundBaseOperation
{
	// Token: 0x06000E9C RID: 3740 RVA: 0x00048AE1 File Offset: 0x00046CE1
	public override int SortOrder()
	{
		return 12;
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00048AE5 File Offset: 0x00046CE5
	public override int GetTier()
	{
		return 2;
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x00048AE8 File Offset: 0x00046CE8
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "SettlementCore";
		}
		return "AlienSettlementCore";
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00048AF8 File Offset: 0x00046CF8
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundTier2Base;
	}
}
