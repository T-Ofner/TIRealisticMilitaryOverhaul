using System;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A6 RID: 2214
	public class OperationButtonController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x060053C0 RID: 21440 RVA: 0x0025D48F File Offset: 0x0025B68F
		public void Init(OperationCanvasController controller)
		{
			this.controller = controller;
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x0025D498 File Offset: 0x0025B698
		public void SetOperationData(IOperation operation, TIGameState actingState, bool buttonInteractible, TIGameState baseTarget = null)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(operation.GetOperationIconImagePath_Off(), this.foregroundImage);
			this.interactable = buttonInteractible;
			base.GetComponentInChildren<Button>().interactable = this.interactable;
			this.operationType = operation;
			if (this.operationType is DeployArmyOperation_OpenTarget)
			{
				this.operationType = new DeployArmyOperation_OpenTarget(true);
			}
			else if (this.operationType is DeployArmiesOperation)
			{
				this.operationType = new DeployArmiesOperation(true);
			}
			if (this.highlightImage != null)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(operation.GetOperationIconImagePath_On(), this.highlightImage);
				SpriteState spriteState = base.GetComponentInChildren<Button>().spriteState;
				spriteState.highlightedSprite = this.highlightImage.sprite;
				spriteState.pressedSprite = this.highlightImage.sprite;
				this.foregroundImage.color = (base.GetComponentInChildren<Button>().interactable ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.2f));
				spriteState.disabledSprite = this.foregroundImage.sprite;
				base.GetComponentInChildren<Button>().spriteState = spriteState;
			}
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x0025D5CF File Offset: 0x0025B7CF
		public void OnButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OptionSelect", false, false);
			this.controller.OnOperationSelected(this, null);
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x0025D5EA File Offset: 0x0025B7EA
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.interactable)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverActionIcon", false, false);
			}
			this.controller.OnOperationPointerEnter(this);
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x0025D60C File Offset: 0x0025B80C
		public void OnPointerExit(PointerEventData eventData)
		{
			this.controller.OnOperationPointerExit(this);
		}

		// Token: 0x040039F7 RID: 14839
		public Image foregroundImage;

		// Token: 0x040039F8 RID: 14840
		public Image highlightImage;

		// Token: 0x040039F9 RID: 14841
		private OperationCanvasController controller;

		// Token: 0x040039FA RID: 14842
		public IOperation operationType;

		// Token: 0x040039FB RID: 14843
		public bool interactable;
	}
}
