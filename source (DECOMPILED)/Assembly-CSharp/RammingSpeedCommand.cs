using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003A4 RID: 932
public class RammingSpeedCommand : TIShipCommandTemplate
{
	// Token: 0x06001140 RID: 4416 RVA: 0x000556C7 File Offset: 0x000538C7
	public override int IconPosition()
	{
		return 9;
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06001141 RID: 4417 RVA: 0x000556CB File Offset: 0x000538CB
	public override bool TriggersManeuver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x000556D0 File Offset: 0x000538D0
	public override string GetDescription(TISpaceShipState ship = null)
	{
		if (ship == null)
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { "" });
		}
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { ship.GetRammingSpeedCost().ToString("Relevant", false, false, null, false, FactionResource.Influence) });
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x0005575B File Offset: 0x0005395B
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return base.CommandVisibleToActor(ship) && !ship.disengageFromCombat && !ship.canSuicide;
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x00055779 File Offset: 0x00053979
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && !ship.disengageFromCombat && this.GetResourcesCost(ship).CanAfford(ship.faction, 1f, null, float.PositiveInfinity) && !ship.canSuicide;
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x000557B6 File Offset: 0x000539B6
	public override TIResourcesCost GetResourcesCost(TISpaceShipState ship)
	{
		return ship.GetRammingSpeedCost();
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x000557BE File Offset: 0x000539BE
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetRammingSpeedAction(ship, true));
		this.GetResourcesCost(ship).PayCost(ship.faction, "Ramming");
		base.OnExecuteCommand(ship);
	}
}
