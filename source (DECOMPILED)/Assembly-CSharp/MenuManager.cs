using System;
using UnityEngine;

// Token: 0x02000436 RID: 1078
public class MenuManager : MonoBehaviour
{
	// Token: 0x0600164C RID: 5708 RVA: 0x00071F38 File Offset: 0x00070138
	public void ShowMenu(Menu menu)
	{
		if (this.currentMenu != null)
		{
			this.HideMenu();
			if (this.currentMenu == menu)
			{
				this.currentMenu = null;
				return;
			}
		}
		this.currentMenu = menu;
		this.currentMenu.Open();
		this.currentMenu.IsOpen = true;
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x00071F8D File Offset: 0x0007018D
	public void HideMenu()
	{
		if (this.currentMenu != null)
		{
			Menu menu = this.currentMenu;
			this.currentMenu = null;
			menu.Close();
			menu.IsOpen = false;
		}
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x00071FB6 File Offset: 0x000701B6
	private void OnDisable()
	{
		this.hiddenMenu = this.currentMenu;
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x00071FC4 File Offset: 0x000701C4
	private void OnEnable()
	{
		if (this.hiddenMenu != null)
		{
			this.ShowMenu(this.hiddenMenu);
		}
	}

	// Token: 0x04001466 RID: 5222
	public Menu startMenu;

	// Token: 0x04001467 RID: 5223
	public Menu currentMenu;

	// Token: 0x04001468 RID: 5224
	private Menu hiddenMenu;
}
