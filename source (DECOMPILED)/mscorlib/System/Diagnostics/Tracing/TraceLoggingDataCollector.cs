using System;
using System.Security;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AE4 RID: 2788
	[SecuritySafeCritical]
	internal class TraceLoggingDataCollector
	{
		// Token: 0x06006410 RID: 25616 RVA: 0x00002111 File Offset: 0x00000311
		private TraceLoggingDataCollector()
		{
		}

		// Token: 0x06006411 RID: 25617 RVA: 0x00144C18 File Offset: 0x00142E18
		public int BeginBufferedArray()
		{
			return DataCollector.ThreadInstance.BeginBufferedArray();
		}

		// Token: 0x06006412 RID: 25618 RVA: 0x00144C24 File Offset: 0x00142E24
		public void EndBufferedArray(int bookmark, int count)
		{
			DataCollector.ThreadInstance.EndBufferedArray(bookmark, count);
		}

		// Token: 0x06006413 RID: 25619 RVA: 0x00002119 File Offset: 0x00000319
		public TraceLoggingDataCollector AddGroup()
		{
			return this;
		}

		// Token: 0x06006414 RID: 25620 RVA: 0x00144C32 File Offset: 0x00142E32
		public unsafe void AddScalar(bool value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 1);
		}

		// Token: 0x06006415 RID: 25621 RVA: 0x00144C32 File Offset: 0x00142E32
		public unsafe void AddScalar(sbyte value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 1);
		}

		// Token: 0x06006416 RID: 25622 RVA: 0x00144C32 File Offset: 0x00142E32
		public unsafe void AddScalar(byte value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 1);
		}

		// Token: 0x06006417 RID: 25623 RVA: 0x00144C42 File Offset: 0x00142E42
		public unsafe void AddScalar(short value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 2);
		}

		// Token: 0x06006418 RID: 25624 RVA: 0x00144C42 File Offset: 0x00142E42
		public unsafe void AddScalar(ushort value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 2);
		}

		// Token: 0x06006419 RID: 25625 RVA: 0x00144C52 File Offset: 0x00142E52
		public unsafe void AddScalar(int value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 4);
		}

		// Token: 0x0600641A RID: 25626 RVA: 0x00144C52 File Offset: 0x00142E52
		public unsafe void AddScalar(uint value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 4);
		}

		// Token: 0x0600641B RID: 25627 RVA: 0x00144C62 File Offset: 0x00142E62
		public unsafe void AddScalar(long value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 8);
		}

		// Token: 0x0600641C RID: 25628 RVA: 0x00144C62 File Offset: 0x00142E62
		public unsafe void AddScalar(ulong value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 8);
		}

		// Token: 0x0600641D RID: 25629 RVA: 0x00144C72 File Offset: 0x00142E72
		public unsafe void AddScalar(IntPtr value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), IntPtr.Size);
		}

		// Token: 0x0600641E RID: 25630 RVA: 0x00144C86 File Offset: 0x00142E86
		public unsafe void AddScalar(UIntPtr value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), UIntPtr.Size);
		}

		// Token: 0x0600641F RID: 25631 RVA: 0x00144C52 File Offset: 0x00142E52
		public unsafe void AddScalar(float value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 4);
		}

		// Token: 0x06006420 RID: 25632 RVA: 0x00144C62 File Offset: 0x00142E62
		public unsafe void AddScalar(double value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 8);
		}

		// Token: 0x06006421 RID: 25633 RVA: 0x00144C42 File Offset: 0x00142E42
		public unsafe void AddScalar(char value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 2);
		}

		// Token: 0x06006422 RID: 25634 RVA: 0x00144C9A File Offset: 0x00142E9A
		public unsafe void AddScalar(Guid value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 16);
		}

		// Token: 0x06006423 RID: 25635 RVA: 0x00144CAB File Offset: 0x00142EAB
		public void AddBinary(string value)
		{
			DataCollector.ThreadInstance.AddBinary(value, (value == null) ? 0 : (value.Length * 2));
		}

		// Token: 0x06006424 RID: 25636 RVA: 0x00144CC6 File Offset: 0x00142EC6
		public void AddBinary(byte[] value)
		{
			DataCollector.ThreadInstance.AddBinary(value, (value == null) ? 0 : value.Length);
		}

		// Token: 0x06006425 RID: 25637 RVA: 0x00144CDC File Offset: 0x00142EDC
		public void AddArray(bool[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 1);
		}

		// Token: 0x06006426 RID: 25638 RVA: 0x00144CDC File Offset: 0x00142EDC
		public void AddArray(sbyte[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 1);
		}

		// Token: 0x06006427 RID: 25639 RVA: 0x00144CF3 File Offset: 0x00142EF3
		public void AddArray(short[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 2);
		}

		// Token: 0x06006428 RID: 25640 RVA: 0x00144CF3 File Offset: 0x00142EF3
		public void AddArray(ushort[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 2);
		}

		// Token: 0x06006429 RID: 25641 RVA: 0x00144D0A File Offset: 0x00142F0A
		public void AddArray(int[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 4);
		}

		// Token: 0x0600642A RID: 25642 RVA: 0x00144D0A File Offset: 0x00142F0A
		public void AddArray(uint[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 4);
		}

		// Token: 0x0600642B RID: 25643 RVA: 0x00144D21 File Offset: 0x00142F21
		public void AddArray(long[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 8);
		}

		// Token: 0x0600642C RID: 25644 RVA: 0x00144D21 File Offset: 0x00142F21
		public void AddArray(ulong[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 8);
		}

		// Token: 0x0600642D RID: 25645 RVA: 0x00144D38 File Offset: 0x00142F38
		public void AddArray(IntPtr[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, IntPtr.Size);
		}

		// Token: 0x0600642E RID: 25646 RVA: 0x00144D53 File Offset: 0x00142F53
		public void AddArray(UIntPtr[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, UIntPtr.Size);
		}

		// Token: 0x0600642F RID: 25647 RVA: 0x00144D0A File Offset: 0x00142F0A
		public void AddArray(float[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 4);
		}

		// Token: 0x06006430 RID: 25648 RVA: 0x00144D21 File Offset: 0x00142F21
		public void AddArray(double[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 8);
		}

		// Token: 0x06006431 RID: 25649 RVA: 0x00144CF3 File Offset: 0x00142EF3
		public void AddArray(char[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 2);
		}

		// Token: 0x06006432 RID: 25650 RVA: 0x00144D6E File Offset: 0x00142F6E
		public void AddArray(Guid[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 16);
		}

		// Token: 0x06006433 RID: 25651 RVA: 0x00144CDC File Offset: 0x00142EDC
		public void AddCustom(byte[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 1);
		}

		// Token: 0x0400319B RID: 12699
		internal static readonly TraceLoggingDataCollector Instance = new TraceLoggingDataCollector();
	}
}
