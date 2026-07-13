using System;
using ModelShark;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000420 RID: 1056
public class FleetsScreenFleetOperationGridItemController : MonoBehaviour
{
	// Token: 0x06001600 RID: 5632 RVA: 0x000701F0 File Offset: 0x0006E3F0
	public void SetGridItem(IOperation op)
	{
		GameControl.assetLoader.LoadAssetForImageAssignment(op.GetOperationIconImagePath_Off(), this.operationIcon);
		this.tooltip.SetDelegate("BodyText", () => op.GetDisplayName());
	}

	// Token: 0x040013E5 RID: 5093
	public Image operationIcon;

	// Token: 0x040013E6 RID: 5094
	public TooltipTrigger tooltip;
}
