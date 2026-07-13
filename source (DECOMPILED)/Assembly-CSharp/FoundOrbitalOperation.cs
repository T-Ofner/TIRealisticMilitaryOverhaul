using System;

// Token: 0x02000342 RID: 834
public class FoundOrbitalOperation : FoundStationOperation
{
	// Token: 0x06000E82 RID: 3714 RVA: 0x00048939 File Offset: 0x00046B39
	public override int SortOrder()
	{
		return 8;
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x0004893C File Offset: 0x00046B3C
	public override int GetTier()
	{
		return 2;
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0004893F File Offset: 0x00046B3F
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "OrbitalCore";
		}
		return "AlienOrbitalCore";
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0004894F File Offset: 0x00046B4F
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundTier2Station;
	}
}
