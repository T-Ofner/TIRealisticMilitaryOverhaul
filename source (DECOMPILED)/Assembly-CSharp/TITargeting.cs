using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000273 RID: 627
public abstract class TITargeting
{
	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06000840 RID: 2112 RVA: 0x00026C4C File Offset: 0x00024E4C
	// (set) Token: 0x06000841 RID: 2113 RVA: 0x00026C54 File Offset: 0x00024E54
	public bool activated { get; protected set; }

	// Token: 0x06000842 RID: 2114
	public abstract List<Type> TargetedGameStates();

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x06000843 RID: 2115 RVA: 0x00026C5D File Offset: 0x00024E5D
	public IList<TIGameState> GetPossibleTargets
	{
		get
		{
			return this.possibleTargets;
		}
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06000844 RID: 2116 RVA: 0x00026C65 File Offset: 0x00024E65
	public virtual bool forceMap
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00026C68 File Offset: 0x00024E68
	private void CycleToTarget(TIGameState target)
	{
		TIUtilities.LookAtGameState(target);
		TIUtilities.GotoGameState(target, false, true, true, true, false, -1f);
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00026C80 File Offset: 0x00024E80
	public void CycleTargetForward()
	{
		if (this.possibleTargets == null || this.possibleTargets.Count == 0)
		{
			return;
		}
		TIGameState tigameState;
		if (this.currentTarget == null || this.currentTarget == this.possibleTargets.Last<TIGameState>())
		{
			tigameState = this.possibleTargets.First<TIGameState>();
		}
		else
		{
			int num = this.possibleTargets.IndexOf(this.currentTarget);
			tigameState = this.possibleTargets[num + 1];
		}
		this.CycleToTarget(tigameState);
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x00026D00 File Offset: 0x00024F00
	public void CycleTargetBackward()
	{
		if (this.possibleTargets == null || this.possibleTargets.Count == 0)
		{
			return;
		}
		TIGameState tigameState;
		if (this.currentTarget == null || this.currentTarget == this.possibleTargets.First<TIGameState>())
		{
			tigameState = this.possibleTargets.Last<TIGameState>();
		}
		else
		{
			int num = this.possibleTargets.IndexOf(this.currentTarget);
			tigameState = this.possibleTargets[num - 1];
		}
		this.CycleToTarget(tigameState);
	}

	// Token: 0x0400061C RID: 1564
	protected TIGameState currentTarget;

	// Token: 0x0400061E RID: 1566
	protected IList<TIGameState> possibleTargets;
}
