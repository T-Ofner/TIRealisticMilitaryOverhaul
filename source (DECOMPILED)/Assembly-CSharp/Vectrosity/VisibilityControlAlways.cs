using System;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x020004A0 RID: 1184
	[AddComponentMenu("Vectrosity/VisibilityControlAlways")]
	public class VisibilityControlAlways : MonoBehaviour
	{
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x00090576 File Offset: 0x0008E776
		public RefInt objectNumber
		{
			get
			{
				return this.m_objectNumber;
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0009057E File Offset: 0x0008E77E
		public void Setup(VectorLine line)
		{
			VectorManager.VisibilitySetup(base.transform, line, out this.m_objectNumber);
			VectorManager.DrawArrayLine2(this.m_objectNumber.i);
			this.m_vectorLine = line;
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x000905A9 File Offset: 0x0008E7A9
		private void OnDestroy()
		{
			if (this.m_destroyed)
			{
				return;
			}
			this.m_destroyed = true;
			VectorManager.VisibilityRemove(this.m_objectNumber.i);
			if (this.m_dontDestroyLine)
			{
				return;
			}
			VectorLine.Destroy(ref this.m_vectorLine);
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x000905DF File Offset: 0x0008E7DF
		public void DontDestroyLine()
		{
			this.m_dontDestroyLine = true;
		}

		// Token: 0x04001664 RID: 5732
		private RefInt m_objectNumber;

		// Token: 0x04001665 RID: 5733
		private VectorLine m_vectorLine;

		// Token: 0x04001666 RID: 5734
		private bool m_destroyed;

		// Token: 0x04001667 RID: 5735
		private bool m_dontDestroyLine;
	}
}
