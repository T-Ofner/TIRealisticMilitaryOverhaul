using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B0 RID: 432
public class TIMissionCondition_MinimumGlobalAbductions_LowerValue : TIMissionCondition
{
	// Token: 0x06000632 RID: 1586 RVA: 0x0001C664 File Offset: 0x0001A864
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TIFactionState faction = councilor.faction;
		if (!faction.IsAlienFaction || faction.abductions >= TemplateManager.global.globalAbductionsThreshhold_Lower)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
