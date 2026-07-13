using System;
using System.Text;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A2 RID: 2210
	public class ObjectivesListItemController : MonoBehaviour
	{
		// Token: 0x0600539D RID: 21405 RVA: 0x0025C3DB File Offset: 0x0025A5DB
		public void Init(ObjectivesScreenController controller)
		{
			this.controller = controller;
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x0025C3E4 File Offset: 0x0025A5E4
		public void UpdateObjectivesListItem(TIObjectiveTemplate objective, TIFactionState faction, bool completed = false, bool showDividerLine = true)
		{
			this.selectObjectiveButtonText.text = new StringBuilder("  ").Append(objective.displayName(faction)).ToString();
			this.heldObjective = objective;
			this.heldDataName = objective.dataName;
			this.heldFaction = faction;
			if (completed)
			{
				this.selectObjectiveButtonText.color = this.completedColor;
				this.completedCheckmark.enabled = true;
			}
			this.headerBackground.enabled = false;
			this.dividerLine.enabled = showDividerLine;
		}

		// Token: 0x0600539F RID: 21407 RVA: 0x0025C470 File Offset: 0x0025A670
		public void UpdateHeaderListItem(ObjectiveType objectiveType, bool completed = false)
		{
			this.heldObjective = null;
			this.headerBackground.enabled = true;
			this.dividerLine.enabled = false;
			if (!completed)
			{
				this.heldDataName = objectiveType.ToString();
				this.selectObjectiveButtonText.SetText(Loc.T(new StringBuilder("UI.Objectives.").Append(this.heldDataName).ToString()));
			}
			else
			{
				this.heldDataName = "Completed";
				this.selectObjectiveButtonText.SetText(Loc.T("UI.Objectives.Completed"));
			}
			this.completedCheckmark.enabled = false;
		}

		// Token: 0x060053A0 RID: 21408 RVA: 0x0025C50A File Offset: 0x0025A70A
		public void OnLineClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.SetSelectedObjectiveEntry(this.heldObjective, this.heldDataName, this.heldFaction);
		}

		// Token: 0x040039CC RID: 14796
		private ObjectivesScreenController controller;

		// Token: 0x040039CD RID: 14797
		public Button selectObjectiveButton;

		// Token: 0x040039CE RID: 14798
		public TMP_Text selectObjectiveButtonText;

		// Token: 0x040039CF RID: 14799
		public Image headerBackground;

		// Token: 0x040039D0 RID: 14800
		public Image completedCheckmark;

		// Token: 0x040039D1 RID: 14801
		public Image dividerLine;

		// Token: 0x040039D2 RID: 14802
		public Color32 completedColor = new Color32(108, 129, 139, byte.MaxValue);

		// Token: 0x040039D3 RID: 14803
		private TIObjectiveTemplate heldObjective;

		// Token: 0x040039D4 RID: 14804
		private string heldDataName;

		// Token: 0x040039D5 RID: 14805
		private TIFactionState heldFaction;
	}
}
