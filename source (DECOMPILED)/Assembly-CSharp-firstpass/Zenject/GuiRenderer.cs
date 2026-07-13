using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000126 RID: 294
	public class GuiRenderer : MonoBehaviour
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x00011410 File Offset: 0x0000F610
		[Inject]
		private void Construct(GuiRenderableManager renderableManager)
		{
			this._renderableManager = renderableManager;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00011419 File Offset: 0x0000F619
		public void OnGUI()
		{
			this._renderableManager.OnGui();
		}

		// Token: 0x0400018E RID: 398
		private GuiRenderableManager _renderableManager;
	}
}
