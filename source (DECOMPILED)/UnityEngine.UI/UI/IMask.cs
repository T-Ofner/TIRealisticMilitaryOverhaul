using System;
using System.ComponentModel;

namespace UnityEngine.UI
{
	// Token: 0x02000015 RID: 21
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Not supported anymore.", true)]
	public interface IMask
	{
		// Token: 0x0600010E RID: 270
		bool Enabled();

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600010F RID: 271
		RectTransform rectTransform { get; }
	}
}
