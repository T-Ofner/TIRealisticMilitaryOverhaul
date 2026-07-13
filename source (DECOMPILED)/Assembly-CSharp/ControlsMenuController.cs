using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;

// Token: 0x0200043A RID: 1082
public class ControlsMenuController : MonoBehaviour
{
	// Token: 0x0600167C RID: 5756 RVA: 0x0007317F File Offset: 0x0007137F
	private void Start()
	{
		this.RefreshKeybindings();
		this.LoadLocalizedText();
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00073190 File Offset: 0x00071390
	public void RefreshKeybindings()
	{
		for (int i = 0; i < this.keybindList.Count; i++)
		{
			this.keybindList[i].currentKeybindText.text = TIUtilities.CombineStrings(new string[]
			{
				(TIInputManager.keyBindingModifiers[i] == KeyCode.None) ? "" : TIUtilities.CombineStrings(new string[]
				{
					TIInputManager.keyBindingModifiers[i].ToString(),
					"+"
				}),
				TIInputManager.GetKeybind(i)
			});
			this.keybindList[i].keybindIndex = i;
		}
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x0007323C File Offset: 0x0007143C
	public void LoadLocalizedText()
	{
		this.keybindTitleText.text = Loc.T("UI.Options.KeybindTitle");
		this.restoreDefaultsText.text = Loc.T("UI.Options.KeybindRestoreDefault");
		foreach (Keybind_UIMenuObject keybind_UIMenuObject in this.keybindList)
		{
			keybind_UIMenuObject.LoadLocalizedText();
		}
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x000732B8 File Offset: 0x000714B8
	public void OnClickRestoreDefaults()
	{
		TIInputManager.ResetKeybindsToDefault();
		this.RefreshKeybindings();
		TIPlayerProfileManager.SavePlayerConfig();
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
	}

	// Token: 0x04001496 RID: 5270
	public GameObject keybindGrid;

	// Token: 0x04001497 RID: 5271
	public List<Keybind_UIMenuObject> keybindList = new List<Keybind_UIMenuObject>();

	// Token: 0x04001498 RID: 5272
	public TextMeshProUGUI keybindTitleText;

	// Token: 0x04001499 RID: 5273
	public TextMeshProUGUI restoreDefaultsText;
}
