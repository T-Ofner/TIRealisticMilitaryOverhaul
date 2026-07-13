using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F1 RID: 753
	internal sealed class VariableDebugInformation : DebugInformation
	{
		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0003DCA6 File Offset: 0x0003BEA6
		public int Index
		{
			get
			{
				return this.index.Index;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x0003DCB3 File Offset: 0x0003BEB3
		// (set) Token: 0x06001341 RID: 4929 RVA: 0x0003DCBB File Offset: 0x0003BEBB
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x0003DCC4 File Offset: 0x0003BEC4
		// (set) Token: 0x06001343 RID: 4931 RVA: 0x0003DCCC File Offset: 0x0003BECC
		public VariableAttributes Attributes
		{
			get
			{
				return (VariableAttributes)this.attributes;
			}
			set
			{
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x0003DCD5 File Offset: 0x0003BED5
		// (set) Token: 0x06001345 RID: 4933 RVA: 0x0003DCE3 File Offset: 0x0003BEE3
		public bool IsDebuggerHidden
		{
			get
			{
				return this.attributes.GetAttributes(1);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1, value);
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0003DCF8 File Offset: 0x0003BEF8
		internal VariableDebugInformation(int index, string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.index = new VariableIndex(index);
			this.name = name;
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0003DD24 File Offset: 0x0003BF24
		public VariableDebugInformation(VariableDefinition variable, string name)
		{
			if (variable == null)
			{
				throw new ArgumentNullException("variable");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.index = new VariableIndex(variable);
			this.name = name;
			this.token = new MetadataToken(TokenType.LocalVariable);
		}

		// Token: 0x04000992 RID: 2450
		private string name;

		// Token: 0x04000993 RID: 2451
		private ushort attributes;

		// Token: 0x04000994 RID: 2452
		internal VariableIndex index;
	}
}
