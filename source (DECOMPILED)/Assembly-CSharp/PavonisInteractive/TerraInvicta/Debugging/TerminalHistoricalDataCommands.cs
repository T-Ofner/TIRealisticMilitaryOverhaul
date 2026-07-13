using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x0200090B RID: 2315
	public class TerminalHistoricalDataCommands
	{
		// Token: 0x06005865 RID: 22629 RVA: 0x002872AD File Offset: 0x002854AD
		public TerminalHistoricalDataCommands(TerminalController terminalController)
		{
			this.terminalController = terminalController;
			this.RegisterCommands();
		}

		// Token: 0x06005866 RID: 22630 RVA: 0x002872C4 File Offset: 0x002854C4
		private void RegisterCommands()
		{
			this.terminalController.RegisterCommand("ExportFactionHD", new CommandHandler(this.ExportHistoricalFactionData), "Exports CSV of all Historical Faction Data.");
			this.terminalController.RegisterCommand("ExportFactionStrengthHD", new CommandHandler(this.ExportHistoricalFactionStrengthData), "Exports CSV of all Historical Faction Strength Data.");
		}

		// Token: 0x06005867 RID: 22631 RVA: 0x00287313 File Offset: 0x00285513
		private void ExportHistoricalFactionData(string[] args)
		{
			TIHistoricalData.ExportFactionCSV(null);
		}

		// Token: 0x06005868 RID: 22632 RVA: 0x0028731B File Offset: 0x0028551B
		private void ExportHistoricalFactionStrengthData(string[] args)
		{
			TIHistoricalData.ExportFactionCSV(new HashSet<string> { "Strength" });
		}

		// Token: 0x04003FDD RID: 16349
		private TerminalController terminalController;
	}
}
