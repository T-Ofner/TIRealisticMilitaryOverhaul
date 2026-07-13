using System;
using System.Collections;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x0200049F RID: 1183
	[AddComponentMenu("Vectrosity/VisibilityControl")]
	public class VisibilityControl : MonoBehaviour
	{
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x000904A8 File Offset: 0x0008E6A8
		public RefInt objectNumber
		{
			get
			{
				return this.m_objectNumber;
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x000904B0 File Offset: 0x0008E6B0
		public void Setup(VectorLine line, bool makeBounds)
		{
			if (makeBounds)
			{
				VectorManager.SetupBoundsMesh(base.gameObject, line);
			}
			VectorManager.VisibilitySetup(base.transform, line, out this.m_objectNumber);
			this.m_vectorLine = line;
			VectorManager.DrawArrayLine2(this.m_objectNumber.i);
			base.StartCoroutine(this.VisibilityTest());
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00090502 File Offset: 0x0008E702
		private IEnumerator VisibilityTest()
		{
			yield return null;
			yield return null;
			if (!base.GetComponent<Renderer>().isVisible)
			{
				this.m_vectorLine.active = false;
			}
			yield break;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00090511 File Offset: 0x0008E711
		private IEnumerator OnBecameVisible()
		{
			yield return new WaitForEndOfFrame();
			this.m_vectorLine.active = true;
			yield break;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00090520 File Offset: 0x0008E720
		private IEnumerator OnBecameInvisible()
		{
			yield return new WaitForEndOfFrame();
			this.m_vectorLine.active = false;
			yield break;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x0009052F File Offset: 0x0008E72F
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

		// Token: 0x06001A96 RID: 6806 RVA: 0x00090565 File Offset: 0x0008E765
		public void DontDestroyLine()
		{
			this.m_dontDestroyLine = true;
		}

		// Token: 0x04001660 RID: 5728
		private RefInt m_objectNumber;

		// Token: 0x04001661 RID: 5729
		private VectorLine m_vectorLine;

		// Token: 0x04001662 RID: 5730
		private bool m_destroyed;

		// Token: 0x04001663 RID: 5731
		private bool m_dontDestroyLine;
	}
}
