using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x02000491 RID: 1169
	[AddComponentMenu("Vectrosity/LineManager")]
	public class LineManager : MonoBehaviour
	{
		// Token: 0x06001905 RID: 6405 RVA: 0x00080A84 File Offset: 0x0007EC84
		private void Awake()
		{
			this.Initialize();
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x00080A8C File Offset: 0x0007EC8C
		private void Initialize()
		{
			LineManager.lines = new List<VectorLine>();
			LineManager.transforms = new List<Transform>();
			LineManager.lineCount = 0;
			base.enabled = false;
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x00080AB0 File Offset: 0x0007ECB0
		public void AddLine(VectorLine vectorLine, Transform thisTransform, float time)
		{
			if (time > 0f)
			{
				base.StartCoroutine(this.DisableLine(vectorLine, time, false));
			}
			for (int i = 0; i < LineManager.lineCount; i++)
			{
				if (vectorLine == LineManager.lines[i])
				{
					return;
				}
			}
			LineManager.lines.Add(vectorLine);
			LineManager.transforms.Add(thisTransform);
			if (++LineManager.lineCount == 1)
			{
				base.enabled = true;
			}
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00080B21 File Offset: 0x0007ED21
		public void DisableLine(VectorLine vectorLine, float time)
		{
			base.StartCoroutine(this.DisableLine(vectorLine, time, false));
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x00080B33 File Offset: 0x0007ED33
		private IEnumerator DisableLine(VectorLine vectorLine, float time, bool remove)
		{
			yield return new WaitForSeconds(time);
			if (remove)
			{
				this.RemoveLine(vectorLine);
			}
			else
			{
				this.RemoveLine(vectorLine);
				VectorLine.Destroy(ref vectorLine);
			}
			vectorLine = null;
			yield break;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x00080B58 File Offset: 0x0007ED58
		private void LateUpdate()
		{
			if (!VectorLine.camTransformExists)
			{
				return;
			}
			for (int i = 0; i < LineManager.lineCount; i++)
			{
				if (LineManager.lines[i].rectTransform != null)
				{
					LineManager.lines[i].Draw3D();
				}
				else
				{
					this.RemoveLine(i--);
				}
			}
			if (VectorLine.CameraHasMoved())
			{
				VectorManager.DrawArrayLines();
			}
			VectorLine.UpdateCameraInfo();
			VectorManager.DrawArrayLines2();
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00080BC8 File Offset: 0x0007EDC8
		private void RemoveLine(int i)
		{
			LineManager.lines.RemoveAt(i);
			LineManager.transforms.RemoveAt(i);
			LineManager.lineCount--;
			this.DisableIfUnused();
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00080BF4 File Offset: 0x0007EDF4
		public void RemoveLine(VectorLine vectorLine)
		{
			for (int i = 0; i < LineManager.lineCount; i++)
			{
				if (vectorLine == LineManager.lines[i])
				{
					this.RemoveLine(i);
					return;
				}
			}
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x00080C27 File Offset: 0x0007EE27
		public void DisableIfUnused()
		{
			if (!this.destroyed && LineManager.lineCount == 0 && VectorManager.arrayCount == 0 && VectorManager.arrayCount2 == 0)
			{
				base.enabled = false;
			}
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x00080C4D File Offset: 0x0007EE4D
		public void EnableIfUsed()
		{
			if (VectorManager.arrayCount == 1 || VectorManager.arrayCount2 == 1)
			{
				base.enabled = true;
			}
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x00080C66 File Offset: 0x0007EE66
		public void StartCheckDistance()
		{
			base.InvokeRepeating("CheckDistance", 0.01f, VectorManager.distanceCheckFrequency);
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x00080C7D File Offset: 0x0007EE7D
		private void CheckDistance()
		{
			VectorManager.CheckDistance();
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x00080C84 File Offset: 0x0007EE84
		private void OnDestroy()
		{
			this.destroyed = true;
		}

		// Token: 0x040015CA RID: 5578
		private static List<VectorLine> lines;

		// Token: 0x040015CB RID: 5579
		private static List<Transform> transforms;

		// Token: 0x040015CC RID: 5580
		private static int lineCount;

		// Token: 0x040015CD RID: 5581
		private bool destroyed;
	}
}
