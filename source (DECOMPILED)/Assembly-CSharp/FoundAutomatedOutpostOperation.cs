using System;

// Token: 0x02000346 RID: 838
public class FoundAutomatedOutpostOperation : FoundBaseOperation
{
	// Token: 0x06000E97 RID: 3735 RVA: 0x00048ABB File Offset: 0x00046CBB
	public override int SortOrder()
	{
		return 11;
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00048ABF File Offset: 0x00046CBF
	public override int GetTier()
	{
		return -1;
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x00048AC2 File Offset: 0x00046CC2
	public override string CoreModuleDataName(bool alien)
	{
		if (!alien)
		{
			return "AutomatedOutpostCore";
		}
		return "";
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x00048AD2 File Offset: 0x00046CD2
	public override Context GetRequiredConstructionTechEffectContext()
	{
		return Context.CanFoundAutomatedT1Base;
	}
}
