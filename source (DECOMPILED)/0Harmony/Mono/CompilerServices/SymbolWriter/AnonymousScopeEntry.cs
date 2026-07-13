using System;
using System.Collections.Generic;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000323 RID: 803
	internal class AnonymousScopeEntry
	{
		// Token: 0x0600141B RID: 5147 RVA: 0x00040101 File Offset: 0x0003E301
		public AnonymousScopeEntry(int id)
		{
			this.ID = id;
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x00040128 File Offset: 0x0003E328
		internal AnonymousScopeEntry(MyBinaryReader reader)
		{
			this.ID = reader.ReadLeb128();
			int num = reader.ReadLeb128();
			for (int i = 0; i < num; i++)
			{
				this.captured_vars.Add(new CapturedVariable(reader));
			}
			int num2 = reader.ReadLeb128();
			for (int j = 0; j < num2; j++)
			{
				this.captured_scopes.Add(new CapturedScope(reader));
			}
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x000401A5 File Offset: 0x0003E3A5
		internal void AddCapturedVariable(string name, string captured_name, CapturedVariable.CapturedKind kind)
		{
			this.captured_vars.Add(new CapturedVariable(name, captured_name, kind));
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x000401BC File Offset: 0x0003E3BC
		public CapturedVariable[] CapturedVariables
		{
			get
			{
				CapturedVariable[] array = new CapturedVariable[this.captured_vars.Count];
				this.captured_vars.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x000401E8 File Offset: 0x0003E3E8
		internal void AddCapturedScope(int scope, string captured_name)
		{
			this.captured_scopes.Add(new CapturedScope(scope, captured_name));
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x000401FC File Offset: 0x0003E3FC
		public CapturedScope[] CapturedScopes
		{
			get
			{
				CapturedScope[] array = new CapturedScope[this.captured_scopes.Count];
				this.captured_scopes.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00040228 File Offset: 0x0003E428
		internal void Write(MyBinaryWriter bw)
		{
			bw.WriteLeb128(this.ID);
			bw.WriteLeb128(this.captured_vars.Count);
			foreach (CapturedVariable capturedVariable in this.captured_vars)
			{
				capturedVariable.Write(bw);
			}
			bw.WriteLeb128(this.captured_scopes.Count);
			foreach (CapturedScope capturedScope in this.captured_scopes)
			{
				capturedScope.Write(bw);
			}
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x000402F0 File Offset: 0x0003E4F0
		public override string ToString()
		{
			return string.Format("[AnonymousScope {0}]", this.ID);
		}

		// Token: 0x04000A31 RID: 2609
		public readonly int ID;

		// Token: 0x04000A32 RID: 2610
		private List<CapturedVariable> captured_vars = new List<CapturedVariable>();

		// Token: 0x04000A33 RID: 2611
		private List<CapturedScope> captured_scopes = new List<CapturedScope>();
	}
}
