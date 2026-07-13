using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003BE RID: 958
public class MatchVelocityCommand : TIShipManeuverCommandWithTargetTemplate, IShipCommandWithTarget
{
	// Token: 0x060011CB RID: 4555 RVA: 0x0005686E File Offset: 0x00054A6E
	public override int IconPosition()
	{
		return 20;
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x00056872 File Offset: 0x00054A72
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.MatchVelocity;
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x00056876 File Offset: 0x00054A76
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.CanRotateAndRoll() && !ship.activeCombatManeuvers.Contains(this.Maneuver());
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x000568AC File Offset: 0x00054AAC
	public override bool RequiresTarget()
	{
		return true;
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x000568AF File Offset: 0x00054AAF
	public bool IncludeFriendlyTargets()
	{
		return true;
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x000568B2 File Offset: 0x00054AB2
	public bool OnlyFriendlyTargets()
	{
		return false;
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x000568B5 File Offset: 0x00054AB5
	public Type GetTargetingMethod()
	{
		return typeof(TICommandTargetableTargeting);
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x000568C4 File Offset: 0x00054AC4
	public void InitiateTargeting(TISpaceShipState ship)
	{
		TICommandTargeting ticommandTargeting = Activator.CreateInstance(this.GetTargetingMethod()) as TICommandTargeting;
		ticommandTargeting.Initialize(ship, this);
		GeneralControlsController.SetUIGlobalTargetingMode(ship, ticommandTargeting);
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x000568F1 File Offset: 0x00054AF1
	public void EndTargeting(TIFactionState faction)
	{
		GeneralControlsController.ShutdownUIGlobalTargetingMode(faction);
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x000568F9 File Offset: 0x00054AF9
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetManeuverPrimaryTargetAction(ship, target));
		ship.activeCombatManeuvers.Clear();
		base.OnCommandExecute(ship, target);
		this.EndTargeting(ship.faction);
	}
}
