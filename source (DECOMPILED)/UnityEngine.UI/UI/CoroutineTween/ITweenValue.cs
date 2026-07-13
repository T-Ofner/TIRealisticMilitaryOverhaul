using System;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x02000048 RID: 72
	internal interface ITweenValue
	{
		// Token: 0x060004DA RID: 1242
		void TweenValue(float floatPercentage);

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004DB RID: 1243
		bool ignoreTimeScale { get; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004DC RID: 1244
		float duration { get; }

		// Token: 0x060004DD RID: 1245
		bool ValidTarget();
	}
}
