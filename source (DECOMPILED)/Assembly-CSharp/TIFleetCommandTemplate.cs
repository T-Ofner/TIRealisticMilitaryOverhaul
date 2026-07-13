using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200037B RID: 891
public abstract class TIFleetCommandTemplate : TIDataTemplate, IFleetCommand
{
	// Token: 0x0600101D RID: 4125 RVA: 0x00053DD4 File Offset: 0x00051FD4
	public virtual string GetDisplayName(bool isGroupCommand = false)
	{
		if (!isGroupCommand)
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName").ToString());
		}
		return Loc.T(new StringBuilder("Group").Append(base.GetType().Name).Append(".displayName").ToString());
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00053E38 File Offset: 0x00052038
	public virtual string GetDescription(bool isGroupCommand = false)
	{
		if (!isGroupCommand)
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString());
		}
		return Loc.T(new StringBuilder("Group").Append(base.GetType().Name).Append(".description").ToString());
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00053E9B File Offset: 0x0005209B
	public virtual string GetTooltipText(bool isGroupCommand = false)
	{
		return new StringBuilder(this.GetDisplayName(isGroupCommand)).AppendLine().AppendLine(this.GetDescription(isGroupCommand)).ToString();
	}

	// Token: 0x06001020 RID: 4128
	public abstract int IconPosition();

	// Token: 0x06001021 RID: 4129 RVA: 0x00053EBF File Offset: 0x000520BF
	public virtual string CommandIconImagePath()
	{
		return new StringBuilder("ui_spacecombat/ICO_").Append(base.GetType().Name).ToString();
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00053EE0 File Offset: 0x000520E0
	public virtual string GetCommandIconImagePath_On()
	{
		return new StringBuilder(this.CommandIconImagePath()).Append("_on").ToString();
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x00053EFC File Offset: 0x000520FC
	public virtual string GetCommandIconImagePath_Off()
	{
		return new StringBuilder(this.CommandIconImagePath()).Append("_off").ToString();
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x00053F18 File Offset: 0x00052118
	public virtual bool RequiresTarget()
	{
		return false;
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x00053F1B File Offset: 0x0005211B
	public TIFleetCommandTemplate GetTemplate()
	{
		return this;
	}

	// Token: 0x06001026 RID: 4134
	public abstract TIShipCommandTemplate GetShipCommandTemplate();

	// Token: 0x06001027 RID: 4135 RVA: 0x00053F1E File Offset: 0x0005211E
	public virtual bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl && x.CanPerformShipCommands());
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00053F45 File Offset: 0x00052145
	public virtual bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl && x.CanPerformShipCommands());
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00053F6C File Offset: 0x0005216C
	public virtual List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return playerShips.Where<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl && x.CanPerformShipCommands()).ToList<TISpaceShipState>();
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00053F98 File Offset: 0x00052198
	public TIFleetCommandTemplate()
	{
		base.dataName = base.GetType().ToString();
		this._displayName = this.GetDisplayName(false);
		base.friendlyName = this._displayName;
		TemplateManager.Add(this, typeof(TIFleetCommandTemplate), false);
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x00053FE8 File Offset: 0x000521E8
	public virtual void OnExecuteFleetCommand(List<TISpaceShipState> playerShips, CombatTargetableState target = null)
	{
		foreach (TISpaceShipState tispaceShipState in from x in this.GetEligibleShips(playerShips)
			where !x.ShipDestroyed()
			select x)
		{
			this.GetShipCommandTemplate().OnCommandExecute(tispaceShipState, target);
		}
		GameControl.eventManager.TriggerEvent(new FleetCommandExecuted(playerShips, this), null, Array.Empty<object>());
	}
}
