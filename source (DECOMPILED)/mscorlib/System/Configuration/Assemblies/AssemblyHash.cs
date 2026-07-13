using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Assemblies
{
	// Token: 0x02000260 RID: 608
	[Obsolete]
	[ComVisible(true)]
	[Serializable]
	public struct AssemblyHash : ICloneable
	{
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x00069BF4 File Offset: 0x00067DF4
		// (set) Token: 0x06001C1A RID: 7194 RVA: 0x00069BFC File Offset: 0x00067DFC
		[Obsolete]
		public AssemblyHashAlgorithm Algorithm
		{
			get
			{
				return this._algorithm;
			}
			set
			{
				this._algorithm = value;
			}
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x00069C05 File Offset: 0x00067E05
		[Obsolete]
		public AssemblyHash(AssemblyHashAlgorithm algorithm, byte[] value)
		{
			this._algorithm = algorithm;
			if (value != null)
			{
				this._value = (byte[])value.Clone();
				return;
			}
			this._value = null;
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x00069C2A File Offset: 0x00067E2A
		[Obsolete]
		public AssemblyHash(byte[] value)
		{
			this = new AssemblyHash(AssemblyHashAlgorithm.SHA1, value);
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x00069C38 File Offset: 0x00067E38
		[Obsolete]
		public object Clone()
		{
			return new AssemblyHash(this._algorithm, this._value);
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x00069C50 File Offset: 0x00067E50
		[Obsolete]
		public byte[] GetValue()
		{
			return this._value;
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x00069C58 File Offset: 0x00067E58
		[Obsolete]
		public void SetValue(byte[] value)
		{
			this._value = value;
		}

		// Token: 0x04000FAB RID: 4011
		private AssemblyHashAlgorithm _algorithm;

		// Token: 0x04000FAC RID: 4012
		private byte[] _value;

		// Token: 0x04000FAD RID: 4013
		[Obsolete]
		public static readonly AssemblyHash Empty = new AssemblyHash(AssemblyHashAlgorithm.None, null);
	}
}
