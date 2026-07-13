using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000895 RID: 2197
	public class PriorityPresetListItemController : MonoBehaviour
	{
		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x060052C0 RID: 21184 RVA: 0x0024C6A6 File Offset: 0x0024A8A6
		// (set) Token: 0x060052C1 RID: 21185 RVA: 0x0024C6AE File Offset: 0x0024A8AE
		public PriorityType priority { get; private set; }

		// Token: 0x060052C2 RID: 21186 RVA: 0x0024C6B8 File Offset: 0x0024A8B8
		public void Init(NationInfoController controller, PriorityType priority)
		{
			this.controller = controller;
			this.priority = priority;
			this.tooltip.SetDelegate("BodyText", () => NationInfoController.GenericPriorityTipStr(priority));
		}

		// Token: 0x060052C3 RID: 21187 RVA: 0x0024C704 File Offset: 0x0024A904
		public void UpdateListItem(int proposedValue, int totalWeights)
		{
			string text = TIUtilities.GetPriorityString(this.priority, true);
			if (!TIGlobalValuesState.CanAnyHumanNationUsePriority(this.priority))
			{
				text = TIUtilities.RedLine(text);
			}
			this.priorityName.SetText(text);
			this.setting.sprite = NationInfoController.weightSprite[proposedValue];
			this.percentageDetail.SetText(((float)proposedValue / (float)totalWeights).ToPercent("P0"));
		}

		// Token: 0x060052C4 RID: 21188 RVA: 0x0024C76A File Offset: 0x0024A96A
		public void OnLeftClickPreset()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.ChangePresetValue(this.priority, 1);
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x0024C78A File Offset: 0x0024A98A
		public void OnRightClickPreset()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.controller.ChangePresetValue(this.priority, -1);
		}

		// Token: 0x04003827 RID: 14375
		private NationInfoController controller;

		// Token: 0x04003829 RID: 14377
		public TMP_Text priorityName;

		// Token: 0x0400382A RID: 14378
		public Image setting;

		// Token: 0x0400382B RID: 14379
		public TooltipTrigger tooltip;

		// Token: 0x0400382C RID: 14380
		public TMP_Text percentageDetail;
	}
}
