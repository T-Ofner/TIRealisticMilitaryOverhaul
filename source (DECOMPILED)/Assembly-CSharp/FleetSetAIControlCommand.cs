using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000382 RID: 898
public class FleetSetAIControlCommand : TIFleetCommandTemplate
{
	// Token: 0x06001054 RID: 4180 RVA: 0x00054444 File Offset: 0x00052644
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return true;
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00054447 File Offset: 0x00052647
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl);
		}
		return false;
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x00054479 File Offset: 0x00052679
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return playerShips.Where<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl).ToList<TISpaceShipState>();
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x000544A5 File Offset: 0x000526A5
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(SetAIControlCommand)).GetTemplate();
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x000544D5 File Offset: 0x000526D5
	public override int IconPosition()
	{
		return 5;
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x000544D8 File Offset: 0x000526D8
	public override void OnExecuteFleetCommand(List<TISpaceShipState> playerShips, CombatTargetableState target = null)
	{
		base.OnExecuteFleetCommand(playerShips, target);
		GameControl.eventManager.TriggerEvent(new FleetAIControlChanged(true, playerShips[0].fleet), null, Array.Empty<object>());
	}
}
