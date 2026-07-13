using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200037D RID: 893
public class FleetSelectTargetCommand : TIFleetCommandTemplate, IFleetCommandWithTarget
{
	// Token: 0x06001032 RID: 4146 RVA: 0x00054078 File Offset: 0x00052278
	public override int IconPosition()
	{
		return 0;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x0005407B File Offset: 0x0005227B
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(SelectTargetCommand)).GetTemplate();
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x000540AB File Offset: 0x000522AB
	public override bool RequiresTarget()
	{
		return true;
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x000540AE File Offset: 0x000522AE
	public bool IncludeFriendlyTargets()
	{
		return (this.GetShipCommandTemplate() as IShipCommandWithTarget).IncludeFriendlyTargets();
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x000540C0 File Offset: 0x000522C0
	public bool OnlyFriendlyTargets()
	{
		return (this.GetShipCommandTemplate() as IShipCommandWithTarget).OnlyFriendlyTargets();
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x000540D2 File Offset: 0x000522D2
	public Type GetTargetingMethod()
	{
		return typeof(TICommandTargetableTargeting);
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x000540E0 File Offset: 0x000522E0
	public void InitiateTargeting(List<TISpaceShipState> ships)
	{
		ships = ships.Where<TISpaceShipState>((TISpaceShipState x) => !x.ShipDestroyed()).ToList<TISpaceShipState>();
		TICommandTargeting ticommandTargeting = Activator.CreateInstance(this.GetTargetingMethod()) as TICommandTargeting;
		ticommandTargeting.Initialize(ships, this);
		this.ships = ships;
		GeneralControlsController.SetUIGlobalTargetingMode(ships[0], ticommandTargeting);
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x00054146 File Offset: 0x00052346
	public void EndTargeting(TIFactionState faction)
	{
		GeneralControlsController.ShutdownUIGlobalTargetingMode(faction);
	}

	// Token: 0x04001059 RID: 4185
	public List<TISpaceShipState> ships;
}
