using System;
using System.Numerics;

namespace PavonisInteractive.TerraInvicta.Jobs
{
	// Token: 0x0200097D RID: 2429
	public struct ProjectileJobData
	{
		// Token: 0x04004171 RID: 16753
		public ProjectileJobData.MovementType Movement;

		// Token: 0x04004172 RID: 16754
		public float MaxAcceleration;

		// Token: 0x04004173 RID: 16755
		public float TurnRate;

		// Token: 0x04004174 RID: 16756
		public float ManeuverAngle_rad;

		// Token: 0x04004175 RID: 16757
		public float ManeuverParameter;

		// Token: 0x04004176 RID: 16758
		public float CurrentDv;

		// Token: 0x04004177 RID: 16759
		public float ElapseTime;

		// Token: 0x04004178 RID: 16760
		public float TerminalVelocity;

		// Token: 0x04004179 RID: 16761
		public float CurrentAcceleration;

		// Token: 0x0400417A RID: 16762
		public float Cumulative_line_of_sight_error;

		// Token: 0x0400417B RID: 16763
		public float thrustFraction;

		// Token: 0x0400417C RID: 16764
		public float MaxTurnRate_deg;

		// Token: 0x0400417D RID: 16765
		public float ThrustRamp_s;

		// Token: 0x0400417E RID: 16766
		public float TurnRamp_s;

		// Token: 0x0400417F RID: 16767
		public Vector3 AccelerationVector;

		// Token: 0x04004180 RID: 16768
		public Vector3 VelocityVector;

		// Token: 0x04004181 RID: 16769
		public Vector3 LaunchVelocity;

		// Token: 0x04004182 RID: 16770
		public Vector3 OriginPosition;

		// Token: 0x04004183 RID: 16771
		public Vector3 TargetPosition;

		// Token: 0x04004184 RID: 16772
		public Vector3 TargetVelocity;

		// Token: 0x02001313 RID: 4883
		public enum MovementType
		{
			// Token: 0x04006E30 RID: 28208
			Ballistic,
			// Token: 0x04006E31 RID: 28209
			Missile
		}
	}
}
