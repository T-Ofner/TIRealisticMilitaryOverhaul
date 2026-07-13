using System;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x02000044 RID: 68
	[RequireComponent(typeof(CanvasRenderer))]
	public class TMP_SelectionCaret : MaskableGraphic
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x00011AE5 File Offset: 0x0000FCE5
		public override void Cull(Rect clipRect, bool validRect)
		{
			if (validRect)
			{
				base.canvasRenderer.cull = false;
				CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
				return;
			}
			base.Cull(clipRect, validRect);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00011B05 File Offset: 0x0000FD05
		protected override void UpdateGeometry()
		{
		}
	}
}
