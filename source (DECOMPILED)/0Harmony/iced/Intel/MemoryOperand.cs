using System;

namespace Iced.Intel
{
	// Token: 0x02000627 RID: 1575
	internal readonly struct MemoryOperand
	{
		// Token: 0x060021E2 RID: 8674 RVA: 0x0006E050 File Offset: 0x0006C250
		public MemoryOperand(Register @base, Register index, int scale, long displacement, int displSize, bool isBroadcast, Register segmentPrefix)
		{
			this.SegmentPrefix = segmentPrefix;
			this.Base = @base;
			this.Index = index;
			this.Scale = scale;
			this.Displacement = displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = isBroadcast;
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x0006E087 File Offset: 0x0006C287
		public MemoryOperand(Register @base, Register index, int scale, bool isBroadcast, Register segmentPrefix)
		{
			this.SegmentPrefix = segmentPrefix;
			this.Base = @base;
			this.Index = index;
			this.Scale = scale;
			this.Displacement = 0L;
			this.DisplSize = 0;
			this.IsBroadcast = isBroadcast;
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x0006E0BD File Offset: 0x0006C2BD
		public MemoryOperand(Register @base, long displacement, int displSize, bool isBroadcast, Register segmentPrefix)
		{
			this.SegmentPrefix = segmentPrefix;
			this.Base = @base;
			this.Index = Register.None;
			this.Scale = 1;
			this.Displacement = displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = isBroadcast;
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x0006E0F2 File Offset: 0x0006C2F2
		public MemoryOperand(Register index, int scale, long displacement, int displSize, bool isBroadcast, Register segmentPrefix)
		{
			this.SegmentPrefix = segmentPrefix;
			this.Base = Register.None;
			this.Index = index;
			this.Scale = scale;
			this.Displacement = displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = isBroadcast;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x0006E128 File Offset: 0x0006C328
		public MemoryOperand(Register @base, long displacement, bool isBroadcast, Register segmentPrefix)
		{
			this.SegmentPrefix = segmentPrefix;
			this.Base = @base;
			this.Index = Register.None;
			this.Scale = 1;
			this.Displacement = displacement;
			this.DisplSize = 1;
			this.IsBroadcast = isBroadcast;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x0006E15C File Offset: 0x0006C35C
		public MemoryOperand(Register @base, Register index, int scale, long displacement, int displSize)
		{
			this.SegmentPrefix = Register.None;
			this.Base = @base;
			this.Index = index;
			this.Scale = scale;
			this.Displacement = displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = false;
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x0006E191 File Offset: 0x0006C391
		public MemoryOperand(Register @base, Register index, int scale)
		{
			this.SegmentPrefix = Register.None;
			this.Base = @base;
			this.Index = index;
			this.Scale = scale;
			this.Displacement = 0L;
			this.DisplSize = 0;
			this.IsBroadcast = false;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x0006E1C5 File Offset: 0x0006C3C5
		public MemoryOperand(Register @base, Register index)
		{
			this.SegmentPrefix = Register.None;
			this.Base = @base;
			this.Index = index;
			this.Scale = 1;
			this.Displacement = 0L;
			this.DisplSize = 0;
			this.IsBroadcast = false;
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0006E1F9 File Offset: 0x0006C3F9
		public MemoryOperand(Register @base, long displacement, int displSize)
		{
			this.SegmentPrefix = Register.None;
			this.Base = @base;
			this.Index = Register.None;
			this.Scale = 1;
			this.Displacement = displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = false;
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x0006E22C File Offset: 0x0006C42C
		public MemoryOperand(Register index, int scale, long displacement, int displSize)
		{
			this.SegmentPrefix = Register.None;
			this.Base = Register.None;
			this.Index = index;
			this.Scale = scale;
			this.Displacement = displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = false;
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x0006E260 File Offset: 0x0006C460
		public MemoryOperand(Register @base, long displacement)
		{
			this.SegmentPrefix = Register.None;
			this.Base = @base;
			this.Index = Register.None;
			this.Scale = 1;
			this.Displacement = displacement;
			this.DisplSize = 1;
			this.IsBroadcast = false;
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x0006E293 File Offset: 0x0006C493
		public MemoryOperand(Register @base)
		{
			this.SegmentPrefix = Register.None;
			this.Base = @base;
			this.Index = Register.None;
			this.Scale = 1;
			this.Displacement = 0L;
			this.DisplSize = 0;
			this.IsBroadcast = false;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0006E2C7 File Offset: 0x0006C4C7
		public MemoryOperand(ulong displacement, int displSize)
		{
			this.SegmentPrefix = Register.None;
			this.Base = Register.None;
			this.Index = Register.None;
			this.Scale = 1;
			this.Displacement = (long)displacement;
			this.DisplSize = displSize;
			this.IsBroadcast = false;
		}

		// Token: 0x04002A27 RID: 10791
		public readonly Register SegmentPrefix;

		// Token: 0x04002A28 RID: 10792
		public readonly Register Base;

		// Token: 0x04002A29 RID: 10793
		public readonly Register Index;

		// Token: 0x04002A2A RID: 10794
		public readonly int Scale;

		// Token: 0x04002A2B RID: 10795
		public readonly long Displacement;

		// Token: 0x04002A2C RID: 10796
		public readonly int DisplSize;

		// Token: 0x04002A2D RID: 10797
		public readonly bool IsBroadcast;
	}
}
