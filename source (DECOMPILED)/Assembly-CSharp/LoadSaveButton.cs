using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000410 RID: 1040
public class LoadSaveButton : MonoBehaviour
{
	// Token: 0x06001534 RID: 5428 RVA: 0x00068B60 File Offset: 0x00066D60
	public void SetSaveFileInfo(SaveFile saveFileEntry)
	{
		this.nameLabel.text = saveFileEntry.name;
		this.dateLabel.text = saveFileEntry.dateTime.ToShortDateString();
		this.timeLabel.text = saveFileEntry.dateTime.ToLongTimeString();
		this.saveInfo = saveFileEntry;
	}

	// Token: 0x04001259 RID: 4697
	public Button button;

	// Token: 0x0400125A RID: 4698
	public TMP_Text nameLabel;

	// Token: 0x0400125B RID: 4699
	public TMP_Text dateLabel;

	// Token: 0x0400125C RID: 4700
	public TMP_Text timeLabel;

	// Token: 0x0400125D RID: 4701
	public SaveFile saveInfo;
}
