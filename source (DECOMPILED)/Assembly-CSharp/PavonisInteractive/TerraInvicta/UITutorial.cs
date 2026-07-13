using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008FC RID: 2300
	[Serializable]
	public class UITutorial
	{
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x060057E1 RID: 22497 RVA: 0x00283614 File Offset: 0x00281814
		public GameObject FallbackTargetElement
		{
			get
			{
				if (this.fallbackTargetElements == null || this.fallbackTargetElements.Count == 0)
				{
					return null;
				}
				return this.fallbackTargetElements.FirstOrDefault<GameObject>((GameObject go) => go != null && go.activeInHierarchy);
			}
		}

		// Token: 0x04003F7D RID: 16253
		public string tipLOCName;

		// Token: 0x04003F7E RID: 16254
		public string tipLOCDesc;

		// Token: 0x04003F7F RID: 16255
		public GameObject targetElement;

		// Token: 0x04003F80 RID: 16256
		public UITutorialActionType tipAction;

		// Token: 0x04003F81 RID: 16257
		public bool disableHighlightBlocker;

		// Token: 0x04003F82 RID: 16258
		public TutorialTip.ArrowDirection arrowDirectionOverride;

		// Token: 0x04003F83 RID: 16259
		public List<GameObject> fallbackTargetElements;

		// Token: 0x04003F84 RID: 16260
		public Sprite tutorialImage;

		// Token: 0x04003F85 RID: 16261
		public List<int> controlIDs;
	}
}
