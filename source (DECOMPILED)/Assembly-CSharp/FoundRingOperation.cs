using System;

// Token: 0x02000343 RID: 835
public class FoundRingOperation : FoundStationOperation
{
	// Token: 0x06000E87 RID: 3719 RVA: 0x0004895E File Offset: 0x00046B5E
	public override int SortOrder()
	{
		return 9;
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x00048962 File Offset: 0x00046B62
	public override int GetTier()
	{
		return 3;
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x00048965 File Offset: 0x00046B65
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "RingCore";
		}
		return "AlienRingCore";
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x00048975 File Offset: 0x00046B75
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundTier3Station;
	}
}
