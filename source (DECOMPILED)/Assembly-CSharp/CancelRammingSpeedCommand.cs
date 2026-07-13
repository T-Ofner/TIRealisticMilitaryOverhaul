using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003A5 RID: 933
public class CancelRammingSpeedCommand : TIShipCommandTemplate
{
	// Token: 0x06001148 RID: 4424 RVA: 0x000557FD File Offset: 0x000539FD
	public override int IconPosition()
	{
		return 9;
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06001149 RID: 4425 RVA: 0x00055801 File Offset: 0x00053A01
	public override bool TriggersManeuver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x00055804 File Offset: 0x00053A04
	public override string GetDescription(TISpaceShipState ship = null)
	{
		if (ship == null)
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { "" });
		}
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { ship.GetRammingSpeedCost().ToString("Relevant", false, false, null, false, FactionResource.Influence) });
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x0005588F File Offset: 0x00053A8F
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return base.CommandVisibleToActor(ship) && !ship.disengageFromCombat && ship.canSuicide;
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x000558AA File Offset: 0x00053AAA
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && !ship.disengageFromCombat && ship.canSuicide;
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x000558C5 File Offset: 0x00053AC5
	public override TIResourcesCost GetResourcesCost(TISpaceShipState ship)
	{
		return ship.GetRammingSpeedCost();
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x000558CD File Offset: 0x00053ACD
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetRammingSpeedAction(ship, false));
		base.OnExecuteCommand(ship);
	}
}
