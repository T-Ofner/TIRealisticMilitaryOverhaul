using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000827 RID: 2087
	public class CalendarItemListItemController : MonoBehaviour
	{
		// Token: 0x06004AD9 RID: 19161 RVA: 0x001F2E28 File Offset: 0x001F1028
		public void UpdateListItem(CalendarDayGridItemController parent, string itemText, TIDateTime dateTime, bool alarm, string flag1Path = "", string flag2Path = "", string iconPath = "")
		{
			this.parentItem = parent;
			this.dateTime = dateTime;
			this.alarm = alarm;
			this.calendarItem.SetText(itemText);
			if (flag1Path != string.Empty)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(flag1Path, this.flag1);
				this.flag1.gameObject.SetActive(true);
			}
			else
			{
				this.flag1.gameObject.SetActive(false);
			}
			if (flag2Path != string.Empty)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(flag2Path, this.flag2);
				this.flag2.gameObject.SetActive(true);
			}
			else
			{
				this.flag2.gameObject.SetActive(false);
			}
			if (iconPath != string.Empty)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(iconPath, this.icon);
				this.icon.gameObject.SetActive(true);
			}
			else
			{
				this.icon.gameObject.SetActive(false);
			}
			this.button.interactable = !alarm;
		}

		// Token: 0x06004ADA RID: 19162 RVA: 0x001F2F33 File Offset: 0x001F1133
		public void OnButtonPressed()
		{
			this.parentItem.OnItemButtonClicked(this.dateTime, this.calendarItem.text);
		}

		// Token: 0x06004ADB RID: 19163 RVA: 0x001F2F51 File Offset: 0x001F1151
		private void OnEnable()
		{
			this.calHLG.enabled = true;
		}

		// Token: 0x06004ADC RID: 19164 RVA: 0x001F2F5F File Offset: 0x001F115F
		private void OnDisable()
		{
			this.calHLG.enabled = false;
		}

		// Token: 0x04002B70 RID: 11120
		private CalendarDayGridItemController parentItem;

		// Token: 0x04002B71 RID: 11121
		private TIDateTime dateTime;

		// Token: 0x04002B72 RID: 11122
		public TMP_Text calendarItem;

		// Token: 0x04002B73 RID: 11123
		public Image flag1;

		// Token: 0x04002B74 RID: 11124
		public Image flag2;

		// Token: 0x04002B75 RID: 11125
		public Image icon;

		// Token: 0x04002B76 RID: 11126
		public Button button;

		// Token: 0x04002B77 RID: 11127
		private bool alarm;

		// Token: 0x04002B78 RID: 11128
		public HorizontalLayoutGroup calHLG;
	}
}
