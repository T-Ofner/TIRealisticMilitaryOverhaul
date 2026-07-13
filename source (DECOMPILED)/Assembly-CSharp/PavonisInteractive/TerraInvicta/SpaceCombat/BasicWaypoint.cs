using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009DC RID: 2524
	public class BasicWaypoint : IWaypoint
	{
		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06005F87 RID: 24455 RVA: 0x002CA020 File Offset: 0x002C8220
		// (set) Token: 0x06005F88 RID: 24456 RVA: 0x002CA028 File Offset: 0x002C8228
		public float AlphaBlendValue { get; set; } = 1f;

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06005F89 RID: 24457 RVA: 0x002CA031 File Offset: 0x002C8231
		public BasicWaypoint.WaypointOrientation PreviousOrientation
		{
			get
			{
				return this._previousOrientation;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06005F8A RID: 24458 RVA: 0x002CA039 File Offset: 0x002C8239
		// (set) Token: 0x06005F8B RID: 24459 RVA: 0x002CA041 File Offset: 0x002C8241
		public Vector3 Position { get; set; }

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06005F8C RID: 24460 RVA: 0x002CA04A File Offset: 0x002C824A
		// (set) Token: 0x06005F8D RID: 24461 RVA: 0x002CA052 File Offset: 0x002C8252
		public Vector3 Velocity { get; set; }

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06005F8E RID: 24462 RVA: 0x002CA05B File Offset: 0x002C825B
		// (set) Token: 0x06005F8F RID: 24463 RVA: 0x002CA063 File Offset: 0x002C8263
		public Quaternion Rotation { get; set; }

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06005F90 RID: 24464 RVA: 0x002CA06C File Offset: 0x002C826C
		// (set) Token: 0x06005F91 RID: 24465 RVA: 0x002CA07E File Offset: 0x002C827E
		public Vector3 Heading
		{
			get
			{
				return this.Rotation * Vector3.forward;
			}
			set
			{
				this.Rotation = Quaternion.FromToRotation(Vector3.forward, value);
			}
		}

		// Token: 0x06005F92 RID: 24466 RVA: 0x002CA094 File Offset: 0x002C8294
		public void SetHeading(Vector3 headingDirection, bool preserveRoll)
		{
			if (preserveRoll)
			{
				Vector3 eulerAngles = this.Rotation.eulerAngles;
				this.Rotation = Quaternion.FromToRotation(Vector3.forward, headingDirection);
				this.Rotation = Quaternion.Euler(this.Rotation.eulerAngles.x, this.Rotation.eulerAngles.y, eulerAngles.z);
				return;
			}
			this.Rotation = Quaternion.FromToRotation(Vector3.forward, headingDirection);
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06005F93 RID: 24467 RVA: 0x002CA10D File Offset: 0x002C830D
		// (set) Token: 0x06005F94 RID: 24468 RVA: 0x002CA115 File Offset: 0x002C8315
		public TIDateTime Timing { get; set; }

		// Token: 0x06005F95 RID: 24469 RVA: 0x002CA11E File Offset: 0x002C831E
		protected BasicWaypoint()
		{
			this.SetData(Vector3.zero, Vector3.zero, Quaternion.identity, new TIDateTime(), 1f);
		}

		// Token: 0x06005F96 RID: 24470 RVA: 0x002CA150 File Offset: 0x002C8350
		protected BasicWaypoint(IWaypoint waypoint)
		{
			this.SetData(waypoint.Position, waypoint.Velocity, waypoint.Rotation, new TIDateTime(waypoint.Timing), waypoint.AlphaBlendValue);
		}

		// Token: 0x06005F97 RID: 24471 RVA: 0x002CA18C File Offset: 0x002C838C
		public virtual void SetData(IWaypoint waypoint)
		{
			this.SetData(waypoint.Position, waypoint.Velocity, waypoint.Rotation, new TIDateTime(waypoint.Timing), waypoint.AlphaBlendValue);
		}

		// Token: 0x06005F98 RID: 24472 RVA: 0x002CA1B7 File Offset: 0x002C83B7
		protected void SetData(Vector3 position, Vector3 velocity, Quaternion rotation, TIDateTime timing, float alphaBlendValue)
		{
			this.AlphaBlendValue = alphaBlendValue;
			this.Position = position;
			this.Velocity = velocity;
			this.Rotation = rotation;
			this.Timing = timing;
		}

		// Token: 0x04004371 RID: 17265
		protected BasicWaypoint.WaypointOrientation _previousOrientation;

		// Token: 0x0200135B RID: 4955
		public struct WaypointOrientation
		{
			// Token: 0x04007068 RID: 28776
			public Vector3 Position;

			// Token: 0x04007069 RID: 28777
			public Quaternion Rotation;

			// Token: 0x0400706A RID: 28778
			public Vector3 Velocity;

			// Token: 0x0400706B RID: 28779
			public TIDateTime Timing;
		}
	}
}
