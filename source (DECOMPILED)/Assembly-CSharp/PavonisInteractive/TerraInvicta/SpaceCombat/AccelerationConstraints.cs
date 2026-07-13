using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009D9 RID: 2521
	public class AccelerationConstraints
	{
		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06005F25 RID: 24357 RVA: 0x002C90E8 File Offset: 0x002C72E8
		public float LinearAcceleration
		{
			get
			{
				return this._linearAcceleration * this._effectivenessModifier;
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06005F26 RID: 24358 RVA: 0x002C90F7 File Offset: 0x002C72F7
		public float CruiseLinearAcceleration
		{
			get
			{
				return this._cruiseLinearAcceleration * this._effectivenessModifier;
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06005F27 RID: 24359 RVA: 0x002C9106 File Offset: 0x002C7306
		public float AngularAcceleration
		{
			get
			{
				return this._angularAcceleration * this._effectivenessModifier;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06005F28 RID: 24360 RVA: 0x002C9115 File Offset: 0x002C7315
		public float MaxAngularVelocity
		{
			get
			{
				return this._maxAngularVelocity * this._effectivenessModifier;
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06005F29 RID: 24361 RVA: 0x002C9124 File Offset: 0x002C7324
		// (set) Token: 0x06005F2A RID: 24362 RVA: 0x002C912C File Offset: 0x002C732C
		public float EffectivenessModifier
		{
			get
			{
				return this._effectivenessModifier;
			}
			set
			{
				this._effectivenessModifier = Mathf.Clamp01(value);
			}
		}

		// Token: 0x06005F2B RID: 24363 RVA: 0x002C913A File Offset: 0x002C733A
		public AccelerationConstraints(float linearAcceleration, float cruiseAcceleration, float angularAcceleration, float maxAngularVelocity)
		{
			this._linearAcceleration = linearAcceleration;
			this._cruiseLinearAcceleration = cruiseAcceleration;
			this._angularAcceleration = angularAcceleration;
			this._maxAngularVelocity = maxAngularVelocity;
		}

		// Token: 0x06005F2C RID: 24364 RVA: 0x002C916A File Offset: 0x002C736A
		public void UpdateAccelerationConstraits(float linearAcceleration, float cruiseAcceleration, float angularAcceleration, float maxAngularVelocity)
		{
			this._linearAcceleration = linearAcceleration;
			this._cruiseLinearAcceleration = cruiseAcceleration;
			this._angularAcceleration = angularAcceleration;
			this._maxAngularVelocity = maxAngularVelocity;
		}

		// Token: 0x04004359 RID: 17241
		private float _linearAcceleration;

		// Token: 0x0400435A RID: 17242
		private float _cruiseLinearAcceleration;

		// Token: 0x0400435B RID: 17243
		private float _angularAcceleration;

		// Token: 0x0400435C RID: 17244
		private float _maxAngularVelocity;

		// Token: 0x0400435D RID: 17245
		private float _effectivenessModifier = 1f;
	}
}
