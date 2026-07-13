using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200036F RID: 879
	[ComVisible(true)]
	public struct OpCode
	{
		// Token: 0x06002846 RID: 10310 RVA: 0x0008EBCC File Offset: 0x0008CDCC
		internal OpCode(int p, int q)
		{
			this.op1 = (byte)(p & 255);
			this.op2 = (byte)((p >> 8) & 255);
			this.push = (byte)((p >> 16) & 255);
			this.pop = (byte)((p >> 24) & 255);
			this.size = (byte)(q & 255);
			this.type = (byte)((q >> 8) & 255);
			this.args = (byte)((q >> 16) & 255);
			this.flow = (byte)((q >> 24) & 255);
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x0008EC59 File Offset: 0x0008CE59
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x0008EC68 File Offset: 0x0008CE68
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is OpCode))
			{
				return false;
			}
			OpCode opCode = (OpCode)obj;
			return opCode.op1 == this.op1 && opCode.op2 == this.op2;
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x0008ECA7 File Offset: 0x0008CEA7
		public bool Equals(OpCode obj)
		{
			return obj.op1 == this.op1 && obj.op2 == this.op2;
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x0008ECC7 File Offset: 0x0008CEC7
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x0008ECCF File Offset: 0x0008CECF
		public string Name
		{
			get
			{
				if (this.op1 == 255)
				{
					return OpCodeNames.names[(int)this.op2];
				}
				return OpCodeNames.names[256 + (int)this.op2];
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0008ECFD File Offset: 0x0008CEFD
		public int Size
		{
			get
			{
				return (int)this.size;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x0008ED05 File Offset: 0x0008CF05
		public OpCodeType OpCodeType
		{
			get
			{
				return (OpCodeType)this.type;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x0008ED0D File Offset: 0x0008CF0D
		public OperandType OperandType
		{
			get
			{
				return (OperandType)this.args;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x0600284F RID: 10319 RVA: 0x0008ED15 File Offset: 0x0008CF15
		public FlowControl FlowControl
		{
			get
			{
				return (FlowControl)this.flow;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x0008ED1D File Offset: 0x0008CF1D
		public StackBehaviour StackBehaviourPop
		{
			get
			{
				return (StackBehaviour)this.pop;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x0008ED25 File Offset: 0x0008CF25
		public StackBehaviour StackBehaviourPush
		{
			get
			{
				return (StackBehaviour)this.push;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x0008ED2D File Offset: 0x0008CF2D
		public short Value
		{
			get
			{
				if (this.size == 1)
				{
					return (short)this.op2;
				}
				return (short)(((int)this.op1 << 8) | (int)this.op2);
			}
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x0008ED4F File Offset: 0x0008CF4F
		public static bool operator ==(OpCode a, OpCode b)
		{
			return a.op1 == b.op1 && a.op2 == b.op2;
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x0008ED6F File Offset: 0x0008CF6F
		public static bool operator !=(OpCode a, OpCode b)
		{
			return a.op1 != b.op1 || a.op2 != b.op2;
		}

		// Token: 0x040014A6 RID: 5286
		internal byte op1;

		// Token: 0x040014A7 RID: 5287
		internal byte op2;

		// Token: 0x040014A8 RID: 5288
		private byte push;

		// Token: 0x040014A9 RID: 5289
		private byte pop;

		// Token: 0x040014AA RID: 5290
		private byte size;

		// Token: 0x040014AB RID: 5291
		private byte type;

		// Token: 0x040014AC RID: 5292
		private byte args;

		// Token: 0x040014AD RID: 5293
		private byte flow;
	}
}
