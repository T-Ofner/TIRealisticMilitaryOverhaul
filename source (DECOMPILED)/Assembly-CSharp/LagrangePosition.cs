using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

// Token: 0x0200036A RID: 874
public abstract class LagrangePosition : TINavigablePosition
{
	// Token: 0x06000FCC RID: 4044
	public abstract LagrangeValue GetLagrangePointNumber();

	// Token: 0x06000FCD RID: 4045 RVA: 0x00051FEC File Offset: 0x000501EC
	public virtual CartesianState GetCartesianState(TISpaceObjectState relatedObject, TIDateTime dateTime = null)
	{
		TIDateTime tidateTime = new TIDateTime(dateTime);
		Vector3d position = this.GetPosition(relatedObject, tidateTime, false);
		tidateTime.AddSeconds(-0.5);
		Vector3d position2 = this.GetPosition(relatedObject, tidateTime, false);
		tidateTime.AddSeconds(1.0);
		Vector3d vector3d = this.GetPosition(relatedObject, tidateTime, false) - position2;
		return new CartesianState(position, vector3d);
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x00052047 File Offset: 0x00050247
	protected LagrangePosition()
	{
		if (Application.isPlaying)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x00052068 File Offset: 0x00050268
	public void GetStates(TISpaceObjectState relatedObject, TIDateTime dateTime = null)
	{
		if (Error.IsNull<TISpaceObjectState>(relatedObject))
		{
			return;
		}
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
		this.M1 = relatedObject.barycenter.mass_kg;
		this.M2 = relatedObject.mass_kg;
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x0005211A File Offset: 0x0005031A
	public double GetHillRadius()
	{
		return this.relpos.magnitude * Mathd.Pow(this.M2 / (3.0 * this.M1), 0.3333333333333333);
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x0005214D File Offset: 0x0005034D
	protected double HillRadius(double d, double m1, double m2)
	{
		return d * Mathd.Pow(m2 / (3.0 * m1), 0.3333333333333333);
	}

	// Token: 0x04000FE3 RID: 4067
	protected CartesianState center;

	// Token: 0x04000FE4 RID: 4068
	protected CartesianState state;

	// Token: 0x04000FE5 RID: 4069
	protected Vector3d centerpos;

	// Token: 0x04000FE6 RID: 4070
	protected Vector3d relpos;

	// Token: 0x04000FE7 RID: 4071
	protected Vector3d pos;

	// Token: 0x04000FE8 RID: 4072
	protected Vector3d vel;

	// Token: 0x04000FE9 RID: 4073
	protected double M1;

	// Token: 0x04000FEA RID: 4074
	protected double M2;

	// Token: 0x04000FEB RID: 4075
	private GameTimeManager gameTime;
}
