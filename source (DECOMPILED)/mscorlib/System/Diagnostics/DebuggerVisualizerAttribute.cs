using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A6A RID: 2666
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
	public sealed class DebuggerVisualizerAttribute : Attribute
	{
		// Token: 0x06006187 RID: 24967 RVA: 0x001403FF File Offset: 0x0013E5FF
		public DebuggerVisualizerAttribute(string visualizerTypeName)
		{
			this.visualizerName = visualizerTypeName;
		}

		// Token: 0x06006188 RID: 24968 RVA: 0x0014040E File Offset: 0x0013E60E
		public DebuggerVisualizerAttribute(string visualizerTypeName, string visualizerObjectSourceTypeName)
		{
			this.visualizerName = visualizerTypeName;
			this.visualizerObjectSourceName = visualizerObjectSourceTypeName;
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x00140424 File Offset: 0x0013E624
		public DebuggerVisualizerAttribute(string visualizerTypeName, Type visualizerObjectSource)
		{
			if (visualizerObjectSource == null)
			{
				throw new ArgumentNullException("visualizerObjectSource");
			}
			this.visualizerName = visualizerTypeName;
			this.visualizerObjectSourceName = visualizerObjectSource.AssemblyQualifiedName;
		}

		// Token: 0x0600618A RID: 24970 RVA: 0x00140453 File Offset: 0x0013E653
		public DebuggerVisualizerAttribute(Type visualizer)
		{
			if (visualizer == null)
			{
				throw new ArgumentNullException("visualizer");
			}
			this.visualizerName = visualizer.AssemblyQualifiedName;
		}

		// Token: 0x0600618B RID: 24971 RVA: 0x0014047C File Offset: 0x0013E67C
		public DebuggerVisualizerAttribute(Type visualizer, Type visualizerObjectSource)
		{
			if (visualizer == null)
			{
				throw new ArgumentNullException("visualizer");
			}
			if (visualizerObjectSource == null)
			{
				throw new ArgumentNullException("visualizerObjectSource");
			}
			this.visualizerName = visualizer.AssemblyQualifiedName;
			this.visualizerObjectSourceName = visualizerObjectSource.AssemblyQualifiedName;
		}

		// Token: 0x0600618C RID: 24972 RVA: 0x001404CF File Offset: 0x0013E6CF
		public DebuggerVisualizerAttribute(Type visualizer, string visualizerObjectSourceTypeName)
		{
			if (visualizer == null)
			{
				throw new ArgumentNullException("visualizer");
			}
			this.visualizerName = visualizer.AssemblyQualifiedName;
			this.visualizerObjectSourceName = visualizerObjectSourceTypeName;
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x0600618D RID: 24973 RVA: 0x001404FE File Offset: 0x0013E6FE
		public string VisualizerObjectSourceTypeName
		{
			get
			{
				return this.visualizerObjectSourceName;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x0600618E RID: 24974 RVA: 0x00140506 File Offset: 0x0013E706
		public string VisualizerTypeName
		{
			get
			{
				return this.visualizerName;
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x0600618F RID: 24975 RVA: 0x0014050E File Offset: 0x0013E70E
		// (set) Token: 0x06006190 RID: 24976 RVA: 0x00140516 File Offset: 0x0013E716
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06006192 RID: 24978 RVA: 0x00140548 File Offset: 0x0013E748
		// (set) Token: 0x06006191 RID: 24977 RVA: 0x0014051F File Offset: 0x0013E71F
		public Type Target
		{
			get
			{
				return this.target;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.targetName = value.AssemblyQualifiedName;
				this.target = value;
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06006194 RID: 24980 RVA: 0x00140559 File Offset: 0x0013E759
		// (set) Token: 0x06006193 RID: 24979 RVA: 0x00140550 File Offset: 0x0013E750
		public string TargetTypeName
		{
			get
			{
				return this.targetName;
			}
			set
			{
				this.targetName = value;
			}
		}

		// Token: 0x040030BA RID: 12474
		private string visualizerObjectSourceName;

		// Token: 0x040030BB RID: 12475
		private string visualizerName;

		// Token: 0x040030BC RID: 12476
		private string description;

		// Token: 0x040030BD RID: 12477
		private string targetName;

		// Token: 0x040030BE RID: 12478
		private Type target;
	}
}
