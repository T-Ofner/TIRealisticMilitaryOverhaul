using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D7 RID: 2263
	public class ContentBasedPivotSelector : MonoBehaviour
	{
		// Token: 0x06005718 RID: 22296 RVA: 0x0027F64C File Offset: 0x0027D84C
		private void LateUpdate()
		{
			this.content.pivot = ((this.content.sizeDelta.y < 0f) ? new Vector2(0.5f, this.defaultPivot) : new Vector2(0.5f, this.overflowPivot));
		}

		// Token: 0x04003EB1 RID: 16049
		public RectTransform content;

		// Token: 0x04003EB2 RID: 16050
		[Range(0f, 1f)]
		public float defaultPivot;

		// Token: 0x04003EB3 RID: 16051
		[Range(0f, 1f)]
		public float overflowPivot;
	}
}
