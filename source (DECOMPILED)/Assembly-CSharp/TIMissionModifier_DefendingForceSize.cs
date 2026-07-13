using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000237 RID: 567
public class TIMissionModifier_DefendingForceSize : TIMissionModifier
{
	// Token: 0x06000771 RID: 1905 RVA: 0x000237B4 File Offset: 0x000219B4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isHabState)
		{
			TIHabState ref_hab = target.ref_hab;
			TIFactionState ref_faction = target.ref_faction;
			num = ref_hab.AssaultCombatValue(true);
			foreach (TISpaceFleetState tispaceFleetState in ref_hab.dockedFleets)
			{
				if (tispaceFleetState.faction == ref_faction)
				{
					num += tispaceFleetState.AssaultCombatValue(true);
				}
			}
			if (attackingCouncilor.ref_habSite != null && ref_hab.IsBase)
			{
				num += (float)ref_hab.ActiveCombatModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.tier);
			}
		}
		else
		{
			num += target.ref_ship.AssaultCombatValue(true);
		}
		return num;
	}
}
