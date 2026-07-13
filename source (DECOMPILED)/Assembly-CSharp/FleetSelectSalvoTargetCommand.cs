using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200037F RID: 895
public class FleetSelectSalvoTargetCommand : TIFleetCommandTemplate, IFleetCommandWithTarget
{
	// Token: 0x06001040 RID: 4160 RVA: 0x000541F5 File Offset: 0x000523F5
	public override int IconPosition()
	{
		return 2;
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x000541F8 File Offset: 0x000523F8
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.disengageFromCombat && x.AnyOffensiveMissileWeaponCanFire());
		}
		return false;
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x0005422A File Offset: 0x0005242A
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(SelectSalvoTargetCommand)).GetTemplate();
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x0005425A File Offset: 0x0005245A
	public override bool RequiresTarget()
	{
		return true;
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x0005425D File Offset: 0x0005245D
	public bool IncludeFriendlyTargets()
	{
		return (this.GetShipCommandTemplate() as IShipCommandWithTarget).IncludeFriendlyTargets();
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x0005426F File Offset: 0x0005246F
	public bool OnlyFriendlyTargets()
	{
		return (this.GetShipCommandTemplate() as IShipCommandWithTarget).OnlyFriendlyTargets();
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00054281 File Offset: 0x00052481
	public Type GetTargetingMethod()
	{
		return typeof(TICommandTargetableTargeting);
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00054290 File Offset: 0x00052490
	public void InitiateTargeting(List<TISpaceShipState> ships)
	{
		ships = ships.Where<TISpaceShipState>((TISpaceShipState x) => !x.ShipDestroyed()).ToList<TISpaceShipState>();
		TICommandTargeting ticommandTargeting = Activator.CreateInstance(this.GetTargetingMethod()) as TICommandTargeting;
		ticommandTargeting.Initialize(ships, this);
		this.ships = ships;
		GeneralControlsController.SetUIGlobalTargetingMode(ships[0], ticommandTargeting);
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x000542F6 File Offset: 0x000524F6
	public void EndTargeting(TIFactionState faction)
	{
		GeneralControlsController.ShutdownUIGlobalTargetingMode(faction);
	}

	// Token: 0x0400105A RID: 4186
	public List<TISpaceShipState> ships;
}
