using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000072 RID: 114
	public abstract class UIBehaviour : MonoBehaviour
	{
		// Token: 0x06000638 RID: 1592 RVA: 0x0001A898 File Offset: 0x00018A98
		protected virtual void Awake()
		{
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001A89A File Offset: 0x00018A9A
		protected virtual void OnEnable()
		{
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001A89C File Offset: 0x00018A9C
		protected virtual void Start()
		{
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001A89E File Offset: 0x00018A9E
		protected virtual void OnDisable()
		{
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001A8A0 File Offset: 0x00018AA0
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001A8A2 File Offset: 0x00018AA2
		public virtual bool IsActive()
		{
			return base.isActiveAndEnabled;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001A8AA File Offset: 0x00018AAA
		protected virtual void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001A8AC File Offset: 0x00018AAC
		protected virtual void OnBeforeTransformParentChanged()
		{
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001A8AE File Offset: 0x00018AAE
		protected virtual void OnTransformParentChanged()
		{
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001A8B0 File Offset: 0x00018AB0
		protected virtual void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001A8B2 File Offset: 0x00018AB2
		protected virtual void OnCanvasGroupChanged()
		{
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001A8B4 File Offset: 0x00018AB4
		protected virtual void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001A8B6 File Offset: 0x00018AB6
		public bool IsDestroyed()
		{
			return this == null;
		}
	}
}
