using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B1 RID: 433
public class TIMissionCondition_CanConstructFacility : TIMissionCondition
{
	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001C6AB File Offset: 0x0001A8AB
	public override List<string> feedback
	{
		get
		{
			return new List<string>
			{
				base.GetType().Name,
				"TIMissionCondition_CanConstructFacility1",
				"TIMissionCondition_CanConstructFacility2"
			};
		}
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0001C6DC File Offset: 0x0001A8DC
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TIRegionState ref_region = possibleTarget.ref_region;
		if (ref_region.hasAlienFacility)
		{
			return "TIMissionCondition_CanConstructFacility";
		}
		TIFactionState totalOwningFaction = ref_region.nation.TotalOwningFaction;
		if (totalOwningFaction == null || !totalOwningFaction.permanentAlly(GameStateManager.AlienFaction()) || ref_region.abductions < TemplateManager.global.minAbductionsinRegionForFacility || ref_region.OccupiedOrOccupationUnderway())
		{
			return "TIMissionCondition_CanConstructFacility2";
		}
		if (councilor.faction.IsAlienFaction || TIEffectsState.CheckForAnyEffectInContext(Context.AlienRelationsEstablished, councilor.faction))
		{
			return "_Pass";
		}
		return "TIMissionCondition_CanConstructFacility1";
	}
}
