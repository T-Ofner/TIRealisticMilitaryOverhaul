using System;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x02000050 RID: 80
	public interface ITextElement
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003B5 RID: 949
		Material sharedMaterial { get; }

		// Token: 0x060003B6 RID: 950
		void Rebuild(CanvasUpdate update);

		// Token: 0x060003B7 RID: 951
		int GetInstanceID();
	}
}
