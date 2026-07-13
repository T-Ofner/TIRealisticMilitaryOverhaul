using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200009F RID: 159
	public class InjectContext
	{
		// Token: 0x06000384 RID: 900 RVA: 0x000099B4 File Offset: 0x00007BB4
		public InjectContext()
		{
			this.SourceType = InjectSources.Any;
			this.MemberName = "";
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000099CE File Offset: 0x00007BCE
		public InjectContext(DiContainer container, Type memberType)
			: this()
		{
			this.Container = container;
			this.MemberType = memberType;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000099E4 File Offset: 0x00007BE4
		public InjectContext(DiContainer container, Type memberType, object identifier)
			: this(container, memberType)
		{
			this.Identifier = identifier;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000099F5 File Offset: 0x00007BF5
		public InjectContext(DiContainer container, Type memberType, object identifier, bool optional)
			: this(container, memberType, identifier)
		{
			this.Optional = optional;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00009A08 File Offset: 0x00007C08
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00009A10 File Offset: 0x00007C10
		public Type ObjectType { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00009A19 File Offset: 0x00007C19
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00009A21 File Offset: 0x00007C21
		public InjectContext ParentContext { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00009A2A File Offset: 0x00007C2A
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00009A32 File Offset: 0x00007C32
		public object ObjectInstance { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00009A3B File Offset: 0x00007C3B
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00009A43 File Offset: 0x00007C43
		public object Identifier { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00009A4C File Offset: 0x00007C4C
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00009A54 File Offset: 0x00007C54
		public object ConcreteIdentifier { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00009A5D File Offset: 0x00007C5D
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00009A65 File Offset: 0x00007C65
		public string MemberName { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00009A6E File Offset: 0x00007C6E
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00009A76 File Offset: 0x00007C76
		public Type MemberType { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00009A7F File Offset: 0x00007C7F
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00009A87 File Offset: 0x00007C87
		public bool Optional { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00009A90 File Offset: 0x00007C90
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00009A98 File Offset: 0x00007C98
		public InjectSources SourceType { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00009AA1 File Offset: 0x00007CA1
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00009AA9 File Offset: 0x00007CA9
		public object FallBackValue { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00009AB2 File Offset: 0x00007CB2
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00009ABA File Offset: 0x00007CBA
		public DiContainer Container { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00009AC3 File Offset: 0x00007CC3
		public IEnumerable<InjectContext> ParentContexts
		{
			get
			{
				if (this.ParentContext == null)
				{
					yield break;
				}
				yield return this.ParentContext;
				foreach (InjectContext injectContext in this.ParentContext.ParentContexts)
				{
					yield return injectContext;
				}
				IEnumerator<InjectContext> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00009AD3 File Offset: 0x00007CD3
		public IEnumerable<InjectContext> ParentContextsAndSelf
		{
			get
			{
				yield return this;
				foreach (InjectContext injectContext in this.ParentContexts)
				{
					yield return injectContext;
				}
				IEnumerator<InjectContext> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00009AE3 File Offset: 0x00007CE3
		public IEnumerable<Type> AllObjectTypes
		{
			get
			{
				foreach (InjectContext injectContext in this.ParentContextsAndSelf)
				{
					if (injectContext.ObjectType != null)
					{
						yield return injectContext.ObjectType;
					}
				}
				IEnumerator<InjectContext> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00009AF3 File Offset: 0x00007CF3
		public BindingId GetBindingId()
		{
			return new BindingId(this.MemberType, this.Identifier);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00009B06 File Offset: 0x00007D06
		public InjectContext CreateSubContext(Type memberType)
		{
			return this.CreateSubContext(memberType, null);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00009B10 File Offset: 0x00007D10
		public InjectContext CreateSubContext(Type memberType, object identifier)
		{
			return new InjectContext
			{
				ParentContext = this,
				Identifier = identifier,
				MemberType = memberType,
				ConcreteIdentifier = null,
				MemberName = "",
				FallBackValue = null,
				ObjectType = this.ObjectType,
				ObjectInstance = this.ObjectInstance,
				Optional = this.Optional,
				SourceType = this.SourceType,
				Container = this.Container
			};
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00009B8C File Offset: 0x00007D8C
		public InjectContext Clone()
		{
			return new InjectContext
			{
				ObjectType = this.ObjectType,
				ParentContext = this.ParentContext,
				ObjectInstance = this.ObjectInstance,
				Identifier = this.Identifier,
				ConcreteIdentifier = this.ConcreteIdentifier,
				MemberType = this.MemberType,
				MemberName = this.MemberName,
				Optional = this.Optional,
				SourceType = this.SourceType,
				FallBackValue = this.FallBackValue,
				Container = this.Container
			};
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00009C24 File Offset: 0x00007E24
		public string GetObjectGraphString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (InjectContext injectContext in this.ParentContextsAndSelf.Reverse<InjectContext>())
			{
				if (!(injectContext.ObjectType == null))
				{
					stringBuilder.AppendLine(injectContext.ObjectType.Name());
				}
			}
			return stringBuilder.ToString();
		}
	}
}
