using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000368 RID: 872
	[ComDefaultInterface(typeof(_LocalBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class LocalBuilder : LocalVariableInfo, _LocalBuilder
	{
		// Token: 0x0600274C RID: 10060 RVA: 0x0008BDCC File Offset: 0x00089FCC
		internal LocalBuilder(Type t, ILGenerator ilgen)
		{
			this.type = t;
			this.ilgen = ilgen;
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0008BDE2 File Offset: 0x00089FE2
		public void SetLocalSymInfo(string name, int startOffset, int endOffset)
		{
			this.name = name;
			this.startOffset = startOffset;
			this.endOffset = endOffset;
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x0008BDF9 File Offset: 0x00089FF9
		public void SetLocalSymInfo(string name)
		{
			this.SetLocalSymInfo(name, 0, 0);
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x0008208F File Offset: 0x0008028F
		public override Type LocalType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x0008207F File Offset: 0x0008027F
		public override bool IsPinned
		{
			get
			{
				return this.is_pinned;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x00082087 File Offset: 0x00080287
		public override int LocalIndex
		{
			get
			{
				return (int)this.position;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x0008BE04 File Offset: 0x0008A004
		internal string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06002753 RID: 10067 RVA: 0x0008BE0C File Offset: 0x0008A00C
		internal int StartOffset
		{
			get
			{
				return this.startOffset;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x0008BE14 File Offset: 0x0008A014
		internal int EndOffset
		{
			get
			{
				return this.endOffset;
			}
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0002126B File Offset: 0x0001F46B
		void _LocalBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x0002126B File Offset: 0x0001F46B
		void _LocalBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x0002126B File Offset: 0x0001F46B
		void _LocalBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x0002126B File Offset: 0x0001F46B
		void _LocalBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal LocalBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001461 RID: 5217
		private string name;

		// Token: 0x04001462 RID: 5218
		internal ILGenerator ilgen;

		// Token: 0x04001463 RID: 5219
		private int startOffset;

		// Token: 0x04001464 RID: 5220
		private int endOffset;
	}
}
