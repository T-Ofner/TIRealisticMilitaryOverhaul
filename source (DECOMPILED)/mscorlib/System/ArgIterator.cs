using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000205 RID: 517
	[StructLayout(LayoutKind.Auto)]
	public struct ArgIterator
	{
		// Token: 0x06001823 RID: 6179
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Setup(IntPtr argsp, IntPtr start);

		// Token: 0x06001824 RID: 6180 RVA: 0x0005D7C4 File Offset: 0x0005B9C4
		public ArgIterator(RuntimeArgumentHandle arglist)
		{
			this.sig = IntPtr.Zero;
			this.args = IntPtr.Zero;
			this.next_arg = (this.num_args = 0);
			this.Setup(arglist.args, IntPtr.Zero);
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0005D80C File Offset: 0x0005BA0C
		[CLSCompliant(false)]
		public unsafe ArgIterator(RuntimeArgumentHandle arglist, void* ptr)
		{
			this.sig = IntPtr.Zero;
			this.args = IntPtr.Zero;
			this.next_arg = (this.num_args = 0);
			this.Setup(arglist.args, (IntPtr)ptr);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0005D852 File Offset: 0x0005BA52
		public void End()
		{
			this.next_arg = this.num_args;
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0005D860 File Offset: 0x0005BA60
		public override bool Equals(object o)
		{
			throw new NotSupportedException(Locale.GetText("ArgIterator does not support Equals."));
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0005D871 File Offset: 0x0005BA71
		public override int GetHashCode()
		{
			return this.sig.GetHashCode();
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0005D87E File Offset: 0x0005BA7E
		[CLSCompliant(false)]
		public TypedReference GetNextArg()
		{
			if (this.num_args == this.next_arg)
			{
				throw new InvalidOperationException(Locale.GetText("Invalid iterator position."));
			}
			return this.IntGetNextArg();
		}

		// Token: 0x0600182A RID: 6186
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern TypedReference IntGetNextArg();

		// Token: 0x0600182B RID: 6187 RVA: 0x0005D8A4 File Offset: 0x0005BAA4
		[CLSCompliant(false)]
		public TypedReference GetNextArg(RuntimeTypeHandle rth)
		{
			if (this.num_args == this.next_arg)
			{
				throw new InvalidOperationException(Locale.GetText("Invalid iterator position."));
			}
			return this.IntGetNextArg(rth.Value);
		}

		// Token: 0x0600182C RID: 6188
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern TypedReference IntGetNextArg(IntPtr rth);

		// Token: 0x0600182D RID: 6189 RVA: 0x0005D8D1 File Offset: 0x0005BAD1
		public RuntimeTypeHandle GetNextArgType()
		{
			if (this.num_args == this.next_arg)
			{
				throw new InvalidOperationException(Locale.GetText("Invalid iterator position."));
			}
			return new RuntimeTypeHandle(this.IntGetNextArgType());
		}

		// Token: 0x0600182E RID: 6190
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern IntPtr IntGetNextArgType();

		// Token: 0x0600182F RID: 6191 RVA: 0x0005D8FC File Offset: 0x0005BAFC
		public int GetRemainingCount()
		{
			return this.num_args - this.next_arg;
		}

		// Token: 0x04000C7C RID: 3196
		private IntPtr sig;

		// Token: 0x04000C7D RID: 3197
		private IntPtr args;

		// Token: 0x04000C7E RID: 3198
		private int next_arg;

		// Token: 0x04000C7F RID: 3199
		private int num_args;
	}
}
