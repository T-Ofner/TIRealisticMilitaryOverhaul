using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono.Cecil;
using MonoMod.Utils;

namespace HarmonyLib
{
	// Token: 0x02000076 RID: 118
	internal class InlineSignature : ICallSiteGenerator
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000D355 File Offset: 0x0000B555
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0000D35D File Offset: 0x0000B55D
		public bool HasThis { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000D366 File Offset: 0x0000B566
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000D36E File Offset: 0x0000B56E
		public bool ExplicitThis { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000D377 File Offset: 0x0000B577
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000D37F File Offset: 0x0000B57F
		public CallingConvention CallingConvention { get; set; } = CallingConvention.Winapi;

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000D388 File Offset: 0x0000B588
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000D390 File Offset: 0x0000B590
		public List<object> Parameters { get; set; } = new List<object>();

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000D399 File Offset: 0x0000B599
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000D3A1 File Offset: 0x0000B5A1
		public object ReturnType { get; set; } = typeof(void);

		// Token: 0x06000223 RID: 547 RVA: 0x0000D3AC File Offset: 0x0000B5AC
		public override string ToString()
		{
			Type type = this.ReturnType as Type;
			string text;
			if (type == null)
			{
				object returnType = this.ReturnType;
				text = ((returnType != null) ? returnType.ToString() : null);
			}
			else
			{
				text = type.FullDescription();
			}
			return text + " (" + this.Parameters.Join<object>(delegate(object p)
			{
				Type type2 = p as Type;
				if (type2 != null)
				{
					return type2.FullDescription();
				}
				if (p == null)
				{
					return null;
				}
				return p.ToString();
			}, ", ") + ")";
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000D420 File Offset: 0x0000B620
		internal static TypeReference GetTypeReference(ModuleDefinition module, object param)
		{
			Type type = param as Type;
			TypeReference typeReference;
			if (type == null)
			{
				InlineSignature inlineSignature = param as InlineSignature;
				if (inlineSignature == null)
				{
					InlineSignature.ModifierType modifierType = param as InlineSignature.ModifierType;
					if (modifierType == null)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
						defaultInterpolatedStringHandler.AppendLiteral("Unsupported inline signature parameter type: ");
						defaultInterpolatedStringHandler.AppendFormatted<object>(param);
						defaultInterpolatedStringHandler.AppendLiteral(" (");
						defaultInterpolatedStringHandler.AppendFormatted((param != null) ? param.GetType().FullDescription() : null);
						defaultInterpolatedStringHandler.AppendLiteral(")");
						throw new NotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					typeReference = modifierType.ToTypeReference(module);
				}
				else
				{
					typeReference = inlineSignature.ToFunctionPointer(module);
				}
			}
			else
			{
				typeReference = module.ImportReference(type);
			}
			return typeReference;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000D4C8 File Offset: 0x0000B6C8
		Mono.Cecil.CallSite ICallSiteGenerator.ToCallSite(ModuleDefinition module)
		{
			Mono.Cecil.CallSite callSite = new Mono.Cecil.CallSite(InlineSignature.GetTypeReference(module, this.ReturnType))
			{
				HasThis = this.HasThis,
				ExplicitThis = this.ExplicitThis,
				CallingConvention = (MethodCallingConvention)((byte)this.CallingConvention - 1)
			};
			foreach (object obj in this.Parameters)
			{
				callSite.Parameters.Add(new ParameterDefinition(InlineSignature.GetTypeReference(module, obj)));
			}
			return callSite;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D568 File Offset: 0x0000B768
		private FunctionPointerType ToFunctionPointer(ModuleDefinition module)
		{
			FunctionPointerType functionPointerType = new FunctionPointerType
			{
				ReturnType = InlineSignature.GetTypeReference(module, this.ReturnType),
				HasThis = this.HasThis,
				ExplicitThis = this.ExplicitThis,
				CallingConvention = (MethodCallingConvention)((byte)this.CallingConvention - 1)
			};
			foreach (object obj in this.Parameters)
			{
				functionPointerType.Parameters.Add(new ParameterDefinition(InlineSignature.GetTypeReference(module, obj)));
			}
			return functionPointerType;
		}

		// Token: 0x02000077 RID: 119
		public class ModifierType
		{
			// Token: 0x06000228 RID: 552 RVA: 0x0000D638 File Offset: 0x0000B838
			public override string ToString()
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				Type type = this.Type as Type;
				string text;
				if (type == null)
				{
					object type2 = this.Type;
					text = ((type2 != null) ? type2.ToString() : null);
				}
				else
				{
					text = type.FullDescription();
				}
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(" mod");
				defaultInterpolatedStringHandler.AppendFormatted(this.IsOptional ? "opt" : "req");
				defaultInterpolatedStringHandler.AppendLiteral("(");
				Type modifier = this.Modifier;
				defaultInterpolatedStringHandler.AppendFormatted((modifier != null) ? modifier.FullDescription() : null);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}

			// Token: 0x06000229 RID: 553 RVA: 0x0000D6E0 File Offset: 0x0000B8E0
			internal TypeReference ToTypeReference(ModuleDefinition module)
			{
				if (this.IsOptional)
				{
					return new OptionalModifierType(module.ImportReference(this.Modifier), InlineSignature.GetTypeReference(module, this.Type));
				}
				return new RequiredModifierType(module.ImportReference(this.Modifier), InlineSignature.GetTypeReference(module, this.Type));
			}

			// Token: 0x04000151 RID: 337
			public bool IsOptional;

			// Token: 0x04000152 RID: 338
			public Type Modifier;

			// Token: 0x04000153 RID: 339
			public object Type;
		}
	}
}
