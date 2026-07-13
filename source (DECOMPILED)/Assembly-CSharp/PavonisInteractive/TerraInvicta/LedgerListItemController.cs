using System;
using System.Collections.Generic;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200082E RID: 2094
	public class LedgerListItemController : MonoBehaviour
	{
		// Token: 0x06004BB0 RID: 19376 RVA: 0x001FC3A4 File Offset: 0x001FA5A4
		private void SetEntryLine(LedgerEntryCategory category, float value, bool inactive = false, bool cost = false, bool percent = false)
		{
			this.values[category] = value;
			if (value == 0f)
			{
				this.SetEmptyLine(category);
				return;
			}
			string text;
			if (percent)
			{
				text = TIUtilities.ForceValueSign(value, false, true, "P0");
				if (inactive)
				{
					text = TIUtilities.HighlightLine(text);
				}
			}
			else
			{
				text = TIUtilities.FormatBigOrSmallNumber(value, 1, 7, 0, true, false);
				if (inactive)
				{
					text = TIUtilities.HighlightLine(text);
				}
				else if (cost)
				{
					text = TIUtilities.RedLine(text);
				}
				else
				{
					text = TIUtilities.GreenLine(text);
				}
			}
			this.ledgerEntry[(int)category].SetText(text);
		}

		// Token: 0x06004BB1 RID: 19377 RVA: 0x001FC426 File Offset: 0x001FA626
		private void SetEmptyLine(LedgerEntryCategory category)
		{
			this.values[category] = 0f;
			this.ledgerEntry[(int)category].SetText(string.Empty);
		}

		// Token: 0x06004BB2 RID: 19378 RVA: 0x001FC44C File Offset: 0x001FA64C
		private void SetListItem_Common(TIGameState state, TIDataTemplate template, TIGameState masterState, bool collapsable)
		{
			this.collapsable = collapsable;
			this.collapseButton.enabled = !collapsable;
			this.associatedState = state;
			this.associatedTemplate = template;
			this.parentGameState = masterState;
			this.indent.SetActive(collapsable);
			this.entryNameRect.sizeDelta = new Vector2((float)(collapsable ? 275 : 295), 30f);
		}

		// Token: 0x06004BB3 RID: 19379 RVA: 0x001FC4BC File Offset: 0x001FA6BC
		public void SetListItem(LedgerListItem_Data data, TIHabState hab)
		{
			this.SetListItem_Common(hab, null, null, false);
			this.entryName.SetText(data.entryName);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x001FC52C File Offset: 0x001FA72C
		public void SetListItem(LedgerListItem_Data data, TIHabModuleState habModule)
		{
			this.SetListItem_Common(habModule, null, habModule.hab, true);
			this.entryName.SetText(data.entryName);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BB5 RID: 19381 RVA: 0x001FC5A0 File Offset: 0x001FA7A0
		public void SetListItem(LedgerListItem_Data data, TIFactionState faction, int which)
		{
			this.SetListItem_Common(faction, null, null, false);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			this.entryName.SetText(data.entryName);
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x001FC610 File Offset: 0x001FA810
		public void SetListItem(LedgerListItem_Data data, TISpaceFleetState fleet)
		{
			this.SetListItem_Common(fleet, null, null, false);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			this.entryName.SetText(data.entryName);
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BB7 RID: 19383 RVA: 0x001FC680 File Offset: 0x001FA880
		public void SetListItem(LedgerListItem_Data data, TISpaceShipState ship)
		{
			this.SetListItem_Common(ship, null, ship.fleet, true);
			this.entryName.SetText(data.entryName);
			this.icon.enabled = false;
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BB8 RID: 19384 RVA: 0x001FC6E4 File Offset: 0x001FA8E4
		public void SetListItem(LedgerListItem_Data data, TINationState nation, TIFactionState faction)
		{
			this.SetListItem_Common(nation, null, faction, false);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			this.entryName.SetText(data.entryName);
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BB9 RID: 19385 RVA: 0x001FC754 File Offset: 0x001FA954
		public void SetListItem(LedgerListItem_Data data, TICouncilorState councilor)
		{
			this.SetListItem_Common(councilor, null, null, false);
			this.entryName.SetText(data.entryName);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BBA RID: 19386 RVA: 0x001FC7C4 File Offset: 0x001FA9C4
		public void SetListItem(LedgerListItem_Data data, TIOrgState org)
		{
			this.SetListItem_Common(org, null, org.hasCouncilor ? org.assignedCouncilor.ref_gameState : org.unassignedCouncil.ref_gameState, true);
			this.entryName.SetText(data.entryName);
			this.icon.sprite = data.entryIconSprite;
			this.icon.enabled = true;
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BBB RID: 19387 RVA: 0x001FC850 File Offset: 0x001FAA50
		public void SetListItem(LedgerListItem_Data data, TITraitTemplate trait, TICouncilorState councilor)
		{
			this.SetListItem_Common(null, trait, councilor, true);
			this.entryName.SetText(data.entryName);
			this.icon.enabled = false;
			for (int i = 0; i < this.ledgerEntry.Length; i++)
			{
				this.ledgerEntry[i].SetText(data.ledgerValueText[i]);
			}
		}

		// Token: 0x06004BBC RID: 19388 RVA: 0x001FC8AC File Offset: 0x001FAAAC
		public void OnClickTextButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.parentController.LedgerCollapseListItem(this.associatedState);
		}

		// Token: 0x06004BBD RID: 19389 RVA: 0x001FC8CC File Offset: 0x001FAACC
		public void OnClickIconButton()
		{
			TIGameState tigameState = this.associatedState ?? this.parentGameState;
			if (!TIGameState.Valid(tigameState))
			{
				return;
			}
			SoundEffectController.PlaySelectSound(tigameState);
			if (tigameState.isHabState || tigameState.isHabModuleState)
			{
				GameControl.eventManager.TriggerEvent(new HabDetailRequested(tigameState.ref_hab, true), null, Array.Empty<object>());
				return;
			}
			if (tigameState.isCouncilorState || tigameState.isOrgState)
			{
				GameControl.eventManager.TriggerEvent(new CouncilorDetailRequested(tigameState.ref_councilor), null, Array.Empty<object>());
				return;
			}
			this.parentController.CloseInfoScreen(false);
			TIUtilities.GotoGameState(tigameState, true, true, true, true, false, -1f);
		}

		// Token: 0x04002D4F RID: 11599
		public GameObject indent;

		// Token: 0x04002D50 RID: 11600
		public Image icon;

		// Token: 0x04002D51 RID: 11601
		public TMP_Text entryName;

		// Token: 0x04002D52 RID: 11602
		public RectTransform entryNameRect;

		// Token: 0x04002D53 RID: 11603
		public bool collapsable;

		// Token: 0x04002D54 RID: 11604
		[fsIgnore]
		public TIGameState associatedState;

		// Token: 0x04002D55 RID: 11605
		[fsIgnore]
		public TIDataTemplate associatedTemplate;

		// Token: 0x04002D56 RID: 11606
		[fsIgnore]
		public TIGameState parentGameState;

		// Token: 0x04002D57 RID: 11607
		public TMP_Text[] ledgerEntry;

		// Token: 0x04002D58 RID: 11608
		[fsIgnore]
		public Dictionary<LedgerEntryCategory, float> values = new Dictionary<LedgerEntryCategory, float>();

		// Token: 0x04002D59 RID: 11609
		public Button collapseButton;

		// Token: 0x04002D5A RID: 11610
		public CouncilGridController parentController;
	}
}
