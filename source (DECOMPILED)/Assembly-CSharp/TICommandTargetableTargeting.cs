using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;

// Token: 0x02000356 RID: 854
public class TICommandTargetableTargeting : TICommandTargeting
{
	// Token: 0x06000F06 RID: 3846 RVA: 0x0004C866 File Offset: 0x0004AA66
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(CombatTargetableState) };
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x0004C880 File Offset: 0x0004AA80
	public override void Initialize(TISpaceShipState ship, IShipCommandWithTarget command)
	{
		this.ship = ship;
		this.command = command;
		this.possibleTargets = this.GetPossibleTargets(command.IncludeFriendlyTargets(), command.OnlyFriendlyTargets());
		GameControl.eventManager.AddListener<CombatTargetedableStateSelected>(new EventManager.EventDelegate<CombatTargetedableStateSelected>(this.ValidTargetSelectedForTargeting), null, null, false, false);
		GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.CleanupListeners), null, null, true, false);
		this.fleetTargeting = false;
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x0004C8F0 File Offset: 0x0004AAF0
	public override void Initialize(List<TISpaceShipState> ships, IFleetCommandWithTarget command)
	{
		this.ships = ships;
		this.ship = ships[0];
		this.fleetCommand = command;
		this.possibleTargets = this.GetPossibleTargets(command.IncludeFriendlyTargets(), command.OnlyFriendlyTargets());
		GameControl.eventManager.AddListener<CombatTargetedableStateSelected>(new EventManager.EventDelegate<CombatTargetedableStateSelected>(this.ValidTargetSelectedForTargeting), null, null, false, false);
		GameControl.eventManager.AddListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.CleanupListeners), null, null, true, false);
		this.fleetTargeting = true;
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x0004C96B File Offset: 0x0004AB6B
	private void CleanupListeners(CombatEnds e)
	{
		GameControl.eventManager.RemoveListener<CombatTargetedableStateSelected>(new EventManager.EventDelegate<CombatTargetedableStateSelected>(this.ValidTargetSelectedForTargeting), null);
		GameControl.eventManager.RemoveListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.CleanupListeners), null);
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x0004C99B File Offset: 0x0004AB9B
	private void CleanupListeners()
	{
		GameControl.eventManager.RemoveListener<CombatTargetedableStateSelected>(new EventManager.EventDelegate<CombatTargetedableStateSelected>(this.ValidTargetSelectedForTargeting), null);
		GameControl.eventManager.RemoveListener<CombatEnds>(new EventManager.EventDelegate<CombatEnds>(this.CleanupListeners), null);
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0004C9CC File Offset: 0x0004ABCC
	private bool ValidShipTarget(CombatantShipController shipController, bool allIncludingFriendlies, bool onlyFriendlies)
	{
		if (!(shipController != null) || !(shipController.ShipState != null))
		{
			return false;
		}
		if (shipController.isDestroyed || shipController.destructionTriggered)
		{
			return false;
		}
		if (shipController.ShipState.faction.permanentAlly(GameControl.control.activePlayer))
		{
			return onlyFriendlies || allIncludingFriendlies;
		}
		return !onlyFriendlies;
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x0004CA34 File Offset: 0x0004AC34
	private bool ValidHabModuleTarget(CombatHabModuleController moduleController, bool allIncludingFriendlies, bool onlyFriendlies)
	{
		if (!(moduleController != null) || !(moduleController.habModule != null))
		{
			return false;
		}
		if (moduleController.destructionTriggered)
		{
			return false;
		}
		if (moduleController.habModule.GetFaction().permanentAlly(GameControl.control.activePlayer))
		{
			return onlyFriendlies || allIncludingFriendlies;
		}
		return !onlyFriendlies;
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x0004CA92 File Offset: 0x0004AC92
	private bool ValidTarget(CombatantController target)
	{
		if (target.damageableType == IDamageableType.Ship)
		{
			return this.ValidShipTarget(target.ref_shipController, false, false);
		}
		return target.damageableType == IDamageableType.StationModule && this.ValidHabModuleTarget(target.ref_habModuleController, false, false);
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x0004CAC4 File Offset: 0x0004ACC4
	public new List<CombatTargetableState> GetPossibleTargets(bool includeFriendlies, bool onlyFriendlies)
	{
		List<CombatTargetableState> list = new List<CombatTargetableState>();
		foreach (CombatantShipController combatantShipController in GameControl.spaceCombat.activeShips)
		{
			if (this.ValidShipTarget(combatantShipController, includeFriendlies, onlyFriendlies))
			{
				list.Add(combatantShipController.ShipState);
			}
		}
		foreach (CombatHabModuleController combatHabModuleController in GameControl.spaceCombat.combatHabModuleControllers)
		{
			if (this.ValidHabModuleTarget(combatHabModuleController, includeFriendlies, onlyFriendlies))
			{
				list.Add(combatHabModuleController.habModule);
			}
		}
		return list;
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x0004CB8C File Offset: 0x0004AD8C
	private void ValidTargetSelectedForTargeting(CombatTargetedableStateSelected e)
	{
		if (this.fleetTargeting && this.fleetCommand != null)
		{
			if (this.GetPossibleTargets(this.fleetCommand.IncludeFriendlyTargets(), this.fleetCommand.OnlyFriendlyTargets()).Contains(e.target))
			{
				this.fleetCommand.OnExecuteFleetCommand(this.ships, e.target);
			}
			else
			{
				this.fleetCommand.EndTargeting(this.ships[0].faction);
			}
		}
		else if (this.command != null)
		{
			if (this.GetPossibleTargets(this.command.IncludeFriendlyTargets(), this.command.OnlyFriendlyTargets()).Contains(e.target))
			{
				this.command.OnCommandExecute(this.ship, e.target);
			}
			else
			{
				this.command.EndTargeting(this.ship.faction);
			}
		}
		this.CleanupListeners();
	}

	// Token: 0x04000EE4 RID: 3812
	private TISpaceShipState ship;

	// Token: 0x04000EE5 RID: 3813
	private List<TISpaceShipState> ships;

	// Token: 0x04000EE6 RID: 3814
	private IShipCommandWithTarget command;

	// Token: 0x04000EE7 RID: 3815
	private IFleetCommandWithTarget fleetCommand;

	// Token: 0x04000EE8 RID: 3816
	private new List<CombatTargetableState> possibleTargets;

	// Token: 0x04000EE9 RID: 3817
	private bool fleetTargeting;
}
