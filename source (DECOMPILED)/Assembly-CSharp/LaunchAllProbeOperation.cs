using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200033D RID: 829
public class LaunchAllProbeOperation : LaunchMultipleProbesOperation
{
	// Token: 0x06000E60 RID: 3680 RVA: 0x000482F7 File Offset: 0x000464F7
	public override int SortOrder()
	{
		return 0;
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x000482FC File Offset: 0x000464FC
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return (from x in (from x in GameStateManager.AllSpaceBodies().ToList<TISpaceBodyState>()
				where actorState.ref_faction.CanProspectWithProbe(x, false)
				select x).ToList<TISpaceBodyState>()
			select x.ref_gameState).ToList<TIGameState>();
	}
}
