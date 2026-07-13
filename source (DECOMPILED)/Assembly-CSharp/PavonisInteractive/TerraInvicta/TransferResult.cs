using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007C9 RID: 1993
	public class TransferResult
	{
		// Token: 0x06004782 RID: 18306 RVA: 0x001D863B File Offset: 0x001D683B
		public TransferResult(TransferResult.Outcome result, double value = 0.0, double value2 = 0.0)
		{
			this.Result = result;
			this.Value = value;
			this.Value2 = value2;
		}

		// Token: 0x06004783 RID: 18307 RVA: 0x001D8658 File Offset: 0x001D6858
		public static TransferResult Best(TransferResult a, TransferResult b)
		{
			if (b == null)
			{
				return a;
			}
			if (a == null)
			{
				return b;
			}
			if (a.Result == TransferResult.Outcome.Success)
			{
				return a;
			}
			if (b.Result == TransferResult.Outcome.Success)
			{
				return b;
			}
			double num;
			bool flag = a.TryGetMinimumDVneeded_mps(out num);
			double num2;
			bool flag2 = b.TryGetMinimumDVneeded_mps(out num2);
			if (flag && flag2)
			{
				if (num < num2)
				{
					return a;
				}
				return b;
			}
			else
			{
				if (flag)
				{
					return a;
				}
				if (flag2)
				{
					return b;
				}
				double num3;
				bool flag3 = a.TryGetMinimumAccelerationNeeded(out num3, 1.0);
				double num4;
				bool flag4 = b.TryGetMinimumAccelerationNeeded(out num4, 1.0);
				if (flag3 && flag4)
				{
					if (num3 < num4)
					{
						return a;
					}
					return b;
				}
				else
				{
					if (flag3)
					{
						return a;
					}
					if (flag4)
					{
						return b;
					}
					if (a.Result == TransferResult.Outcome.Fail_CodePathNotImplemented)
					{
						return b;
					}
					return a;
				}
			}
		}

		// Token: 0x06004784 RID: 18308 RVA: 0x001D86FC File Offset: 0x001D68FC
		public bool WasBug()
		{
			return this.Result == TransferResult.Outcome.Fail_CodePathNotImplemented || this.Result == TransferResult.Outcome.Fail_ArrivalBeforeLaunch || this.Result == TransferResult.Outcome.Fail_BurnNaN;
		}

		// Token: 0x06004785 RID: 18309 RVA: 0x001D871D File Offset: 0x001D691D
		public bool TryGetMinimumDVneeded_mps(out double minimumDV_mps)
		{
			if (this.Result == TransferResult.Outcome.Fail_InsufficientDV)
			{
				minimumDV_mps = this.Value;
				return true;
			}
			minimumDV_mps = 0.0;
			return false;
		}

		// Token: 0x06004786 RID: 18310 RVA: 0x001D8740 File Offset: 0x001D6940
		public bool TryGetMinimumDVneeded_kps(out double minimumDV_kps)
		{
			double num;
			bool flag = this.TryGetMinimumDVneeded_mps(out num);
			minimumDV_kps = num / 1000.0;
			return flag;
		}

		// Token: 0x06004787 RID: 18311 RVA: 0x001D8764 File Offset: 0x001D6964
		public bool TryGetMinimumAccelerationNeeded(out double minimumAcceleration_mps2, double fleetAcceleration_mps2)
		{
			if (this.Result == TransferResult.Outcome.Fail_BurnLongerThanTransfer)
			{
				double value = this.Value;
				double value2 = this.Value2;
				double num = value / value2;
				minimumAcceleration_mps2 = fleetAcceleration_mps2 * num;
				return true;
			}
			if (this.Result == TransferResult.Outcome.Fail_LaunchInPast)
			{
				double value3 = this.Value;
				double value4 = this.Value2;
				double num2 = 1.0 - value3 / value4;
				minimumAcceleration_mps2 = fleetAcceleration_mps2 / num2;
				return true;
			}
			if (this.Result == TransferResult.Outcome.Fail_BurnLongerThanHalfOrbit)
			{
				double value5 = this.Value;
				double value6 = this.Value2;
				double num3 = value5 * 2.0 / value6;
				minimumAcceleration_mps2 = fleetAcceleration_mps2 * num3;
				return true;
			}
			if (this.Result == TransferResult.Outcome.Fail_AttemptedFleetInterceptInMicrothrust)
			{
				double value7 = this.Value;
				double value8 = this.Value2;
				minimumAcceleration_mps2 = value7 / (2.0 * value8 * value8);
				return true;
			}
			if (this.Result == TransferResult.Outcome.Fail_InsufficientAcceleration)
			{
				minimumAcceleration_mps2 = this.Value;
				return true;
			}
			if (this.Result == TransferResult.Outcome.Fail_CoastPhaseEndsBeforeItStarts)
			{
				double value9 = this.Value;
				double num4 = this.Value2 / value9;
				minimumAcceleration_mps2 = fleetAcceleration_mps2 * num4;
				return true;
			}
			minimumAcceleration_mps2 = 0.0;
			return false;
		}

		// Token: 0x06004788 RID: 18312 RVA: 0x001D8864 File Offset: 0x001D6A64
		public override string ToString()
		{
			TransferResult.Outcome result = this.Result;
			if (result <= TransferResult.Outcome.Fail_ExceedsMaxDuration)
			{
				if (result == TransferResult.Outcome.Success)
				{
					return Loc.T("UI.TransferResult.Success");
				}
				if (result == TransferResult.Outcome.Fail_InsufficientDV)
				{
					return Loc.T("UI.TransferResult.Fail_InsufficientDV", new object[] { (this.Value / 1000.0).ToString("N1") });
				}
				if (result == TransferResult.Outcome.Fail_ExceedsMaxDuration)
				{
					return Loc.T("UI.TransferResult.Fail_ExceedsMaxDuration", new object[] { (this.Value / 60.0 / 60.0 / 24.0 / 365.0).ToString("N1") });
				}
			}
			else
			{
				if (result == TransferResult.Outcome.Fail_BurnLongerThanHalfOrbit)
				{
					return Loc.T("UI.TransferResult.Fail_BurnLongerThanHalfOrbit");
				}
				if (result == TransferResult.Outcome.Fail_AttemptedFleetInterceptInMicrothrust)
				{
					return Loc.T("UI.TransferResult.Fail_AttemptedFleetInterceptInMicrothrust");
				}
				if (result == TransferResult.Outcome.Fail_AttemptedFleetInterceptAfterArrivalAtAsset)
				{
					return Loc.T("UI.TransferResult.Fail_AttemptedFleetInterceptAfterArrivalAtAsset", new object[] { (this.Value / 60.0 / 60.0 / 24.0 / 30.0).ToString("N1") });
				}
			}
			return Loc.T("UI.TransferResult.Fail_Generic", new object[]
			{
				this.Result.ToString(),
				this.Value.ToString("N2"),
				this.Value2.ToString("N2")
			});
		}

		// Token: 0x0400291E RID: 10526
		public TransferResult.Outcome Result;

		// Token: 0x0400291F RID: 10527
		public double Value;

		// Token: 0x04002920 RID: 10528
		public double Value2;

		// Token: 0x02000F7C RID: 3964
		public enum Outcome
		{
			// Token: 0x04005DD4 RID: 24020
			Success,
			// Token: 0x04005DD5 RID: 24021
			Fail_InsufficientDV,
			// Token: 0x04005DD6 RID: 24022
			Fail_ArrivalBeforeLaunch,
			// Token: 0x04005DD7 RID: 24023
			Fail_LaunchInPast,
			// Token: 0x04005DD8 RID: 24024
			Fail_CoastPhaseEndsBeforeItStarts,
			// Token: 0x04005DD9 RID: 24025
			Fail_Parabolic,
			// Token: 0x04005DDA RID: 24026
			Fail_Hyperbolic,
			// Token: 0x04005DDB RID: 24027
			Fail_HyperbolicMicrothrust,
			// Token: 0x04005DDC RID: 24028
			Fail_InsufficientAcceleration,
			// Token: 0x04005DDD RID: 24029
			Fail_OrbitPeriod,
			// Token: 0x04005DDE RID: 24030
			Fail_ExceedsMaxDuration,
			// Token: 0x04005DDF RID: 24031
			Fail_BurnLongerThanTransfer,
			// Token: 0x04005DE0 RID: 24032
			Fail_BurnLongerThanHalfOrbit,
			// Token: 0x04005DE1 RID: 24033
			Fail_BurnNaN,
			// Token: 0x04005DE2 RID: 24034
			Fail_WouldCollideWithBody,
			// Token: 0x04005DE3 RID: 24035
			Fail_WouldExceedHillRadius,
			// Token: 0x04005DE4 RID: 24036
			Fail_AttemptedFleetInterceptInMicrothrust,
			// Token: 0x04005DE5 RID: 24037
			Fail_AttemptedFleetInterceptAfterArrivalAtAsset,
			// Token: 0x04005DE6 RID: 24038
			Fail_AttemptedFleetInterceptThatWouldCauseTargetingLoop,
			// Token: 0x04005DE7 RID: 24039
			Fail_CodePathNotImplemented
		}
	}
}
