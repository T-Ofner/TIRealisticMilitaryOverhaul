using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B3 RID: 2227
	public class SavingFailedDialog : MonoBehaviour
	{
		// Token: 0x060054F7 RID: 21751 RVA: 0x00269289 File Offset: 0x00267489
		private void Awake()
		{
			this.HeaderText.text = Loc.T("UI.Save.Failed.Header");
			this.OkButtonText.text = Loc.T("UI.Save.Failed.Confirm");
		}

		// Token: 0x060054F8 RID: 21752 RVA: 0x002692B5 File Offset: 0x002674B5
		public void Show(string errorMessage)
		{
			base.gameObject.SetActive(true);
			this.MessageText.text = errorMessage;
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x002692CF File Offset: 0x002674CF
		public void Close()
		{
			base.gameObject.SetActive(false);
			this.overlay.SetActive(false);
		}

		// Token: 0x04003B36 RID: 15158
		public TMP_Text HeaderText;

		// Token: 0x04003B37 RID: 15159
		public TMP_Text MessageText;

		// Token: 0x04003B38 RID: 15160
		public TMP_Text OkButtonText;

		// Token: 0x04003B39 RID: 15161
		public GameObject overlay;
	}
}
