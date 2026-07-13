using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000227 RID: 551
	[ClassInterface(ClassInterfaceType.AutoDual)]
	[ComVisible(true)]
	[Serializable]
	public class Object
	{
		// Token: 0x06001A47 RID: 6727 RVA: 0x0003CBCA File Offset: 0x0003ADCA
		public virtual bool Equals(object obj)
		{
			return this == obj;
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00063930 File Offset: 0x00061B30
		public static bool Equals(object objA, object objB)
		{
			return objA == objB || (objA != null && objB != null && objA.Equals(objB));
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x00002194 File Offset: 0x00000394
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public Object()
		{
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x00002194 File Offset: 0x00000394
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected virtual void Finalize()
		{
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00063947 File Offset: 0x00061B47
		public virtual int GetHashCode()
		{
			return object.InternalGetHashCode(this);
		}

		// Token: 0x06001A4C RID: 6732
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Type GetType();

		// Token: 0x06001A4D RID: 6733
		[MethodImpl(MethodImplOptions.InternalCall)]
		protected extern object MemberwiseClone();

		// Token: 0x06001A4E RID: 6734 RVA: 0x0006394F File Offset: 0x00061B4F
		public virtual string ToString()
		{
			return this.GetType().ToString();
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0003CBCA File Offset: 0x0003ADCA
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static bool ReferenceEquals(object objA, object objB)
		{
			return objA == objB;
		}

		// Token: 0x06001A50 RID: 6736
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int InternalGetHashCode(object o);

		// Token: 0x06001A51 RID: 6737 RVA: 0x00002194 File Offset: 0x00000394
		private void FieldGetter(string typeName, string fieldName, ref object val)
		{
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00002194 File Offset: 0x00000394
		private void FieldSetter(string typeName, string fieldName, object val)
		{
		}
	}
}
