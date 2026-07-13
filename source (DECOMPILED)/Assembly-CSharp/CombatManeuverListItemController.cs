using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000430 RID: 1072
public class CombatManeuverListItemController : MonoBehaviour
{
	// Token: 0x06001637 RID: 5687 RVA: 0x0007185F File Offset: 0x0006FA5F
	public void SetListItem(Sprite icon)
	{
		this.maneuverIcon.sprite = icon;
	}

	// Token: 0x04001461 RID: 5217
	public Image maneuverIcon;
}
