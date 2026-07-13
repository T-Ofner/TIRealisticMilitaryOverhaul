using System;
using System.Linq;
using PavonisInteractive.TerraInvicta.Assets;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000909 RID: 2313
	public class TerminalAutopilotCommands
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06005850 RID: 22608 RVA: 0x002861B9 File Offset: 0x002843B9
		public Autopilot Autopilot
		{
			get
			{
				if (this.autopilot == null)
				{
					this.autopilot = new GameObject("Autopilot").AddComponent<Autopilot>();
				}
				return this.autopilot;
			}
		}

		// Token: 0x06005851 RID: 22609 RVA: 0x002861E4 File Offset: 0x002843E4
		public TerminalAutopilotCommands(TerminalController terminalController)
		{
			this.terminalController = terminalController;
			this.RegisterCommands();
		}

		// Token: 0x06005852 RID: 22610 RVA: 0x002861FC File Offset: 0x002843FC
		private void RegisterCommands()
		{
			this.terminalController.RegisterCommand("autopilot", new CommandHandler(this.AutopilotActivation), "Plays game automatically.");
			this.terminalController.RegisterCommand("stats", new CommandHandler(this.StatsActivation), "Record numerical data over time.");
			this.terminalController.RegisterCommand("extendedFleetUI", new CommandHandler(this.ExtendedFleetUIActivation), "Record numerical data over time.");
			this.terminalController.RegisterCommand("DEV_ResetAllGOGAchievements", new CommandHandler(this.ResetGogAchievements), "");
		}

		// Token: 0x06005853 RID: 22611 RVA: 0x0028628D File Offset: 0x0028448D
		private void DumpEventTracker(string[] args)
		{
		}

		// Token: 0x06005854 RID: 22612 RVA: 0x00286290 File Offset: 0x00284490
		private void AutopilotActivation(string[] args)
		{
			TIUtilities.InitRandom((int)DateTime.Now.Ticks);
			if (!this.Autopilot.Activated)
			{
				this.Autopilot.Activated = true;
			}
			else
			{
				if (args.Length != 0)
				{
					if (!args.All<string>((string x) => x == ""))
					{
						goto IL_0065;
					}
				}
				this.Autopilot.Activated = false;
			}
			IL_0065:
			for (int i = 0; i < args.Length; i++)
			{
				if (!(args[i] == ""))
				{
					int num;
					if (int.TryParse(args[i], out num))
					{
						this.Autopilot.SaveRate = Mathf.Clamp(num, 1, int.MaxValue);
					}
					else
					{
						string text = args[i].ToLowerInvariant();
						if (text != null)
						{
							if (text == "on")
							{
								this.Autopilot.Activated = true;
								goto IL_0155;
							}
							if (text == "off")
							{
								this.Autopilot.Activated = false;
								goto IL_0155;
							}
							if (text == "ignoreexceptions")
							{
								this.Autopilot.IgnoreExeptions = true;
								goto IL_0155;
							}
							if (text == "dontignoreexceptions")
							{
								this.Autopilot.IgnoreExeptions = false;
								goto IL_0155;
							}
							if (text == "stats")
							{
								TIHistoricalData.RecordDebugData = true;
								goto IL_0155;
							}
						}
						this.terminalController.OutputError("\"" + args[i] + "\" is invalid. Valid arguments are \"on\", \"off\", \"IgnoreExceptions\", \"DontIgnoreExceptions\",\nor an integer value to set # of cycles between saves.");
					}
				}
				IL_0155:;
			}
		}

		// Token: 0x06005855 RID: 22613 RVA: 0x00286400 File Offset: 0x00284600
		private void StatsActivation(string[] args)
		{
			if (args.Length != 0)
			{
				if (!args.All<string>((string x) => x == ""))
				{
					goto IL_0031;
				}
			}
			TIHistoricalData.RecordDebugData = true;
			IL_0031:
			for (int i = 0; i < args.Length; i++)
			{
				if (!(args[i] == ""))
				{
					string text = args[i].ToLowerInvariant();
					if (text != null)
					{
						if (text == "on")
						{
							TIHistoricalData.RecordDebugData = true;
							goto IL_0099;
						}
						if (text == "off")
						{
							TIHistoricalData.RecordDebugData = false;
							goto IL_0099;
						}
					}
					this.terminalController.OutputError("\"" + args[i] + "\" is invalid. Valid arguments are \"on\" or \"off\"");
				}
				IL_0099:;
			}
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x002864B0 File Offset: 0x002846B0
		private void ExtendedFleetUIActivation(string[] args)
		{
			if (args.Length != 0)
			{
				if (!args.All<string>((string x) => x == ""))
				{
					goto IL_0031;
				}
			}
			SpaceObjectDetailController.DisplayExtendedFleetUI = true;
			IL_0031:
			for (int i = 0; i < args.Length; i++)
			{
				if (!(args[i] == ""))
				{
					string text = args[i].ToLowerInvariant();
					if (text != null)
					{
						if (text == "on")
						{
							SpaceObjectDetailController.DisplayExtendedFleetUI = true;
							goto IL_0099;
						}
						if (text == "off")
						{
							SpaceObjectDetailController.DisplayExtendedFleetUI = false;
							goto IL_0099;
						}
					}
					this.terminalController.OutputError("\"" + args[i] + "\" is invalid. Valid arguments are \"on\" or \"off\"");
				}
				IL_0099:;
			}
		}

		// Token: 0x06005857 RID: 22615 RVA: 0x00286560 File Offset: 0x00284760
		private void ResetGogAchievements(string[] args)
		{
		}

		// Token: 0x04003FDA RID: 16346
		private TerminalController terminalController;

		// Token: 0x04003FDB RID: 16347
		private Autopilot autopilot;
	}
}
