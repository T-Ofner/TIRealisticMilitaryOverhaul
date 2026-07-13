using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000196 RID: 406
public class TIMissionCondition_TargetableOrg : TIMissionCondition
{
	// Token: 0x060005FA RID: 1530 RVA: 0x0001BC5C File Offset: 0x00019E5C
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isOrgState)
		{
			if (possibleTarget.ref_org.hasFactionbutNoCouncilor && councilor.faction != possibleTarget.ref_org.factionOrbit && councilor.faction.GetViewofFaction(possibleTarget.ref_org.factionOrbit).knownUnassignedOrgsPool.Contains(possibleTarget.ref_org))
			{
				return "_Pass";
			}
			if (councilor.faction.GetViewofCouncilor(possibleTarget.ref_councilor).orgs.Contains(possibleTarget.ref_org))
			{
				return "_Pass";
			}
		}
		return base.GetType().Name;
	}
}
