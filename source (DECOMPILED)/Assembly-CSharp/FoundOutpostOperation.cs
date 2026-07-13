using System;

// Token: 0x02000345 RID: 837
public class FoundOutpostOperation : FoundBaseOperation
{
	// Token: 0x06000E92 RID: 3730 RVA: 0x00048A95 File Offset: 0x00046C95
	public override int SortOrder()
	{
		return 10;
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x00048A99 File Offset: 0x00046C99
	public override int GetTier()
	{
		return 1;
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00048A9C File Offset: 0x00046C9C
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "OutpostCore";
		}
		return "AlienOutpostCore";
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00048AAC File Offset: 0x00046CAC
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundTier1Base;
	}
}
