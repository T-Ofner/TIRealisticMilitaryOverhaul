using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200025D RID: 605
public interface IMissionTarget
{
	// Token: 0x060007CF RID: 1999
	TIFactionState GetRelevantFaction(TIGameState target);

	// Token: 0x060007D0 RID: 2000
	IList<TIGameState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor);

	// Token: 0x060007D1 RID: 2001
	List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target);

	// Token: 0x060007D2 RID: 2002
	bool ValidTarget(List<string> results);

	// Token: 0x060007D3 RID: 2003
	IEnumerable<TIGameState> GetAllPotentialTargets(TIFactionState faction);
}
