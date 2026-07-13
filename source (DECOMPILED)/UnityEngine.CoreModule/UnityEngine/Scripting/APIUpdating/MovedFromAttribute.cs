using System;

namespace UnityEngine.Scripting.APIUpdating
{
	// Token: 0x020002B7 RID: 695
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate)]
	public class MovedFromAttribute : Attribute
	{
		// Token: 0x06001C17 RID: 7191 RVA: 0x0002D8E0 File Offset: 0x0002BAE0
		public MovedFromAttribute(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null)
		{
			this.data.Set(autoUpdateAPI, sourceNamespace, sourceAssembly, sourceClassName);
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x0002D8FB File Offset: 0x0002BAFB
		public MovedFromAttribute(string sourceNamespace)
		{
			this.data.Set(true, sourceNamespace, null, null);
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x0002D918 File Offset: 0x0002BB18
		internal bool AffectsAPIUpdater
		{
			get
			{
				return !this.data.classHasChanged && !this.data.assemblyHasChanged;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x0002D948 File Offset: 0x0002BB48
		public bool IsInDifferentAssembly
		{
			get
			{
				return this.data.assemblyHasChanged;
			}
		}

		// Token: 0x04000919 RID: 2329
		internal MovedFromAttributeData data;
	}
}
