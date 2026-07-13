using System;
using PavonisInteractive.TerraInvicta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200043D RID: 1085
public class UITextLocalizer : MonoBehaviour
{
	// Token: 0x060016A2 RID: 5794 RVA: 0x000745B5 File Offset: 0x000727B5
	private void Start()
	{
		this.LocalizeText(this.displayText);
		Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x000745D4 File Offset: 0x000727D4
	public void LocalizeText(string locString)
	{
		TextMeshProUGUI textMeshProUGUI;
		if (base.TryGetComponent<TextMeshProUGUI>(out textMeshProUGUI))
		{
			textMeshProUGUI.text = Loc.T(locString);
		}
		Text text;
		if (base.TryGetComponent<Text>(out text))
		{
			text.text = Loc.T(locString);
		}
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x0007460D File Offset: 0x0007280D
	private void OnLanguageChangedEvent()
	{
		this.LocalizeText(this.displayText);
		Loc.SwapFonts(base.gameObject);
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x00074626 File Offset: 0x00072826
	private void OnDestroy()
	{
		Loc.OnLanguageChangedEvent -= this.OnLanguageChangedEvent;
	}

	// Token: 0x040014D9 RID: 5337
	[Tooltip("This is the localization text key path")]
	public string displayText;

	// Token: 0x040014DA RID: 5338
	[Tooltip("Only needed for the main menu")]
	public bool updateOnLanguageChange;
}
