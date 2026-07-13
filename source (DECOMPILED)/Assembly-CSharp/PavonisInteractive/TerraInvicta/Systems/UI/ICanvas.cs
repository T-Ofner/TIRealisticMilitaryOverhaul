using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.UI
{
	// Token: 0x020009B5 RID: 2485
	public interface ICanvas
	{
		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06005D8C RID: 23948
		GameObject GameObject { get; }

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06005D8D RID: 23949
		Canvas Canvas { get; }

		// Token: 0x06005D8E RID: 23950
		void Initialize();

		// Token: 0x06005D8F RID: 23951
		void Show();

		// Token: 0x06005D90 RID: 23952
		void Hide();

		// Token: 0x06005D91 RID: 23953
		void HideNoCache();

		// Token: 0x06005D92 RID: 23954
		void Refresh();

		// Token: 0x06005D93 RID: 23955
		void RefreshScaling();

		// Token: 0x06005D94 RID: 23956
		void SetUltraWideScaling();

		// Token: 0x06005D95 RID: 23957
		bool Visible();
	}
}
