using System;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x0200048E RID: 1166
	[AddComponentMenu("Vectrosity/BrightnessControl")]
	public class BrightnessControl : MonoBehaviour
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x0008093B File Offset: 0x0007EB3B
		public RefInt objectNumber
		{
			get
			{
				return this.m_objectNumber;
			}
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x00080944 File Offset: 0x0007EB44
		public void Setup(VectorLine line, bool m_useLine)
		{
			this.m_objectNumber = new RefInt(0);
			VectorManager.CheckDistanceSetup(base.transform, line, line.color, this.m_objectNumber);
			VectorManager.SetDistanceColor(this.m_objectNumber.i);
			if (m_useLine)
			{
				this.m_useLine = true;
				this.m_vectorLine = line;
			}
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x00080996 File Offset: 0x0007EB96
		public void SetUseLine(bool useLine)
		{
			this.m_useLine = useLine;
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x0008099F File Offset: 0x0007EB9F
		private void OnBecameVisible()
		{
			VectorManager.SetOldDistance(this.m_objectNumber.i, -1);
			VectorManager.SetDistanceColor(this.m_objectNumber.i);
			if (!this.m_useLine)
			{
				return;
			}
			this.m_vectorLine.active = true;
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000809D7 File Offset: 0x0007EBD7
		public void OnBecameInvisible()
		{
			if (!this.m_useLine)
			{
				return;
			}
			this.m_vectorLine.active = false;
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000809EE File Offset: 0x0007EBEE
		private void OnDestroy()
		{
			if (this.m_destroyed)
			{
				return;
			}
			this.m_destroyed = true;
			VectorManager.DistanceRemove(this.m_objectNumber.i);
			if (this.m_useLine)
			{
				VectorLine.Destroy(ref this.m_vectorLine);
			}
		}

		// Token: 0x040015BD RID: 5565
		private RefInt m_objectNumber;

		// Token: 0x040015BE RID: 5566
		private VectorLine m_vectorLine;

		// Token: 0x040015BF RID: 5567
		private bool m_useLine;

		// Token: 0x040015C0 RID: 5568
		private bool m_destroyed;
	}
}
