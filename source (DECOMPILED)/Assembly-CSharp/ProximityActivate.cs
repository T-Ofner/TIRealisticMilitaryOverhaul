using System;
using UnityEngine;

// Token: 0x02000416 RID: 1046
public class ProximityActivate : MonoBehaviour
{
	// Token: 0x060015D3 RID: 5587 RVA: 0x0006F11C File Offset: 0x0006D31C
	private void Start()
	{
		this.originRotation = base.transform.rotation;
		this.alpha = (float)(this.activeState ? 1 : (-1));
		if (this.activator == null)
		{
			this.activator = Camera.main.transform;
		}
		this.infoIcon.SetActive(this.infoPanel != null);
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x0006F184 File Offset: 0x0006D384
	private bool IsTargetNear()
	{
		if ((this.distanceActivator.position - this.activator.position).sqrMagnitude < this.distance * this.distance)
		{
			if (this.lookAtActivator != null)
			{
				Vector3 vector = this.lookAtActivator.position - this.activator.position;
				if (Vector3.Dot(this.activator.forward, vector.normalized) > 0.95f)
				{
					return true;
				}
			}
			Vector3 vector2 = this.target.transform.position - this.activator.position;
			if (Vector3.Dot(this.activator.forward, vector2.normalized) > 0.95f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x0006F254 File Offset: 0x0006D454
	private void Update()
	{
		if (!this.activeState)
		{
			if (this.IsTargetNear())
			{
				this.alpha = 1f;
				this.activeState = true;
			}
		}
		else if (!this.IsTargetNear())
		{
			this.alpha = -1f;
			this.activeState = false;
			this.enableInfoPanel = false;
		}
		this.target.alpha = Mathf.Clamp01(this.target.alpha + this.alpha * Time.deltaTime);
		if (this.infoPanel != null)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				this.enableInfoPanel = !this.enableInfoPanel;
			}
			this.infoPanel.alpha = Mathf.Lerp(this.infoPanel.alpha, Mathf.Clamp01(this.enableInfoPanel ? this.alpha : 0f), Time.deltaTime * 10f);
		}
		if (this.lookAtCamera)
		{
			if (this.activeState)
			{
				this.targetRotation = Quaternion.LookRotation(this.activator.position - base.transform.position);
			}
			else
			{
				this.targetRotation = this.originRotation;
			}
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, this.targetRotation, Time.deltaTime);
		}
	}

	// Token: 0x0400138E RID: 5006
	public Transform distanceActivator;

	// Token: 0x0400138F RID: 5007
	public Transform lookAtActivator;

	// Token: 0x04001390 RID: 5008
	public float distance;

	// Token: 0x04001391 RID: 5009
	public Transform activator;

	// Token: 0x04001392 RID: 5010
	public bool activeState;

	// Token: 0x04001393 RID: 5011
	public CanvasGroup target;

	// Token: 0x04001394 RID: 5012
	public bool lookAtCamera = true;

	// Token: 0x04001395 RID: 5013
	public bool enableInfoPanel;

	// Token: 0x04001396 RID: 5014
	public GameObject infoIcon;

	// Token: 0x04001397 RID: 5015
	private float alpha;

	// Token: 0x04001398 RID: 5016
	public CanvasGroup infoPanel;

	// Token: 0x04001399 RID: 5017
	private Quaternion originRotation;

	// Token: 0x0400139A RID: 5018
	private Quaternion targetRotation;
}
