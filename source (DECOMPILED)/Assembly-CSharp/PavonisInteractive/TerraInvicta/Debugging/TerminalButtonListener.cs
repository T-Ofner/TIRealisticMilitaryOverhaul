using System;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000904 RID: 2308
	public class TerminalButtonListener : IInitializable, ITickable
	{
		// Token: 0x0600582A RID: 22570 RVA: 0x00284F2F File Offset: 0x0028312F
		[Inject]
		public TerminalButtonListener(Terminal terminal)
		{
			this.terminal = terminal;
		}

		// Token: 0x0600582B RID: 22571 RVA: 0x00284F3E File Offset: 0x0028313E
		public void Initialize()
		{
			this.terminal.Hide();
		}

		// Token: 0x0600582C RID: 22572 RVA: 0x00284F4C File Offset: 0x0028314C
		public void Tick()
		{
			if (TemplateManager.global.debug_ConsoleActive && (Input.GetKeyDown(KeyCode.BackQuote) || Input.GetKeyDown(KeyCode.Tilde) || (TIGlobalConfig.globalConfig.terminalKeyCode != -1 && Input.GetKeyDown((KeyCode)TIGlobalConfig.globalConfig.terminalKeyCode))))
			{
				this.isShowingConsole = !this.isShowingConsole;
				if (this.isShowingConsole)
				{
					this.terminal.Show();
				}
				else
				{
					this.terminal.Hide();
				}
			}
			if (this.isShowingConsole)
			{
				if (Input.GetKeyDown(KeyCode.UpArrow))
				{
					this.terminal.PreviousCommand();
				}
				if (Input.GetKeyDown(KeyCode.DownArrow))
				{
					this.terminal.NextCommand();
				}
			}
		}

		// Token: 0x04003FD0 RID: 16336
		private Terminal terminal;

		// Token: 0x04003FD1 RID: 16337
		private bool isShowingConsole;
	}
}
