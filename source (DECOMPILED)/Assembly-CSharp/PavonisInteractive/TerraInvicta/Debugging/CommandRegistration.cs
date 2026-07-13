using System;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000906 RID: 2310
	public struct CommandRegistration
	{
		// Token: 0x06005831 RID: 22577 RVA: 0x00284FFA File Offset: 0x002831FA
		public CommandRegistration(string command, CommandHandler handler, string help)
		{
			this.command = command;
			this.handler = handler;
			this.help = help;
		}

		// Token: 0x04003FD2 RID: 16338
		public string command;

		// Token: 0x04003FD3 RID: 16339
		public CommandHandler handler;

		// Token: 0x04003FD4 RID: 16340
		public string help;
	}
}
