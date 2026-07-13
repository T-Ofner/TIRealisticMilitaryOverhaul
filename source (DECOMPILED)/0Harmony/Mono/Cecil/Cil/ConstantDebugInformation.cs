using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F2 RID: 754
	internal sealed class ConstantDebugInformation : DebugInformation
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x0003DD76 File Offset: 0x0003BF76
		// (set) Token: 0x06001349 RID: 4937 RVA: 0x0003DD7E File Offset: 0x0003BF7E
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

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x0003DD87 File Offset: 0x0003BF87
		// (set) Token: 0x0600134B RID: 4939 RVA: 0x0003DD8F File Offset: 0x0003BF8F
		public TypeReference ConstantType
		{
			get
			{
				return this.constant_type;
			}
			set
			{
				this.constant_type = value;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x0003DD98 File Offset: 0x0003BF98
		// (set) Token: 0x0600134D RID: 4941 RVA: 0x0003DDA0 File Offset: 0x0003BFA0
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0003DDA9 File Offset: 0x0003BFA9
		public ConstantDebugInformation(string name, TypeReference constant_type, object value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.name = name;
			this.constant_type = constant_type;
			this.value = value;
			this.token = new MetadataToken(TokenType.LocalConstant);
		}

		// Token: 0x04000995 RID: 2453
		private string name;

		// Token: 0x04000996 RID: 2454
		private TypeReference constant_type;

		// Token: 0x04000997 RID: 2455
		private object value;
	}
}
