using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x0200039F RID: 927
public class SelectTargetCommand : TIShipCommandTemplate, IShipCommandWithTarget
{
	// Token: 0x0600111E RID: 4382 RVA: 0x000553BB File Offset: 0x000535BB
	public override int IconPosition()
	{
		return 0;
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x000553BE File Offset: 0x000535BE
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && !ship.disengageFromCombat;
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x000553D4 File Offset: 0x000535D4
	public override bool RequiresTarget()
	{
		return true;
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x000553D7 File Offset: 0x000535D7
	public bool IncludeFriendlyTargets()
	{
		return false;
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x000553DA File Offset: 0x000535DA
	public bool OnlyFriendlyTargets()
	{
		return false;
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x000553E0 File Offset: 0x000535E0
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target)
	{
		if (TIGameState.Valid(ship) && target != null && TIGameState.Valid(target.GetTargetableState()))
		{
			ship.faction.playerControl.StartAction(new SetCombatPrimaryTargetAction(ship, target));
			base.OnExecuteCommand(ship);
			if (!ship.combatAIControl)
			{
				this.EndTargeting(ship.faction);
			}
		}
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x00055437 File Offset: 0x00053637
	public Type GetTargetingMethod()
	{
		return typeof(TICommandTargetableTargeting);
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x00055444 File Offset: 0x00053644
	public void InitiateTargeting(TISpaceShipState ship)
	{
		TICommandTargeting ticommandTargeting = Activator.CreateInstance(this.GetTargetingMethod()) as TICommandTargeting;
		ticommandTargeting.Initialize(ship, this);
		GeneralControlsController.SetUIGlobalTargetingMode(ship, ticommandTargeting);
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x00055471 File Offset: 0x00053671
	public void EndTargeting(TIFactionState faction)
	{
		GeneralControlsController.ShutdownUIGlobalTargetingMode(faction);
	}
}
