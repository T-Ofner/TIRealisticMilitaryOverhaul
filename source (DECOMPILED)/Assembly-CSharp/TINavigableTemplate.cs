using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000368 RID: 872
public class TINavigableTemplate : TINaturalSpaceObjectTemplate
{
	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00051E6E File Offset: 0x0005006E
	public override float ModelScale
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00051E75 File Offset: 0x00050075
	public override string ModelResource
	{
		get
		{
			return "planets/EmptyContainer";
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00051E7C File Offset: 0x0005007C
	private TISpaceBodyState relatedObjectState
	{
		get
		{
			if (this._relatedObjectState == null)
			{
				this._relatedObjectState = GameStateManager.FindByTemplate<TISpaceBodyState>(this.relatedObject, true);
			}
			return this._relatedObjectState;
		}
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x00051EA4 File Offset: 0x000500A4
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TILagrangePointState>();
		}
		return tigameState;
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x00051EC8 File Offset: 0x000500C8
	public override double SemiMajorAxis_m
	{
		get
		{
			switch (this.lagrangeValue)
			{
			case LagrangeValue.L1:
				return this.relatedObjectState.semiMajorAxis_m - this.relatedObjectState.hillRadius_m;
			case LagrangeValue.L2:
				return this.relatedObjectState.semiMajorAxis_m + this.relatedObjectState.hillRadius_m;
			}
			return this.relatedObjectState.semiMajorAxis_m;
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00051F35 File Offset: 0x00050135
	public override double Eccentricity
	{
		get
		{
			return this.relatedObjectState.ecc;
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00051F42 File Offset: 0x00050142
	public override double Inclination_Rad
	{
		get
		{
			return this.relatedObjectState.inclination_Rad;
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00051F4F File Offset: 0x0005014F
	public override double LongitudeAscendingNode_Rad
	{
		get
		{
			return this.relatedObjectState.longAscendingNode_Rad;
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x00051F5C File Offset: 0x0005015C
	public override double ArgumentPeriapsis_Rad
	{
		get
		{
			double num = this.relatedObjectState.argPeriapsis_Rad;
			switch (this.lagrangeValue)
			{
			case LagrangeValue.L3:
				num += 3.141592653589793;
				break;
			case LagrangeValue.L4:
				num += 1.0471975511965976;
				break;
			case LagrangeValue.L5:
				num -= 1.0471975511965976;
				break;
			}
			return Mathd.ClampRadiansTwoPI(num);
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00051FC0 File Offset: 0x000501C0
	public override double MeanAnomalyAtEpoch_Rad
	{
		get
		{
			return this.relatedObjectState.meanAnomalyAtEpoch_Rad;
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00051FCD File Offset: 0x000501CD
	public override double Epoch_floatJYears
	{
		get
		{
			return this.relatedObjectState.epoch_JYears;
		}
	}

	// Token: 0x04000FDF RID: 4063
	public string relatedObject;

	// Token: 0x04000FE0 RID: 4064
	public LagrangeValue lagrangeValue;

	// Token: 0x04000FE1 RID: 4065
	public TINavigablePosition positionCalculator;

	// Token: 0x04000FE2 RID: 4066
	private TISpaceBodyState _relatedObjectState;
}
