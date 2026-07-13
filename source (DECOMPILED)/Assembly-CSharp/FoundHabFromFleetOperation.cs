using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000306 RID: 774
public abstract class FoundHabFromFleetOperation : TISpaceFleetOperationTemplate_Special
{
	// Token: 0x06000C82 RID: 3202 RVA: 0x00040937 File Offset: 0x0003EB37
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0004093A File Offset: 0x0003EB3A
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000C84 RID: 3204
	public abstract TIHabModuleTemplate CoreModule(bool alien);

	// Token: 0x06000C85 RID: 3205
	public abstract List<string> AdditionalModules(bool alien);

	// Token: 0x06000C86 RID: 3206 RVA: 0x0004093D File Offset: 0x0003EB3D
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x00040944 File Offset: 0x0003EB44
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x00040947 File Offset: 0x0003EB47
	public override bool MustAcceptCombat()
	{
		return true;
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x0004094A File Offset: 0x0003EB4A
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x0004094D File Offset: 0x0003EB4D
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count > 0;
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x00040968 File Offset: 0x0003EB68
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		TIFactionState tifactionState = ((actorState != null) ? actorState.ref_faction : null);
		return new StringBuilder(Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[]
		{
			-this.CoreModule(tifactionState != null && tifactionState.IsAlienFaction).missionControl,
			TemplateManager.global.missionControlInlineSpritePath
		})).ToString();
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x000409E3 File Offset: 0x0003EBE3
	public virtual int GetTier()
	{
		return 1;
	}
}
