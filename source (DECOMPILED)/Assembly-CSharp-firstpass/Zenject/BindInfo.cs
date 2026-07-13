using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200001D RID: 29
	public class BindInfo
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public BindInfo(List<Type> contractTypes, string contextInfo)
		{
			this.ContextInfo = contextInfo;
			this.Identifier = null;
			this.ContractTypes = contractTypes;
			this.ToTypes = new List<Type>();
			this.Arguments = new List<TypeValuePair>();
			this.ToChoice = ToChoices.Self;
			this.CopyIntoAllSubContainers = false;
			this.NonLazy = false;
			this.Scope = ScopeTypes.Unset;
			this.InvalidBindResponse = InvalidBindResponses.Assert;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003B31 File Offset: 0x00001D31
		public BindInfo(List<Type> contractTypes)
			: this(contractTypes, null)
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003B3B File Offset: 0x00001D3B
		public BindInfo(Type contractType)
			: this(new List<Type> { contractType })
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003B4F File Offset: 0x00001D4F
		public BindInfo()
			: this(new List<Type>())
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00003B5C File Offset: 0x00001D5C
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00003B64 File Offset: 0x00001D64
		public string ContextInfo { get; private set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00003B6D File Offset: 0x00001D6D
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00003B75 File Offset: 0x00001D75
		public bool RequireExplicitScope { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00003B7E File Offset: 0x00001D7E
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00003B86 File Offset: 0x00001D86
		public object Identifier { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00003B8F File Offset: 0x00001D8F
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00003B97 File Offset: 0x00001D97
		public List<Type> ContractTypes { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00003BA0 File Offset: 0x00001DA0
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00003BA8 File Offset: 0x00001DA8
		public bool CopyIntoAllSubContainers { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00003BB1 File Offset: 0x00001DB1
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00003BB9 File Offset: 0x00001DB9
		public InvalidBindResponses InvalidBindResponse { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00003BC2 File Offset: 0x00001DC2
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00003BCA File Offset: 0x00001DCA
		public bool NonLazy { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003BD3 File Offset: 0x00001DD3
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00003BDB File Offset: 0x00001DDB
		public BindingCondition Condition { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00003BE4 File Offset: 0x00001DE4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00003BEC File Offset: 0x00001DEC
		public ToChoices ToChoice { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00003BF5 File Offset: 0x00001DF5
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00003BFD File Offset: 0x00001DFD
		public List<Type> ToTypes { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00003C06 File Offset: 0x00001E06
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00003C0E File Offset: 0x00001E0E
		public ScopeTypes Scope { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00003C17 File Offset: 0x00001E17
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00003C1F File Offset: 0x00001E1F
		public object ConcreteIdentifier { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00003C28 File Offset: 0x00001E28
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00003C30 File Offset: 0x00001E30
		public List<TypeValuePair> Arguments { get; set; }
	}
}
