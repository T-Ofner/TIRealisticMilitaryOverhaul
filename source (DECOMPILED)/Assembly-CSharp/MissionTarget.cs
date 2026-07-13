using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200025F RID: 607
public abstract class MissionTarget<T> : IMissionTarget<T>, IMissionTarget where T : TIGameState
{
	// Token: 0x060007D6 RID: 2006
	public abstract TIFactionState GetRelevantFaction(TIGameState target);

	// Token: 0x060007D7 RID: 2007
	public abstract List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target);

	// Token: 0x060007D8 RID: 2008
	public abstract IEnumerable<T> GetAllPotentialTargets(TIFactionState faction);

	// Token: 0x060007D9 RID: 2009
	public abstract IList<T> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor);

	// Token: 0x060007DA RID: 2010 RVA: 0x00024D2D File Offset: 0x00022F2D
	public bool ValidTarget(List<string> results)
	{
		if (results.Count != 0)
		{
			return results.All<string>((string x) => x == "_Pass");
		}
		return true;
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00024D5E File Offset: 0x00022F5E
	IEnumerable<TIGameState> IMissionTarget.GetAllPotentialTargets(TIFactionState faction)
	{
		return new List<TIGameState>(this.GetAllPotentialTargets(faction));
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00024D6C File Offset: 0x00022F6C
	IList<TIGameState> IMissionTarget.GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		return new List<TIGameState>(this.GetValidTargets(mission, councilor));
	}
}
