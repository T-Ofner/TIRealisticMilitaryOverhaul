using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

// Token: 0x02000370 RID: 880
public abstract class OrbitPosition : TINavigablePosition
{
	// Token: 0x06000FE8 RID: 4072 RVA: 0x00052683 File Offset: 0x00050883
	protected OrbitPosition()
	{
		if (Application.isPlaying)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x000526A4 File Offset: 0x000508A4
	public override Vector3d GetPosition(TISpaceObjectState relatedObject, TIDateTime dateTime = null, bool display = true)
	{
		if (dateTime == null)
		{
			dateTime = this.gameTime.currentTime;
		}
		this.center = relatedObject.barycenter.ToGlobalCartesianStateAtTime(dateTime);
		this.centerpos = this.center.position;
		this.state = relatedObject.ToGlobalCartesianStateAtTime(dateTime);
		this.pos = this.state.position;
		this.relpos = this.pos - this.centerpos;
		this.vel = this.state.velocity;
		double num = 1.0 / this.relpos.magnitude;
		if (display)
		{
			return (1.0 - num) * this.center.positionDisplay + num * this.state.positionDisplay;
		}
		return this.center.position + num * (this.state.position - this.center.position);
	}

	// Token: 0x04000FEC RID: 4076
	protected CartesianState center;

	// Token: 0x04000FED RID: 4077
	protected CartesianState state;

	// Token: 0x04000FEE RID: 4078
	protected Vector3d centerpos;

	// Token: 0x04000FEF RID: 4079
	protected Vector3d relpos;

	// Token: 0x04000FF0 RID: 4080
	protected Vector3d pos;

	// Token: 0x04000FF1 RID: 4081
	protected Vector3d vel;

	// Token: 0x04000FF2 RID: 4082
	private readonly GameTimeManager gameTime;
}
