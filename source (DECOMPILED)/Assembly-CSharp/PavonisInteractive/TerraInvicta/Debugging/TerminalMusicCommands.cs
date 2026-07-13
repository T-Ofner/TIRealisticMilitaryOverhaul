using System;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x0200090D RID: 2317
	public class TerminalMusicCommands
	{
		// Token: 0x0600586B RID: 22635 RVA: 0x00287479 File Offset: 0x00285679
		public TerminalMusicCommands(TerminalController terminalController)
		{
			this.terminalController = terminalController;
			this.RegisterCommands();
		}

		// Token: 0x0600586C RID: 22636 RVA: 0x00287490 File Offset: 0x00285690
		private void RegisterCommands()
		{
			this.terminalController.RegisterCommand("musicinfo", new CommandHandler(this.MusicInfo), "Show current music info");
			this.terminalController.RegisterCommand("setmusicintensity", new CommandHandler(this.SetIntensity), "Set intensity of music [0-1] eg; 'setmusicintensity .5'");
			this.terminalController.RegisterCommand("setmusicvolume", new CommandHandler(this.SetVolume), "Set volume of music [0-1] eg; 'setmusicvolume .5'");
			this.terminalController.RegisterCommand("playsoundevent", new CommandHandler(this.PlaySoundEvent), "plays an fmod sound event, specify the event path");
		}

		// Token: 0x0600586D RID: 22637 RVA: 0x00287524 File Offset: 0x00285724
		public void MusicInfo(string[] args)
		{
			this.terminalController.Output("Intensity: " + AudioManager.GetIntensity().ToString());
		}

		// Token: 0x0600586E RID: 22638 RVA: 0x00287554 File Offset: 0x00285754
		public void SetIntensity(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Missing intensity value");
				return;
			}
			float num;
			if (float.TryParse(args[0], out num))
			{
				num = Mathf.Clamp01(num);
				AudioManager.SetIntensity(num);
				return;
			}
			this.terminalController.OutputError("set music intensity error: couldn't parse intensity value " + args[0]);
		}

		// Token: 0x0600586F RID: 22639 RVA: 0x002875AC File Offset: 0x002857AC
		public void SetVolume(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Missing volume value");
				return;
			}
			float num;
			if (float.TryParse(args[0], out num))
			{
				num = Mathf.Clamp01(num);
				BusManager.SetVolume(BusManager.Music, num);
				return;
			}
			this.terminalController.OutputError("set music volume error: couldn't parse volume value " + args[0]);
		}

		// Token: 0x06005870 RID: 22640 RVA: 0x00287607 File Offset: 0x00285807
		public void PlaySoundEvent(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Missing sound event path");
				return;
			}
			AudioManager.PlayOneShot(args[0], false, false);
		}

		// Token: 0x04003FDE RID: 16350
		private TerminalController terminalController;
	}
}
