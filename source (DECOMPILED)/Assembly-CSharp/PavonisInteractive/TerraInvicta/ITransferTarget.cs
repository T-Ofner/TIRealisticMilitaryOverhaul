using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000785 RID: 1925
	public interface ITransferTarget
	{
		// Token: 0x06003D2A RID: 15658
		TIGameState selfState();

		// Token: 0x06003D2B RID: 15659
		TINaturalSpaceObjectState barycenter();

		// Token: 0x06003D2C RID: 15660
		TINaturalSpaceObjectState barycenterBarycenter();

		// Token: 0x06003D2D RID: 15661
		TINaturalSpaceObjectState barycenterBarycenterBarycenter();

		// Token: 0x06003D2E RID: 15662
		double a_m();

		// Token: 0x06003D2F RID: 15663
		double e();

		// Token: 0x06003D30 RID: 15664
		double i_rad();

		// Token: 0x06003D31 RID: 15665
		double Ω_rad();

		// Token: 0x06003D32 RID: 15666
		double ω_rad();

		// Token: 0x06003D33 RID: 15667
		double M0_rad();

		// Token: 0x06003D34 RID: 15668
		double L0_rad();

		// Token: 0x06003D35 RID: 15669
		double t0_jy();

		// Token: 0x06003D36 RID: 15670
		double μ();

		// Token: 0x06003D37 RID: 15671
		double period_days();

		// Token: 0x06003D38 RID: 15672
		Vector3d globalPositionValue(TISpaceFleetState forFleet, TIDateTime time);

		// Token: 0x06003D39 RID: 15673
		Vector3 visualizationPositionValue();

		// Token: 0x06003D3A RID: 15674
		double common_a_m(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D3B RID: 15675
		double common_e(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D3C RID: 15676
		double common_i_rad(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D3D RID: 15677
		double common_Ω_rad(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D3E RID: 15678
		double common_ω_rad(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D3F RID: 15679
		double common_M0_rad(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D40 RID: 15680
		double common_M_rad(TINaturalSpaceObjectState commonBarycenter, TIDateTime time);

		// Token: 0x06003D41 RID: 15681
		double common_L0_rad(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D42 RID: 15682
		double common_t0_jy(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D43 RID: 15683
		double common_μ(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D44 RID: 15684
		double common_period_days(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D45 RID: 15685
		double relevant_orbit_m(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D46 RID: 15686
		double relevant_escapeVelocity_mps(TINaturalSpaceObjectState commonBarycenter);

		// Token: 0x06003D47 RID: 15687
		CartesianState relevantGlobalCartesianState(TINaturalSpaceObjectState commonBarycenter, TIDateTime time);

		// Token: 0x06003D48 RID: 15688
		CartesianState? tryToGetGlobalCartesianState(TIDateTime time);

		// Token: 0x06003D49 RID: 15689
		bool tryToGetLocalCartesianState(TIDateTime time, out CartesianState cartesianState, out TINaturalSpaceObjectState barycenter);

		// Token: 0x06003D4A RID: 15690
		TINaturalSpaceObjectState localBarycenter(TIDateTime time);

		// Token: 0x06003D4B RID: 15691
		void getOrbitalElementsState(TIDateTime time, out OrbitalElementsState orbitalElementsState, out TINaturalSpaceObjectState barycenter, out bool meanAnomalyIsGood);
	}
}
