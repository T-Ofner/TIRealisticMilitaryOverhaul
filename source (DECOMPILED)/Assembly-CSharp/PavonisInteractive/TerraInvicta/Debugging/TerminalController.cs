using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000907 RID: 2311
	public class TerminalController
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06005832 RID: 22578 RVA: 0x00285014 File Offset: 0x00283214
		// (remove) Token: 0x06005833 RID: 22579 RVA: 0x0028504C File Offset: 0x0028324C
		public event Action<string> OnOutputError = delegate
		{
		};

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06005834 RID: 22580 RVA: 0x00285084 File Offset: 0x00283284
		// (remove) Token: 0x06005835 RID: 22581 RVA: 0x002850BC File Offset: 0x002832BC
		public event Action<string> OnOutput = delegate
		{
		};

		// Token: 0x06005836 RID: 22582 RVA: 0x002850F4 File Offset: 0x002832F4
		public TerminalController()
		{
			this.builder = new StringBuilder();
			this.RegisterCommand("help", new CommandHandler(this.Help), "Prints commands");
		}

		// Token: 0x06005837 RID: 22583 RVA: 0x00285183 File Offset: 0x00283383
		public void RegisterCommand(string command, CommandHandler handler, string help)
		{
			this.commands.Add(command, new CommandRegistration(command, handler, help));
		}

		// Token: 0x06005838 RID: 22584 RVA: 0x0028519C File Offset: 0x0028339C
		public void ParseCommand(string commandString)
		{
			foreach (KeyValuePair<string, CommandRegistration> keyValuePair in this.commands)
			{
				int num = commandString.IndexOf(keyValuePair.Key, StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					int num2 = num + keyValuePair.Key.Length;
					string text = commandString.Substring(num2);
					this.ProcessArguments(keyValuePair.Value, text);
					return;
				}
			}
			this.OutputError(string.Format("Unknown command '{0}', type 'help' for list.", commandString));
		}

		// Token: 0x06005839 RID: 22585 RVA: 0x00285238 File Offset: 0x00283438
		private void ProcessArguments(CommandRegistration cmd, string argString)
		{
			string[] array = (from p in argString.Split(new char[] { ',' })
				select p.Trim()).ToArray<string>();
			if (array.Length == 0)
			{
				return;
			}
			cmd.handler(array);
		}

		// Token: 0x0600583A RID: 22586 RVA: 0x00285294 File Offset: 0x00283494
		private void Help(string[] args)
		{
			this.builder.Clear();
			foreach (KeyValuePair<string, CommandRegistration> keyValuePair in this.commands)
			{
				this.builder.AppendLine(keyValuePair.Value.command.PadRight(10) + "\t\t" + keyValuePair.Value.help);
			}
			this.Output(this.builder.ToString());
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x00285334 File Offset: 0x00283534
		public void OutputError(string line)
		{
			this.OnOutputError(line);
		}

		// Token: 0x0600583C RID: 22588 RVA: 0x00285342 File Offset: 0x00283542
		public void Output(string line)
		{
			this.OnOutput(line);
		}

		// Token: 0x0600583D RID: 22589 RVA: 0x00285350 File Offset: 0x00283550
		public void Destroy()
		{
			this.commands = null;
		}

		// Token: 0x04003FD7 RID: 16343
		private Dictionary<string, CommandRegistration> commands = new Dictionary<string, CommandRegistration>();

		// Token: 0x04003FD8 RID: 16344
		private StringBuilder builder;
	}
}
