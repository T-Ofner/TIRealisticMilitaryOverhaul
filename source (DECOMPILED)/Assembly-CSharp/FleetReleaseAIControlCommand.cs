using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000383 RID: 899
public class FleetReleaseAIControlCommand : TIFleetCommandTemplate
{
	// Token: 0x0600105B RID: 4187 RVA: 0x0005450C File Offset: 0x0005270C
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return true;
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x0005450F File Offset: 0x0005270F
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.combatAIControl);
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x00054536 File Offset: 0x00052736
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return playerShips.Where<TISpaceShipState>((TISpaceShipState x) => x.combatAIControl).ToList<TISpaceShipState>();
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x00054562 File Offset: 0x00052762
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(ReleaseAIControlCommand)).GetTemplate();
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x00054592 File Offset: 0x00052792
	public override int IconPosition()
	{
		return 6;
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x00054595 File Offset: 0x00052795
	public override void OnExecuteFleetCommand(List<TISpaceShipState> playerShips, CombatTargetableState target = null)
	{
		base.OnExecuteFleetCommand(playerShips, target);
		GameControl.eventManager.TriggerEvent(new FleetAIControlChanged(false, playerShips[0].fleet), null, Array.Empty<object>());
	}
}
