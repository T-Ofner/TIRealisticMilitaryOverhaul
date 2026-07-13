using System;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000912 RID: 2322
	public class TerminalNarrativeEventsCommands
	{
		// Token: 0x060058B0 RID: 22704 RVA: 0x0028A0FC File Offset: 0x002882FC
		public TerminalNarrativeEventsCommands(TerminalController terminalController)
		{
			this.terminalController = terminalController;
			this.RegisterCommands();
		}

		// Token: 0x060058B1 RID: 22705 RVA: 0x0028A111 File Offset: 0x00288311
		private void RegisterCommands()
		{
			this.terminalController.RegisterCommand("triggerevent", new CommandHandler(this.TriggerEvent), "Trigger Narrative Event. Force Event: 'triggerevent dataName' - Don't Force Event: 'triggerevent dataName, nf'");
		}

		// Token: 0x060058B2 RID: 22706 RVA: 0x0028A134 File Offset: 0x00288334
		public void TriggerEvent(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("triggernarrativeevent Error: Missing event name");
				return;
			}
			TINarrativeEventTemplate tinarrativeEventTemplate = TemplateManager.Find<TINarrativeEventTemplate>(args[0], false);
			if (tinarrativeEventTemplate == null)
			{
				tinarrativeEventTemplate = TemplateManager.Find<TINarrativeEventTemplate>("event_" + args[0], false);
			}
			bool flag = args.Length == 2 && args[1] == "nf";
			if (tinarrativeEventTemplate != null)
			{
				GameStateManager.GlobalValues().TriggerNarrativeEvent(tinarrativeEventTemplate, GameControl.control.activePlayer, !flag);
				return;
			}
			this.terminalController.OutputError("triggernarrativeevent Error: Couldn't parse event dataName");
		}

		// Token: 0x04003FE3 RID: 16355
		private TerminalController terminalController;
	}
}
