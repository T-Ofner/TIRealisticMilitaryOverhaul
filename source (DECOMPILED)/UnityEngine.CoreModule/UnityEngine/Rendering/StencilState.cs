using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003DB RID: 987
	public struct StencilState : IEquatable<StencilState>
	{
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x00038CF4 File Offset: 0x00036EF4
		public static StencilState defaultValue
		{
			get
			{
				return new StencilState(true, byte.MaxValue, byte.MaxValue, CompareFunction.Always, StencilOp.Keep, StencilOp.Keep, StencilOp.Keep);
			}
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x00038D1C File Offset: 0x00036F1C
		public StencilState(bool enabled = true, byte readMask = 255, byte writeMask = 255, CompareFunction compareFunction = CompareFunction.Always, StencilOp passOperation = StencilOp.Keep, StencilOp failOperation = StencilOp.Keep, StencilOp zFailOperation = StencilOp.Keep)
		{
			this = new StencilState(enabled, readMask, writeMask, compareFunction, passOperation, failOperation, zFailOperation, compareFunction, passOperation, failOperation, zFailOperation);
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x00038D44 File Offset: 0x00036F44
		public StencilState(bool enabled, byte readMask, byte writeMask, CompareFunction compareFunctionFront, StencilOp passOperationFront, StencilOp failOperationFront, StencilOp zFailOperationFront, CompareFunction compareFunctionBack, StencilOp passOperationBack, StencilOp failOperationBack, StencilOp zFailOperationBack)
		{
			this.m_Enabled = Convert.ToByte(enabled);
			this.m_ReadMask = readMask;
			this.m_WriteMask = writeMask;
			this.m_Padding = 0;
			this.m_CompareFunctionFront = (byte)compareFunctionFront;
			this.m_PassOperationFront = (byte)passOperationFront;
			this.m_FailOperationFront = (byte)failOperationFront;
			this.m_ZFailOperationFront = (byte)zFailOperationFront;
			this.m_CompareFunctionBack = (byte)compareFunctionBack;
			this.m_PassOperationBack = (byte)passOperationBack;
			this.m_FailOperationBack = (byte)failOperationBack;
			this.m_ZFailOperationBack = (byte)zFailOperationBack;
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x00038DBC File Offset: 0x00036FBC
		// (set) Token: 0x0600219C RID: 8604 RVA: 0x00038DD9 File Offset: 0x00036FD9
		public bool enabled
		{
			get
			{
				return Convert.ToBoolean(this.m_Enabled);
			}
			set
			{
				this.m_Enabled = Convert.ToByte(value);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x00038DE8 File Offset: 0x00036FE8
		// (set) Token: 0x0600219E RID: 8606 RVA: 0x00038E00 File Offset: 0x00037000
		public byte readMask
		{
			get
			{
				return this.m_ReadMask;
			}
			set
			{
				this.m_ReadMask = value;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x00038E0C File Offset: 0x0003700C
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x00038E24 File Offset: 0x00037024
		public byte writeMask
		{
			get
			{
				return this.m_WriteMask;
			}
			set
			{
				this.m_WriteMask = value;
			}
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x00038E2E File Offset: 0x0003702E
		public void SetCompareFunction(CompareFunction value)
		{
			this.compareFunctionFront = value;
			this.compareFunctionBack = value;
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x00038E41 File Offset: 0x00037041
		public void SetPassOperation(StencilOp value)
		{
			this.passOperationFront = value;
			this.passOperationBack = value;
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x00038E54 File Offset: 0x00037054
		public void SetFailOperation(StencilOp value)
		{
			this.failOperationFront = value;
			this.failOperationBack = value;
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x00038E67 File Offset: 0x00037067
		public void SetZFailOperation(StencilOp value)
		{
			this.zFailOperationFront = value;
			this.zFailOperationBack = value;
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x00038E7C File Offset: 0x0003707C
		// (set) Token: 0x060021A6 RID: 8614 RVA: 0x00038E94 File Offset: 0x00037094
		public CompareFunction compareFunctionFront
		{
			get
			{
				return (CompareFunction)this.m_CompareFunctionFront;
			}
			set
			{
				this.m_CompareFunctionFront = (byte)value;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x00038EA0 File Offset: 0x000370A0
		// (set) Token: 0x060021A8 RID: 8616 RVA: 0x00038EB8 File Offset: 0x000370B8
		public StencilOp passOperationFront
		{
			get
			{
				return (StencilOp)this.m_PassOperationFront;
			}
			set
			{
				this.m_PassOperationFront = (byte)value;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x00038EC4 File Offset: 0x000370C4
		// (set) Token: 0x060021AA RID: 8618 RVA: 0x00038EDC File Offset: 0x000370DC
		public StencilOp failOperationFront
		{
			get
			{
				return (StencilOp)this.m_FailOperationFront;
			}
			set
			{
				this.m_FailOperationFront = (byte)value;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x00038EE8 File Offset: 0x000370E8
		// (set) Token: 0x060021AC RID: 8620 RVA: 0x00038F00 File Offset: 0x00037100
		public StencilOp zFailOperationFront
		{
			get
			{
				return (StencilOp)this.m_ZFailOperationFront;
			}
			set
			{
				this.m_ZFailOperationFront = (byte)value;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060021AD RID: 8621 RVA: 0x00038F0C File Offset: 0x0003710C
		// (set) Token: 0x060021AE RID: 8622 RVA: 0x00038F24 File Offset: 0x00037124
		public CompareFunction compareFunctionBack
		{
			get
			{
				return (CompareFunction)this.m_CompareFunctionBack;
			}
			set
			{
				this.m_CompareFunctionBack = (byte)value;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060021AF RID: 8623 RVA: 0x00038F30 File Offset: 0x00037130
		// (set) Token: 0x060021B0 RID: 8624 RVA: 0x00038F48 File Offset: 0x00037148
		public StencilOp passOperationBack
		{
			get
			{
				return (StencilOp)this.m_PassOperationBack;
			}
			set
			{
				this.m_PassOperationBack = (byte)value;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060021B1 RID: 8625 RVA: 0x00038F54 File Offset: 0x00037154
		// (set) Token: 0x060021B2 RID: 8626 RVA: 0x00038F6C File Offset: 0x0003716C
		public StencilOp failOperationBack
		{
			get
			{
				return (StencilOp)this.m_FailOperationBack;
			}
			set
			{
				this.m_FailOperationBack = (byte)value;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x00038F78 File Offset: 0x00037178
		// (set) Token: 0x060021B4 RID: 8628 RVA: 0x00038F90 File Offset: 0x00037190
		public StencilOp zFailOperationBack
		{
			get
			{
				return (StencilOp)this.m_ZFailOperationBack;
			}
			set
			{
				this.m_ZFailOperationBack = (byte)value;
			}
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x00038F9C File Offset: 0x0003719C
		public bool Equals(StencilState other)
		{
			return this.m_Enabled == other.m_Enabled && this.m_ReadMask == other.m_ReadMask && this.m_WriteMask == other.m_WriteMask && this.m_CompareFunctionFront == other.m_CompareFunctionFront && this.m_PassOperationFront == other.m_PassOperationFront && this.m_FailOperationFront == other.m_FailOperationFront && this.m_ZFailOperationFront == other.m_ZFailOperationFront && this.m_CompareFunctionBack == other.m_CompareFunctionBack && this.m_PassOperationBack == other.m_PassOperationBack && this.m_FailOperationBack == other.m_FailOperationBack && this.m_ZFailOperationBack == other.m_ZFailOperationBack;
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x00039054 File Offset: 0x00037254
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is StencilState && this.Equals((StencilState)obj);
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0003908C File Offset: 0x0003728C
		public override int GetHashCode()
		{
			int num = this.m_Enabled.GetHashCode();
			num = (num * 397) ^ this.m_ReadMask.GetHashCode();
			num = (num * 397) ^ this.m_WriteMask.GetHashCode();
			num = (num * 397) ^ this.m_CompareFunctionFront.GetHashCode();
			num = (num * 397) ^ this.m_PassOperationFront.GetHashCode();
			num = (num * 397) ^ this.m_FailOperationFront.GetHashCode();
			num = (num * 397) ^ this.m_ZFailOperationFront.GetHashCode();
			num = (num * 397) ^ this.m_CompareFunctionBack.GetHashCode();
			num = (num * 397) ^ this.m_PassOperationBack.GetHashCode();
			num = (num * 397) ^ this.m_FailOperationBack.GetHashCode();
			return (num * 397) ^ this.m_ZFailOperationBack.GetHashCode();
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00039174 File Offset: 0x00037374
		public static bool operator ==(StencilState left, StencilState right)
		{
			return left.Equals(right);
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x00039190 File Offset: 0x00037390
		public static bool operator !=(StencilState left, StencilState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C6B RID: 3179
		private byte m_Enabled;

		// Token: 0x04000C6C RID: 3180
		private byte m_ReadMask;

		// Token: 0x04000C6D RID: 3181
		private byte m_WriteMask;

		// Token: 0x04000C6E RID: 3182
		private byte m_Padding;

		// Token: 0x04000C6F RID: 3183
		private byte m_CompareFunctionFront;

		// Token: 0x04000C70 RID: 3184
		private byte m_PassOperationFront;

		// Token: 0x04000C71 RID: 3185
		private byte m_FailOperationFront;

		// Token: 0x04000C72 RID: 3186
		private byte m_ZFailOperationFront;

		// Token: 0x04000C73 RID: 3187
		private byte m_CompareFunctionBack;

		// Token: 0x04000C74 RID: 3188
		private byte m_PassOperationBack;

		// Token: 0x04000C75 RID: 3189
		private byte m_FailOperationBack;

		// Token: 0x04000C76 RID: 3190
		private byte m_ZFailOperationBack;
	}
}
