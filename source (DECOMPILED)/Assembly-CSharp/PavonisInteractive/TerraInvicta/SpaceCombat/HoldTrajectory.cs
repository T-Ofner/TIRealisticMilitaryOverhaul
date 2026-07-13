using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Shapes;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009EA RID: 2538
	public class HoldTrajectory : BasicWaypoint, IPreviousTrajectory, ITrajectory, IPathDetail, IWaypoint
	{
		// Token: 0x06006005 RID: 24581 RVA: 0x002CADCC File Offset: 0x002C8FCC
		protected HoldTrajectory(IWaypoint previousWaypoint)
		{
			this._previousWaypoint = previousWaypoint;
		}

		// Token: 0x06006006 RID: 24582 RVA: 0x002CAE20 File Offset: 0x002C9020
		protected HoldTrajectory(IPreviousTrajectory previousWaypoint)
		{
			previousWaypoint.SetNextTrajectory(this);
			this._previousWaypoint = previousWaypoint;
		}

		// Token: 0x06006007 RID: 24583 RVA: 0x002CAE78 File Offset: 0x002C9078
		public HoldTrajectory(IPreviousTrajectory start, IWaypoint end)
			: this(start)
		{
			base.AlphaBlendValue = end.AlphaBlendValue;
			this._alphaRange.x = start.AlphaBlendValue;
			this._alphaRange.y = base.AlphaBlendValue;
			this.SetData(end);
			base.Velocity = start.Velocity;
			base.Rotation = start.Rotation;
			base.Position = this.PositionAt(base.Timing);
			base.AlphaBlendValue = end.AlphaBlendValue;
			this._alphaRange.x = start.AlphaBlendValue;
			this._alphaRange.y = base.AlphaBlendValue;
			end.Position = base.Position;
			this._totalDuration_s = (float)(base.Timing - start.Timing).TotalSeconds;
			this._mainCamera = GameControl.spaceCombat.mainCamera;
			this.InitializePathList();
		}

		// Token: 0x06006008 RID: 24584 RVA: 0x002CAF5C File Offset: 0x002C915C
		protected void InitializePathList()
		{
			float num = (float)(base.Timing - this._previousWaypoint.Timing).TotalSeconds;
			if (base.AlphaBlendValue != 1f || (this._previousWaypoint.Velocity == base.Velocity && this._previousWaypoint.Rotation == base.Rotation))
			{
				this._renderNodesCount = 2;
			}
			else
			{
				this._renderNodesCount = Mathf.Max((int)((float)this._renderNodesCount * (num / 60f)), 0);
			}
			this._pathRenderNodes = new List<Vector3>(this._renderNodesCount);
			for (int i = this._renderNodesCount; i >= 0; i--)
			{
				float num2 = num * ((float)i / (float)this._renderNodesCount);
				this._pathRenderNodes.Add(this.PositionAt(num2));
			}
		}

		// Token: 0x06006009 RID: 24585 RVA: 0x002CB02C File Offset: 0x002C922C
		public void UpdatePathNodes(TIDateTime currentTime, Camera cam, Vector3 shipPosition)
		{
			if (GameControl.spaceCombat.IsInFormationSelectionMode)
			{
				return;
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory != null)
			{
				nextTrajectory.UpdatePathNodes(currentTime, cam, shipPosition);
			}
			if (this._pathRenderNodes.Count <= 1)
			{
				return;
			}
			int num = 1;
			int count = this._pathRenderNodes.Count;
			float num2 = (float)(base.Timing - currentTime).TotalSeconds;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			Color color = this._pathLineColor;
			bool flag = Utilities.CompareColor32(this._pathLineColor, WaypointNavigationController.waypointGreenLine);
			foreach (Vector3 vector3 in this._pathRenderNodes)
			{
				if (num == 1)
				{
					vector = vector3;
				}
				float num3 = this._totalDuration_s * ((float)num / (float)count);
				Vector3 vector4 = ((num < count) ? this._pathRenderNodes[num] : this._previousWaypoint.Position);
				if (num2 > num3)
				{
					float num4 = this._totalDuration_s * ((float)num / (float)count);
					if (num2 < num4)
					{
						if (shipPosition != Vector3.zero)
						{
							vector2 = shipPosition;
							if (num == 1)
							{
								vector = shipPosition;
							}
						}
					}
					else
					{
						color.a = this._alphaRange.x + (this._alphaRange.y - this._alphaRange.x) * (1f - (float)num / (float)count);
						vector2 = vector4;
						if (!flag)
						{
							GameControl.spaceCombat.AddPath(vector3, vector4, LineEndCap.None, color);
						}
						num++;
					}
				}
				else if (shipPosition != Vector3.zero)
				{
					if (!(shipPosition != Vector3.zero))
					{
						break;
					}
					if (flag)
					{
						vector2 = shipPosition;
						break;
					}
					if (num > 1)
					{
						GameControl.spaceCombat.SetPathEndPointToShipPosition(shipPosition);
						break;
					}
					break;
				}
			}
			if (flag)
			{
				GameControl.spaceCombat.AddPath(vector, vector2, LineEndCap.None, color);
			}
		}

		// Token: 0x0600600A RID: 24586 RVA: 0x002CB21C File Offset: 0x002C941C
		protected float ElapsedTimeInSeconds(TIDateTime time)
		{
			return (float)(time - this._previousWaypoint.Timing).TotalSeconds;
		}

		// Token: 0x0600600B RID: 24587 RVA: 0x002CB244 File Offset: 0x002C9444
		public bool InCounterBurn(TIDateTime time)
		{
			return (time - this._previousWaypoint.Timing).TotalSeconds > (base.Timing - this._previousWaypoint.Timing).TotalSeconds * 0.5;
		}

		// Token: 0x0600600C RID: 24588 RVA: 0x002CB294 File Offset: 0x002C9494
		public virtual bool IsInBurn(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsInBurn(time);
		}

		// Token: 0x0600600D RID: 24589 RVA: 0x002CB2BA File Offset: 0x002C94BA
		public virtual bool IsAcceleratingRight(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsAcceleratingRight(time);
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x002CB2E0 File Offset: 0x002C94E0
		public virtual bool IsAcceleratingLeft(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsAcceleratingLeft(time);
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x002CB306 File Offset: 0x002C9506
		public virtual bool IsAcceleratingUp(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsAcceleratingUp(time);
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x002CB32C File Offset: 0x002C952C
		public virtual bool IsAcceleratingDown(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsAcceleratingDown(time);
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x002CB352 File Offset: 0x002C9552
		public virtual bool IsAcceleratingRollRight(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsAcceleratingRollRight(time);
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x002CB378 File Offset: 0x002C9578
		public virtual bool IsAcceleratingRollLeft(TIDateTime time)
		{
			return time >= base.Timing && this._nextTrajectory != null && this._nextTrajectory.IsAcceleratingRollLeft(time);
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x002CB39E File Offset: 0x002C959E
		public virtual Vector3 PositionAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.PositionAt(this.ElapsedTimeInSeconds(time));
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.PositionAt(this.ElapsedTimeInSeconds(time));
			}
			return nextTrajectory.PositionAt(time);
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x002CB3DA File Offset: 0x002C95DA
		public virtual Vector3 VelocityAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.VelocityAt(this.ElapsedTimeInSeconds(time));
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.VelocityAt(this.ElapsedTimeInSeconds(time));
			}
			return nextTrajectory.VelocityAt(time);
		}

		// Token: 0x06006015 RID: 24597 RVA: 0x002CB416 File Offset: 0x002C9616
		public virtual Vector3 AccelerationAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.AccelerationAt(this.ElapsedTimeInSeconds(time));
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.AccelerationAt(this.ElapsedTimeInSeconds(time));
			}
			return nextTrajectory.AccelerationAt(time);
		}

		// Token: 0x06006016 RID: 24598 RVA: 0x002CB452 File Offset: 0x002C9652
		public virtual float AngularVelocityAt_Rad(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.AngularVelocityAt(this.ElapsedTimeInSeconds(time));
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.AngularVelocityAt(this.ElapsedTimeInSeconds(time));
			}
			return nextTrajectory.AngularVelocityAt_Rad(time);
		}

		// Token: 0x06006017 RID: 24599 RVA: 0x002CB48E File Offset: 0x002C968E
		public virtual Vector3 HeadingAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.HeadingAt(this.ElapsedTimeInSeconds(time));
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.HeadingAt(this.ElapsedTimeInSeconds(time));
			}
			return nextTrajectory.HeadingAt(time);
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x002CB4CA File Offset: 0x002C96CA
		public virtual Quaternion RotationAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.RotationAt(this.ElapsedTimeInSeconds(time));
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.RotationAt(this.ElapsedTimeInSeconds(time));
			}
			return nextTrajectory.RotationAt(time);
		}

		// Token: 0x06006019 RID: 24601 RVA: 0x002CB508 File Offset: 0x002C9708
		public virtual ITrajectory TrajectoryAt(TIDateTime time)
		{
			ITrajectory trajectory;
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				if ((trajectory = ((nextTrajectory != null) ? nextTrajectory.TrajectoryAt(time) : null)) == null)
				{
					return this;
				}
			}
			else
			{
				trajectory = this;
			}
			return trajectory;
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x002CB53F File Offset: 0x002C973F
		protected virtual Vector3 PositionAt(float elapsedTime)
		{
			return PhysicsHelpers.PositionFromVelocityAndTime(this._previousWaypoint.Position, this._previousWaypoint.Velocity, elapsedTime);
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x002CB55D File Offset: 0x002C975D
		protected virtual Vector3 VelocityAt(float elapsedTime)
		{
			return this._previousWaypoint.Velocity;
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x002CB56A File Offset: 0x002C976A
		protected virtual Vector3 AccelerationAt(float elapsedTime)
		{
			return Vector3.zero;
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x002CB571 File Offset: 0x002C9771
		protected virtual float AngularVelocityAt(float elapsedTime)
		{
			return 0f;
		}

		// Token: 0x0600601E RID: 24606 RVA: 0x002CB578 File Offset: 0x002C9778
		protected virtual Vector3 HeadingAt(float heading)
		{
			return this._previousWaypoint.Heading;
		}

		// Token: 0x0600601F RID: 24607 RVA: 0x002CB585 File Offset: 0x002C9785
		protected virtual Quaternion RotationAt(float elapsedTime)
		{
			return this._previousWaypoint.Rotation;
		}

		// Token: 0x06006020 RID: 24608 RVA: 0x002CB592 File Offset: 0x002C9792
		public void SetNextTrajectory(ITrajectory nextTrajectory)
		{
			this._nextTrajectory = nextTrajectory;
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x002CB59C File Offset: 0x002C979C
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public virtual List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			if (this._nextTrajectory == null)
			{
				return new List<ValueTuple<TIDateTime, bool>>
				{
					new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, false),
					new ValueTuple<TIDateTime, bool>(base.Timing, false)
				};
			}
			List<ValueTuple<TIDateTime, bool>> burnTimings = this._nextTrajectory.GetBurnTimings();
			burnTimings.Insert(0, new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, false));
			return burnTimings;
		}

		// Token: 0x04004384 RID: 17284
		private int _renderNodesCount = 16;

		// Token: 0x04004385 RID: 17285
		protected float _totalDuration_s;

		// Token: 0x04004386 RID: 17286
		protected List<Vector3> _pathRenderNodes;

		// Token: 0x04004387 RID: 17287
		protected Color32 _pathLineColor = new Color(0f, 0.5f, 0f, 1f);

		// Token: 0x04004388 RID: 17288
		protected Vector2 _alphaRange = Vector2.one;

		// Token: 0x04004389 RID: 17289
		protected readonly IWaypoint _previousWaypoint;

		// Token: 0x0400438A RID: 17290
		protected ITrajectory _nextTrajectory;

		// Token: 0x0400438B RID: 17291
		protected Camera _mainCamera;
	}
}
