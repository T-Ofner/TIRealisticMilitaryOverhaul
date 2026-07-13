using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000397 RID: 919
public class FleetMatchVelocityCommand : TIFleetManeuverCommandTemplate, IFleetCommandWithTarget
{
	// Token: 0x060010D5 RID: 4309 RVA: 0x00054F11 File Offset: 0x00053111
	public override int IconPosition()
	{
		return 20;
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x00054F15 File Offset: 0x00053115
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.MatchVelocity;
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00054F19 File Offset: 0x00053119
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.CanRotateAndRoll());
		}
		return false;
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x00054F4B File Offset: 0x0005314B
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(MatchVelocityCommand)).GetTemplate();
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00054F7B File Offset: 0x0005317B
	public override bool RequiresTarget()
	{
		return true;
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x00054F7E File Offset: 0x0005317E
	public bool IncludeFriendlyTargets()
	{
		return (this.GetShipCommandTemplate() as IShipCommandWithTarget).IncludeFriendlyTargets();
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x00054F90 File Offset: 0x00053190
	public bool OnlyFriendlyTargets()
	{
		return (this.GetShipCommandTemplate() as IShipCommandWithTarget).OnlyFriendlyTargets();
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x00054FA2 File Offset: 0x000531A2
	public Type GetTargetingMethod()
	{
		return typeof(TICommandTargetableTargeting);
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x00054FB0 File Offset: 0x000531B0
	public void InitiateTargeting(List<TISpaceShipState> ships)
	{
		ships = ships.Where<TISpaceShipState>((TISpaceShipState x) => !x.ShipDestroyed()).ToList<TISpaceShipState>();
		TICommandTargeting ticommandTargeting = Activator.CreateInstance(this.GetTargetingMethod()) as TICommandTargeting;
		ticommandTargeting.Initialize(ships, this);
		this.ships = ships;
		GeneralControlsController.SetUIGlobalTargetingMode(ships[0], ticommandTargeting);
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x00055016 File Offset: 0x00053216
	public void EndTargeting(TIFactionState faction)
	{
		GeneralControlsController.ShutdownUIGlobalTargetingMode(faction);
	}

	// Token: 0x0400105C RID: 4188
	public List<TISpaceShipState> ships;
}
