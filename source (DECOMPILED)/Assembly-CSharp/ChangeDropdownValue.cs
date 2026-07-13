using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000433 RID: 1075
public class ChangeDropdownValue : MonoBehaviour
{
	// Token: 0x0600163E RID: 5694 RVA: 0x00071D50 File Offset: 0x0006FF50
	public void NextOption()
	{
		int num = this.dropdown.value;
		num++;
		if (num == this.dropdown.options.Count)
		{
			num = 0;
		}
		this.dropdown.value = num;
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00071D90 File Offset: 0x0006FF90
	public void LastOption()
	{
		int num = this.dropdown.value;
		num--;
		if (num < 0)
		{
			num = this.dropdown.options.Count - 1;
		}
		this.dropdown.value = num;
	}

	// Token: 0x04001462 RID: 5218
	public Dropdown dropdown;
}
