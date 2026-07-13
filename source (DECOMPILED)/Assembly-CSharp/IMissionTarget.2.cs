using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200025E RID: 606
public interface IMissionTarget<T> : IMissionTarget where T : TIGameState
{
	// Token: 0x060007D4 RID: 2004
	IList<T> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor);

	// Token: 0x060007D5 RID: 2005
	IEnumerable<T> GetAllPotentialTargets(TIFactionState faction);
}
