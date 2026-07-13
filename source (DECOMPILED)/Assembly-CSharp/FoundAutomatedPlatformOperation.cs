using System;

// Token: 0x02000341 RID: 833
public class FoundAutomatedPlatformOperation : FoundStationOperation
{
	// Token: 0x06000E7D RID: 3709 RVA: 0x00048914 File Offset: 0x00046B14
	public override int SortOrder()
	{
		return 7;
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x00048917 File Offset: 0x00046B17
	public override int GetTier()
	{
		return -1;
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x0004891A File Offset: 0x00046B1A
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "AutomatedPlatformCore";
		}
		return "";
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x0004892A File Offset: 0x00046B2A
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundAutomatedT1Station;
	}
}
