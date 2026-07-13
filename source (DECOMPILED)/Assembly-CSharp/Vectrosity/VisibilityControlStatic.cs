using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x020004A1 RID: 1185
	[AddComponentMenu("Vectrosity/VisibilityControlStatic")]
	public class VisibilityControlStatic : MonoBehaviour
	{
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000905F0 File Offset: 0x0008E7F0
		public RefInt objectNumber
		{
			get
			{
				return this.m_objectNumber;
			}
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x000905F8 File Offset: 0x0008E7F8
		public void Setup(VectorLine line, bool makeBounds)
		{
			if (makeBounds)
			{
				VectorManager.SetupBoundsMesh(base.gameObject, line);
			}
			this.m_originalMatrix = base.transform.localToWorldMatrix;
			List<Vector3> list = new List<Vector3>(line.points3);
			for (int i = 0; i < list.Count; i++)
			{
				list[i] = this.m_originalMatrix.MultiplyPoint3x4(list[i]);
			}
			line.points3 = list;
			this.m_vectorLine = line;
			VectorManager.VisibilityStaticSetup(line, out this.m_objectNumber);
			base.StartCoroutine(this.WaitCheck());
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00090682 File Offset: 0x0008E882
		private IEnumerator WaitCheck()
		{
			VectorManager.DrawArrayLine(this.m_objectNumber.i);
			yield return null;
			yield return null;
			if (!base.GetComponent<Renderer>().isVisible)
			{
				this.m_vectorLine.active = false;
			}
			yield break;
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00090691 File Offset: 0x0008E891
		private void OnBecameVisible()
		{
			this.m_vectorLine.active = true;
			VectorManager.DrawArrayLine(this.m_objectNumber.i);
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x000906AF File Offset: 0x0008E8AF
		private void OnBecameInvisible()
		{
			this.m_vectorLine.active = false;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000906BD File Offset: 0x0008E8BD
		private void OnDestroy()
		{
			if (this.m_destroyed)
			{
				return;
			}
			this.m_destroyed = true;
			VectorManager.VisibilityStaticRemove(this.m_objectNumber.i);
			if (this.m_dontDestroyLine)
			{
				return;
			}
			VectorLine.Destroy(ref this.m_vectorLine);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000906F3 File Offset: 0x0008E8F3
		public void DontDestroyLine()
		{
			this.m_dontDestroyLine = true;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000906FC File Offset: 0x0008E8FC
		public Matrix4x4 GetMatrix()
		{
			return this.m_originalMatrix;
		}

		// Token: 0x04001668 RID: 5736
		private RefInt m_objectNumber;

		// Token: 0x04001669 RID: 5737
		private VectorLine m_vectorLine;

		// Token: 0x0400166A RID: 5738
		private bool m_destroyed;

		// Token: 0x0400166B RID: 5739
		private bool m_dontDestroyLine;

		// Token: 0x0400166C RID: 5740
		private Matrix4x4 m_originalMatrix;
	}
}
