using System;

// Token: 0x02000348 RID: 840
public class FoundColonyOperation : FoundBaseOperation
{
	// Token: 0x06000EA1 RID: 3745 RVA: 0x00048B07 File Offset: 0x00046D07
	public override int SortOrder()
	{
		return 13;
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x00048B0B File Offset: 0x00046D0B
	public override int GetTier()
	{
		return 3;
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x00048B0E File Offset: 0x00046D0E
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "ColonyCore";
		}
		return "AlienColonyCore";
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x00048B1E File Offset: 0x00046D1E
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundTier3Base;
	}
}
