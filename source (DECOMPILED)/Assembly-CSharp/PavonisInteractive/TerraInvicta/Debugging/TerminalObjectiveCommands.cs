using System;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x0200090F RID: 2319
	public class TerminalObjectiveCommands
	{
		// Token: 0x06005891 RID: 22673 RVA: 0x00288A41 File Offset: 0x00286C41
		public TerminalObjectiveCommands(TerminalController terminalController)
		{
			this.terminalController = terminalController;
			this.RegisterCommands();
		}

		// Token: 0x06005892 RID: 22674 RVA: 0x00288A58 File Offset: 0x00286C58
		private void RegisterCommands()
		{
			this.terminalController.RegisterCommand("completeobjective", new CommandHandler(this.CompleteObjective), "Add objective dataName and optionally faction dataName to complete an objective eg; 'completeobjective ResearchExotics,ResistCouncil'");
			this.terminalController.RegisterCommand("completemilestone", new CommandHandler(this.CompleteMilestone), "Add milestone enum and optionally faction dataname to complete a milestone");
			this.terminalController.RegisterCommand("dumpgoals", new CommandHandler(this.DumpGoals), "Dump all faction goals to the log");
			this.terminalController.RegisterCommand("dumpshipyards", new CommandHandler(this.DumpShipyards), "Dump all shipyard queues to the log");
			this.terminalController.RegisterCommand("dumpsavings", new CommandHandler(this.DumpSavings), "Dump faction saving data to the log");
			this.terminalController.RegisterCommand("dumpmissions", new CommandHandler(this.DumpMissions), "Dump all mission data to the log");
			this.terminalController.RegisterCommand("resetachievement", new CommandHandler(this.ResetAchievement), "resets an achievement eg; resetachievement winCombat");
			this.terminalController.RegisterCommand("resetallachievements", new CommandHandler(this.ResetAchievements), "resets all achievements");
		}

		// Token: 0x06005893 RID: 22675 RVA: 0x00288B70 File Offset: 0x00286D70
		private void CompleteObjective(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Missing Objective DataName. Defaults to activeplayer faction if no or bad faction entered.");
				return;
			}
			TIObjectiveTemplate tiobjectiveTemplate = TemplateManager.Find<TIObjectiveTemplate>(args[0], false);
			if (tiobjectiveTemplate == null)
			{
				this.terminalController.OutputError("Bad objective dataName " + args[0] + " entered.");
				return;
			}
			TIFactionState tifactionState = null;
			if (args.Length >= 2)
			{
				tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[1], false);
			}
			if (tifactionState == null)
			{
				tifactionState = GameControl.control.activePlayer;
			}
			tifactionState.CompleteObjective(tiobjectiveTemplate);
		}

		// Token: 0x06005894 RID: 22676 RVA: 0x00288BEC File Offset: 0x00286DEC
		private void CompleteMilestone(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Missing Milestone enum. Defaults to activeplayer faction if no or bad faction entered.");
				return;
			}
			CampaignMilestone campaignMilestone = args[0].ToEnum(CampaignMilestone.None);
			if (campaignMilestone == CampaignMilestone.None)
			{
				this.terminalController.OutputError("Bad milestone name " + args[0] + " entered.");
				return;
			}
			TIFactionState tifactionState = null;
			if (args.Length >= 2)
			{
				tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[1], false);
			}
			if (tifactionState == null)
			{
				tifactionState = GameControl.control.activePlayer;
			}
			tifactionState.CompleteMilestone(campaignMilestone);
		}

		// Token: 0x06005895 RID: 22677 RVA: 0x00288C68 File Offset: 0x00286E68
		private void DumpGoals(string[] args)
		{
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				TIFactionState.DumpGoals(array[i]);
			}
		}

		// Token: 0x06005896 RID: 22678 RVA: 0x00288C94 File Offset: 0x00286E94
		private void DumpShipyards(string[] args)
		{
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				TIFactionState.DumpShipyards(array[i]);
			}
		}

		// Token: 0x06005897 RID: 22679 RVA: 0x00288CC0 File Offset: 0x00286EC0
		private void DumpMissions(string[] args)
		{
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				TIFactionState.DumpMissions(array[i]);
			}
		}

		// Token: 0x06005898 RID: 22680 RVA: 0x00288CEC File Offset: 0x00286EEC
		private void DumpSavings(string[] args)
		{
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				if (tifactionState.AISavingTarget.active)
				{
					tifactionState.AISavingTarget.LogSavingData();
				}
			}
		}

		// Token: 0x06005899 RID: 22681 RVA: 0x00288D29 File Offset: 0x00286F29
		private void ResetAchievement(string[] args)
		{
			if (args.Length != 0)
			{
				GameControl.control.activePlayer.ResetAchievement(args[0]);
			}
		}

		// Token: 0x0600589A RID: 22682 RVA: 0x00288D41 File Offset: 0x00286F41
		private void ResetAchievements(string[] args)
		{
			GameControl.control.activePlayer.ResetAllSteamUserStats(true);
		}

		// Token: 0x04003FE0 RID: 16352
		private TerminalController terminalController;
	}
}
