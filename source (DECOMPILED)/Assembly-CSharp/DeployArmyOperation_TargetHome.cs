using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F9 RID: 761
public class DeployArmyOperation_TargetHome : DeployArmyOperation
{
	// Token: 0x06000BE7 RID: 3047 RVA: 0x0003F1E4 File Offset: 0x0003D3E4
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0003F1E7 File Offset: 0x0003D3E7
	public override bool isConvenienceOperation
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x0003F1EC File Offset: 0x0003D3EC
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return base.OpVisibleToActor(actorState, targetState) && actorState.ref_army.currentRegion != actorState.ref_army.homeRegion && actorState.ref_army.CanGetTo(actorState.ref_army.homeRegion, null, null, null);
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x0003F23C File Offset: 0x0003D43C
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_army.currentRegion != actorState.ref_army.homeRegion && actorState.ref_army.CanGetTo(actorState.ref_army.homeRegion, null, null, null) && base.ActorCanPerformOperation(actorState, target);
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x0003F28B File Offset: 0x0003D48B
	public static List<TIGameState> GetPossibleTargets(TIGameState actorState, bool allowJournies)
	{
		if (!actorState.ref_army.CanGetTo(actorState.ref_army.homeRegion, null, null, null))
		{
			return new List<TIGameState>();
		}
		return new List<TIGameState>(1) { actorState.ref_army.homeRegion };
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x0003F2C5 File Offset: 0x0003D4C5
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		if (!actorState.ref_army.CanGetTo(actorState.ref_army.homeRegion, null, null, null))
		{
			return new List<TIGameState>();
		}
		return new List<TIGameState>(1) { actorState.ref_army.homeRegion };
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x0003F2FF File Offset: 0x0003D4FF
	public DeployArmyOperation_TargetHome()
		: base(false)
	{
	}
}
