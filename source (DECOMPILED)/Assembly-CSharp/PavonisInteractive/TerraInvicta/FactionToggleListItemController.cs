using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007FC RID: 2044
	public class FactionToggleListItemController : MonoBehaviour
	{
		// Token: 0x060049EC RID: 18924 RVA: 0x001EED34 File Offset: 0x001ECF34
		public void Init(TIFactionTemplate template, TIFactionTemplate selectedPlayerFaction, StartMenuController controller)
		{
			this.controller = controller;
			this.faction = template;
			this.factionNameText.SetText(this.faction.capitalizedFactionNameCurrent);
			this.factionToggle.interactable = !this.faction.isAlien && this.faction.dataName != "SubmitCouncil" && this.faction != selectedPlayerFaction;
			this.factionToggle.SetIsOnWithoutNotify(true);
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x001EEDB0 File Offset: 0x001ECFB0
		public void UpdateItem(TIFactionTemplate currentSelectedFaction)
		{
			if (this.faction == currentSelectedFaction)
			{
				this.factionToggle.isOn = true;
				this.factionToggle.interactable = false;
				return;
			}
			if (!this.faction.isAlien && this.faction.dataName != "SubmitCouncil")
			{
				this.factionToggle.interactable = true;
			}
		}

		// Token: 0x060049EE RID: 18926 RVA: 0x001EEE10 File Offset: 0x001ED010
		public void UpdateForDefaultFactions(List<TIFactionTemplate> factionsInScenario)
		{
			List<string> list = new List<string>();
			foreach (TIFactionTemplate tifactionTemplate in factionsInScenario)
			{
				list.Add(tifactionTemplate.dataName);
			}
			this.factionToggle.SetIsOnWithoutNotify(list.Contains(this.faction.dataName));
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x001EEE88 File Offset: 0x001ED088
		public void OnUpdateToggle()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.ValidateFactionRequirements();
		}

		// Token: 0x04002ABF RID: 10943
		public TMP_Text factionNameText;

		// Token: 0x04002AC0 RID: 10944
		public Toggle factionToggle;

		// Token: 0x04002AC1 RID: 10945
		public TIFactionTemplate faction;

		// Token: 0x04002AC2 RID: 10946
		private StartMenuController controller;
	}
}
