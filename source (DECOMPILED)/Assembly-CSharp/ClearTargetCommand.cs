using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003A0 RID: 928
public class ClearTargetCommand : TIShipCommandTemplate
{
	// Token: 0x06001128 RID: 4392 RVA: 0x00055481 File Offset: 0x00053681
	public override int IconPosition()
	{
		return 1;
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x00055484 File Offset: 0x00053684
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.combatPrimaryTarget != null;
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x0005549A File Offset: 0x0005369A
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new ClearPrimaryTargetAction(ship));
		base.OnExecuteCommand(ship);
	}
}
