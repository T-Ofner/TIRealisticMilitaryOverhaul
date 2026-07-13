using System;

// Token: 0x02000340 RID: 832
public class FoundPlatformOperation : FoundStationOperation
{
	// Token: 0x06000E78 RID: 3704 RVA: 0x000488F2 File Offset: 0x00046AF2
	public override int SortOrder()
	{
		return 6;
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x000488F5 File Offset: 0x00046AF5
	public override int GetTier()
	{
		return 1;
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x000488F8 File Offset: 0x00046AF8
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "PlatformCore";
		}
		return "AlienPlatformCore";
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x00048908 File Offset: 0x00046B08
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundTier1Station;
	}
}
