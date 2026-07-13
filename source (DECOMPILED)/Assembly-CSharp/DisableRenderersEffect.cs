using System;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class DisableRenderersEffect : AbstractEffectController
{
	// Token: 0x0600009A RID: 154 RVA: 0x00005FAC File Offset: 0x000041AC
	public override void CleanUp()
	{
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00005FB0 File Offset: 0x000041B0
	protected override void OnPlay()
	{
		MeshRenderer[] componentsInChildren = this.m_rootGameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		base.EffectCompleted();
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00005FE6 File Offset: 0x000041E6
	protected override void OnStop()
	{
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00005FE8 File Offset: 0x000041E8
	protected override void OnUpdate(float deltaTime)
	{
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00005FEA File Offset: 0x000041EA
	protected override void OnPause()
	{
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00005FEC File Offset: 0x000041EC
	protected override void OnUnPause()
	{
	}

	// Token: 0x04000089 RID: 137
	[SerializeField]
	private GameObject m_rootGameObject;
}
