using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200043C RID: 1084
public class Keybind_UIMenuObject : MonoBehaviour
{
	// Token: 0x0600169B RID: 5787 RVA: 0x00074502 File Offset: 0x00072702
	private void Start()
	{
		if (!this.editable)
		{
			this.editButton.interactable = false;
			this.LoadLocalizedText();
			Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x0007452F File Offset: 0x0007272F
	public void LoadLocalizedText()
	{
		this.currentKeybindName.text = Loc.T(this.displayText);
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x00074547 File Offset: 0x00072747
	public void ClickedNewKeybind()
	{
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		this.currentKeybindText.text = "...";
		this.waitingForNewKey = true;
		TIInputManager.waitingForKeybind = true;
		TIInputManager.currentRebind = this;
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x00074578 File Offset: 0x00072778
	public void OnClickRemoveKeybind()
	{
		TIInputManager.RemoveKeyBind(this);
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00074580 File Offset: 0x00072780
	private void OnLanguageChangedEvent()
	{
		this.LoadLocalizedText();
		Loc.SwapFonts(base.gameObject);
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00074593 File Offset: 0x00072793
	private void OnDestroy()
	{
		Loc.OnLanguageChangedEvent -= this.OnLanguageChangedEvent;
	}

	// Token: 0x040014D2 RID: 5330
	[Tooltip("This is the localization text key path")]
	public string displayText;

	// Token: 0x040014D3 RID: 5331
	public TextMeshProUGUI currentKeybindText;

	// Token: 0x040014D4 RID: 5332
	public TextMeshProUGUI currentKeybindName;

	// Token: 0x040014D5 RID: 5333
	public bool waitingForNewKey;

	// Token: 0x040014D6 RID: 5334
	public int keybindIndex;

	// Token: 0x040014D7 RID: 5335
	public bool editable = true;

	// Token: 0x040014D8 RID: 5336
	public Button editButton;
}
