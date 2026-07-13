using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace UnityModManagerNet.Properties
{
	/// <summary>
	///   一个强类型的资源类，用于查找本地化的字符串等。
	/// </summary>
	// Token: 0x02000027 RID: 39
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00007E45 File Offset: 0x00006045
		internal Resources()
		{
		}

		/// <summary>
		///   返回此类使用的缓存的 ResourceManager 实例。
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00007E4D File Offset: 0x0000604D
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					Resources.resourceMan = new ResourceManager("UnityModManagerNet.Properties.Resources", typeof(Resources).Assembly);
				}
				return Resources.resourceMan;
			}
		}

		/// <summary>
		///   重写当前线程的 CurrentUICulture 属性
		///   重写当前线程的 CurrentUICulture 属性。
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00007E79 File Offset: 0x00006079
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00007E80 File Offset: 0x00006080
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x0400008D RID: 141
		private static ResourceManager resourceMan;

		// Token: 0x0400008E RID: 142
		private static CultureInfo resourceCulture;
	}
}
