using System;
using System.Collections.Generic;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000288 RID: 648
	internal sealed class TypeDefinitionCollection : Collection<TypeDefinition>
	{
		// Token: 0x06000FF2 RID: 4082 RVA: 0x0002FF3F File Offset: 0x0002E13F
		internal TypeDefinitionCollection(ModuleDefinition container)
		{
			this.container = container;
			this.name_cache = new Dictionary<Row<string, string>, TypeDefinition>(new RowEqualityComparer());
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0002FF5E File Offset: 0x0002E15E
		internal TypeDefinitionCollection(ModuleDefinition container, int capacity)
			: base(capacity)
		{
			this.container = container;
			this.name_cache = new Dictionary<Row<string, string>, TypeDefinition>(capacity, new RowEqualityComparer());
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0002FF7F File Offset: 0x0002E17F
		protected override void OnAdd(TypeDefinition item, int index)
		{
			this.Attach(item);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0002FF7F File Offset: 0x0002E17F
		protected override void OnSet(TypeDefinition item, int index)
		{
			this.Attach(item);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0002FF7F File Offset: 0x0002E17F
		protected override void OnInsert(TypeDefinition item, int index)
		{
			this.Attach(item);
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0002FF88 File Offset: 0x0002E188
		protected override void OnRemove(TypeDefinition item, int index)
		{
			this.Detach(item);
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0002FF94 File Offset: 0x0002E194
		protected override void OnClear()
		{
			foreach (TypeDefinition typeDefinition in this)
			{
				this.Detach(typeDefinition);
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
		private void Attach(TypeDefinition type)
		{
			if (type.Module != null && type.Module != this.container)
			{
				throw new ArgumentException("Type already attached");
			}
			type.module = this.container;
			type.scope = this.container;
			this.name_cache[new Row<string, string>(type.Namespace, type.Name)] = type;
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00030047 File Offset: 0x0002E247
		private void Detach(TypeDefinition type)
		{
			type.module = null;
			type.scope = null;
			this.name_cache.Remove(new Row<string, string>(type.Namespace, type.Name));
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00030074 File Offset: 0x0002E274
		public TypeDefinition GetType(string fullname)
		{
			string text;
			string text2;
			TypeParser.SplitFullName(fullname, out text, out text2);
			return this.GetType(text, text2);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00030094 File Offset: 0x0002E294
		public TypeDefinition GetType(string @namespace, string name)
		{
			TypeDefinition typeDefinition;
			if (this.name_cache.TryGetValue(new Row<string, string>(@namespace, name), out typeDefinition))
			{
				return typeDefinition;
			}
			return null;
		}

		// Token: 0x04000566 RID: 1382
		private readonly ModuleDefinition container;

		// Token: 0x04000567 RID: 1383
		private readonly Dictionary<Row<string, string>, TypeDefinition> name_cache;
	}
}
