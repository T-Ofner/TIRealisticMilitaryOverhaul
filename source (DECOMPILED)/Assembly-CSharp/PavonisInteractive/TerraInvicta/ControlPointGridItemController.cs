using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000885 RID: 2181
	public class ControlPointGridItemController : MonoBehaviour
	{
		// Token: 0x0600516A RID: 20842 RVA: 0x0023B690 File Offset: 0x00239890
		public void SetGridItem(NationInfoController controller, TINationState nationState, TIControlPoint controlPoint, Image flagImage)
		{
			this.controller = controller;
			this.CPButton.interactable = false;
			this.toHitText.enabled = false;
			this.controlPoint = controlPoint;
			int numArmiesAtControlPoint = nationState.GetNumArmiesAtControlPoint(controlPoint.positionInNation);
			if (numArmiesAtControlPoint > 0)
			{
				this.armyPanel.SetActive(true);
				this.armyImage.enabled = true;
				if (numArmiesAtControlPoint > 1)
				{
					this.armyCount.SetText(numArmiesAtControlPoint.ToString());
					this.armyCount.enabled = true;
				}
				else
				{
					this.armyCount.enabled = false;
				}
			}
			else
			{
				this.armyPanel.SetActive(false);
			}
			this.crackdownStatusPanel.enabled = controlPoint.benefitsDisabled;
			this.defendStatusPanel.enabled = controlPoint.defended;
			this.executiveStatusPanel.enabled = controlPoint.executive;
			this.controlPointImage.sprite = controlPoint.GetIcon(true, true);
			this.controlPointImage.enabled = true;
			if (!controlPoint.owned)
			{
				this.controlPointImage.color = controlPoint.nation.template.UIColor;
				this.controlPointTooltip.SetImage("Icon", flagImage.sprite);
			}
			else
			{
				this.controlPointImage.color = Color.white;
				this.controlPointTooltip.SetImage("Icon", this.controlPointImage.sprite);
			}
			this.controlPointTooltip.SetDelegate("BodyText", () => NationInfoController.ControlPointTooltip(nationState, controlPoint));
			this.controlPointTooltip.enabled = true;
			base.enabled = true;
			this.SetControlPointButton();
		}

		// Token: 0x0600516B RID: 20843 RVA: 0x0023B85C File Offset: 0x00239A5C
		private void SetControlPointButton()
		{
			if (GeneralControlsController.CurrentValidTarget(this.controlPoint) || (this.controller.targetingNeutralCP && GeneralControlsController.CurrentValidTarget(this.controlPoint.nation) && this.controlPoint.nextOpenControlPoint))
			{
				this.CPButton.enabled = true;
				this.CPButton.interactable = true;
				string text = "0%";
				if (this.controller.targetingOwnedCPs)
				{
					text = this.controller.currentMission.resolutionMethod.GetSuccessChanceString(this.controller.currentMission, this.controller.currentMissionCouncilor, this.controlPoint, 0f, false, 2);
				}
				else if (this.controller.targetingNeutralCP)
				{
					text = this.controller.currentMission.resolutionMethod.GetSuccessChanceString(this.controller.currentMission, this.controller.currentMissionCouncilor, this.controlPoint.nation, 0f, false, 2);
				}
				this.toHitText.enabled = true;
				this.toHitText.SetText(text);
				return;
			}
			this.CPButton.interactable = false;
			this.toHitText.enabled = false;
		}

		// Token: 0x0600516C RID: 20844 RVA: 0x0023B990 File Offset: 0x00239B90
		public void DisableControlPoint()
		{
			this.controlPointTooltip.enabled = false;
			this.crackdownStatusPanel.enabled = false;
			this.defendStatusPanel.enabled = false;
			this.executiveStatusPanel.enabled = false;
			this.controlPointImage.enabled = false;
			this.armyPanel.SetActive(false);
			this.CPButton.interactable = false;
			this.toHitText.enabled = false;
		}

		// Token: 0x0600516D RID: 20845 RVA: 0x0023B9FD File Offset: 0x00239BFD
		public void OnControlPointButtonClicked()
		{
			SoundEffectController.PlaySelectSound(this.controlPoint);
			GameControl.eventManager.TriggerEvent(new ControlPointTargetSelected(this.controlPoint), null, Array.Empty<object>());
		}

		// Token: 0x040035FE RID: 13822
		private NationInfoController controller;

		// Token: 0x040035FF RID: 13823
		private TIControlPoint controlPoint;

		// Token: 0x04003600 RID: 13824
		public GameObject armyPanel;

		// Token: 0x04003601 RID: 13825
		public TMP_Text armyCount;

		// Token: 0x04003602 RID: 13826
		public Image crackdownStatusPanel;

		// Token: 0x04003603 RID: 13827
		public Image defendStatusPanel;

		// Token: 0x04003604 RID: 13828
		public Image executiveStatusPanel;

		// Token: 0x04003605 RID: 13829
		public TooltipTrigger controlPointTooltip;

		// Token: 0x04003606 RID: 13830
		public Image controlPointImage;

		// Token: 0x04003607 RID: 13831
		public Image armyImage;

		// Token: 0x04003608 RID: 13832
		public Button CPButton;

		// Token: 0x04003609 RID: 13833
		public TMP_Text toHitText;
	}
}
