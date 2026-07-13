using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001AF RID: 431
public class TIMissionCondition_MinimumGlobalAbductions_HigherValue : TIMissionCondition
{
	// Token: 0x06000630 RID: 1584 RVA: 0x0001C610 File Offset: 0x0001A810
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TIFactionState faction = councilor.faction;
		if (!faction.IsAlienFaction || faction.abductions >= TemplateManager.global.globalAbductionsThreshhold_Higher || GameStateManager.AlienNation().extant)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
