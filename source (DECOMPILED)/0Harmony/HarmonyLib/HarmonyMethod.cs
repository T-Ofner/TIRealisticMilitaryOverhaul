using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib
{
	// Token: 0x0200006C RID: 108
	public class HarmonyMethod
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0000CBDE File Offset: 0x0000ADDE
		public HarmonyMethod()
		{
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000CBF0 File Offset: 0x0000ADF0
		private void ImportMethod(MethodInfo theMethod)
		{
			this.method = theMethod;
			if (this.method != null)
			{
				List<HarmonyMethod> fromMethod = HarmonyMethodExtensions.GetFromMethod(this.method);
				if (fromMethod != null)
				{
					HarmonyMethod.Merge(fromMethod).CopyTo(this);
				}
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000CC27 File Offset: 0x0000AE27
		public HarmonyMethod(MethodInfo method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.ImportMethod(method);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000CC4B File Offset: 0x0000AE4B
		public HarmonyMethod(Delegate @delegate)
			: this(@delegate.Method)
		{
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000CC5C File Offset: 0x0000AE5C
		public HarmonyMethod(MethodInfo method, int priority = -1, string[] before = null, string[] after = null, bool? debug = null)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.ImportMethod(method);
			this.priority = priority;
			this.before = before;
			this.after = after;
			this.debug = debug;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000CCA9 File Offset: 0x0000AEA9
		public HarmonyMethod(Delegate @delegate, int priority = -1, string[] before = null, string[] after = null, bool? debug = null)
			: this(@delegate.Method, priority, before, after, debug)
		{
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		public HarmonyMethod(Type methodType, string methodName, Type[] argumentTypes = null)
		{
			MethodInfo methodInfo = AccessTools.Method(methodType, methodName, argumentTypes, null);
			if (methodInfo == null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 3);
				defaultInterpolatedStringHandler.AppendLiteral("Cannot not find method for type ");
				defaultInterpolatedStringHandler.AppendFormatted<Type>(methodType);
				defaultInterpolatedStringHandler.AppendLiteral(" and name ");
				defaultInterpolatedStringHandler.AppendFormatted(methodName);
				defaultInterpolatedStringHandler.AppendLiteral(" and parameters ");
				defaultInterpolatedStringHandler.AppendFormatted((argumentTypes != null) ? argumentTypes.Description() : null);
				throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			this.ImportMethod(methodInfo);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		public static List<string> HarmonyFields()
		{
			return (from s in AccessTools.GetFieldNames(typeof(HarmonyMethod))
				where s != "method"
				select s).ToList<string>();
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000CD88 File Offset: 0x0000AF88
		public static HarmonyMethod Merge(List<HarmonyMethod> attributes)
		{
			HarmonyMethod harmonyMethod = new HarmonyMethod();
			if (attributes == null || attributes.Count == 0)
			{
				return harmonyMethod;
			}
			Traverse resultTrv = Traverse.Create(harmonyMethod);
			attributes.ForEach(delegate(HarmonyMethod attribute)
			{
				Traverse trv = Traverse.Create(attribute);
				HarmonyMethod.HarmonyFields().ForEach(delegate(string f)
				{
					object value = trv.Field(f).GetValue();
					if (value != null && (f != "priority" || (int)value != -1))
					{
						HarmonyMethodExtensions.SetValue(resultTrv, f, value);
					}
				});
			});
			return harmonyMethod;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
		public override string ToString()
		{
			string result = "";
			Traverse trv = Traverse.Create(this);
			HarmonyMethod.HarmonyFields().ForEach(delegate(string f)
			{
				if (result.Length > 0)
				{
					result += ", ";
				}
				string result2 = result;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(f);
				defaultInterpolatedStringHandler.AppendLiteral("=");
				defaultInterpolatedStringHandler.AppendFormatted<object>(trv.Field(f).GetValue());
				result = result2 + defaultInterpolatedStringHandler.ToStringAndClear();
			});
			return "HarmonyMethod[" + result + "]";
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000CE28 File Offset: 0x0000B028
		internal string Description()
		{
			string text = ((this.declaringType != null) ? this.declaringType.FullName : "undefined");
			string text2 = this.methodName ?? "undefined";
			string text3 = ((this.methodType != null) ? this.methodType.Value.ToString() : "undefined");
			string text4 = ((this.argumentTypes != null) ? this.argumentTypes.Description() : "undefined");
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 4);
			defaultInterpolatedStringHandler.AppendLiteral("(class=");
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(", methodname=");
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(", type=");
			defaultInterpolatedStringHandler.AppendFormatted(text3);
			defaultInterpolatedStringHandler.AppendLiteral(", args=");
			defaultInterpolatedStringHandler.AppendFormatted(text4);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000CF17 File Offset: 0x0000B117
		public static implicit operator HarmonyMethod(MethodInfo method)
		{
			return new HarmonyMethod(method);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000CF1F File Offset: 0x0000B11F
		public static implicit operator HarmonyMethod(Delegate @delegate)
		{
			return new HarmonyMethod(@delegate);
		}

		// Token: 0x04000130 RID: 304
		public MethodInfo method;

		// Token: 0x04000131 RID: 305
		public string category;

		// Token: 0x04000132 RID: 306
		public Type declaringType;

		// Token: 0x04000133 RID: 307
		public string methodName;

		// Token: 0x04000134 RID: 308
		public MethodType? methodType;

		// Token: 0x04000135 RID: 309
		public Type[] argumentTypes;

		// Token: 0x04000136 RID: 310
		public int priority = -1;

		// Token: 0x04000137 RID: 311
		public string[] before;

		// Token: 0x04000138 RID: 312
		public string[] after;

		// Token: 0x04000139 RID: 313
		public HarmonyReversePatchType? reversePatchType;

		// Token: 0x0400013A RID: 314
		public bool? debug;

		// Token: 0x0400013B RID: 315
		public bool nonVirtualDelegate;
	}
}
