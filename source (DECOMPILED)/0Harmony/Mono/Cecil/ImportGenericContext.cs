using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000238 RID: 568
	internal struct ImportGenericContext
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0002939C File Offset: 0x0002759C
		public bool IsEmpty
		{
			get
			{
				return this.stack == null;
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x000293A7 File Offset: 0x000275A7
		public ImportGenericContext(IGenericParameterProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			this.stack = null;
			this.Push(provider);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x000293C5 File Offset: 0x000275C5
		public void Push(IGenericParameterProvider provider)
		{
			if (this.stack == null)
			{
				this.stack = new Collection<IGenericParameterProvider>(1) { provider };
				return;
			}
			this.stack.Add(provider);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000293EF File Offset: 0x000275EF
		public void Pop()
		{
			this.stack.RemoveAt(this.stack.Count - 1);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0002940C File Offset: 0x0002760C
		public TypeReference MethodParameter(string method, int position)
		{
			for (int i = this.stack.Count - 1; i >= 0; i--)
			{
				MethodReference methodReference = this.stack[i] as MethodReference;
				if (methodReference != null && !(method != this.NormalizeMethodName(methodReference)))
				{
					return methodReference.GenericParameters[position];
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00029467 File Offset: 0x00027667
		public string NormalizeMethodName(MethodReference method)
		{
			return method.DeclaringType.GetElementType().FullName + "." + method.Name;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0002948C File Offset: 0x0002768C
		public TypeReference TypeParameter(string type, int position)
		{
			for (int i = this.stack.Count - 1; i >= 0; i--)
			{
				TypeReference typeReference = ImportGenericContext.GenericTypeFor(this.stack[i]);
				if (!(typeReference.FullName != type))
				{
					return typeReference.GenericParameters[position];
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x000294E4 File Offset: 0x000276E4
		private static TypeReference GenericTypeFor(IGenericParameterProvider context)
		{
			TypeReference typeReference = context as TypeReference;
			if (typeReference != null)
			{
				return typeReference.GetElementType();
			}
			MethodReference methodReference = context as MethodReference;
			if (methodReference != null)
			{
				return methodReference.DeclaringType.GetElementType();
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00029520 File Offset: 0x00027720
		public static ImportGenericContext For(IGenericParameterProvider context)
		{
			if (context == null)
			{
				return default(ImportGenericContext);
			}
			return new ImportGenericContext(context);
		}

		// Token: 0x04000368 RID: 872
		private Collection<IGenericParameterProvider> stack;
	}
}
