using System;
using System.ComponentModel;
using UnityEngine.Bindings;

namespace UnityEngine.Playables
{
	// Token: 0x020003FB RID: 1019
	public struct PlayableBinding
	{
		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060022B4 RID: 8884 RVA: 0x0003A5EC File Offset: 0x000387EC
		// (set) Token: 0x060022B5 RID: 8885 RVA: 0x0003A604 File Offset: 0x00038804
		public string streamName
		{
			get
			{
				return this.m_StreamName;
			}
			set
			{
				this.m_StreamName = value;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060022B6 RID: 8886 RVA: 0x0003A610 File Offset: 0x00038810
		// (set) Token: 0x060022B7 RID: 8887 RVA: 0x0003A628 File Offset: 0x00038828
		public Object sourceObject
		{
			get
			{
				return this.m_SourceObject;
			}
			set
			{
				this.m_SourceObject = value;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060022B8 RID: 8888 RVA: 0x0003A634 File Offset: 0x00038834
		public Type outputTargetType
		{
			get
			{
				return this.m_SourceBindingType;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060022B9 RID: 8889 RVA: 0x0003A64C File Offset: 0x0003884C
		// (set) Token: 0x060022BA RID: 8890 RVA: 0x00004097 File Offset: 0x00002297
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("sourceBindingType is no longer supported on PlayableBinding. Use outputBindingType instead to get the required output target type, and the appropriate binding create method (e.g. AnimationPlayableBinding.Create(name, key)) to create PlayableBindings", true)]
		public Type sourceBindingType
		{
			get
			{
				return this.m_SourceBindingType;
			}
			set
			{
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060022BB RID: 8891 RVA: 0x0003A664 File Offset: 0x00038864
		// (set) Token: 0x060022BC RID: 8892 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("streamType is no longer supported on PlayableBinding. Use the appropriate binding create method (e.g. AnimationPlayableBinding.Create(name, key)) instead.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataStreamType streamType
		{
			get
			{
				return DataStreamType.None;
			}
			set
			{
			}
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x0003A678 File Offset: 0x00038878
		internal PlayableOutput CreateOutput(PlayableGraph graph)
		{
			bool flag = this.m_CreateOutputMethod != null;
			PlayableOutput playableOutput;
			if (flag)
			{
				playableOutput = this.m_CreateOutputMethod(graph, this.m_StreamName);
			}
			else
			{
				playableOutput = PlayableOutput.Null;
			}
			return playableOutput;
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x0003A6B4 File Offset: 0x000388B4
		[VisibleToOtherModules]
		internal static PlayableBinding CreateInternal(string name, Object sourceObject, Type sourceType, PlayableBinding.CreateOutputMethod createFunction)
		{
			return new PlayableBinding
			{
				m_StreamName = name,
				m_SourceObject = sourceObject,
				m_SourceBindingType = sourceType,
				m_CreateOutputMethod = createFunction
			};
		}

		// Token: 0x04000CEF RID: 3311
		private string m_StreamName;

		// Token: 0x04000CF0 RID: 3312
		private Object m_SourceObject;

		// Token: 0x04000CF1 RID: 3313
		private Type m_SourceBindingType;

		// Token: 0x04000CF2 RID: 3314
		private PlayableBinding.CreateOutputMethod m_CreateOutputMethod;

		// Token: 0x04000CF3 RID: 3315
		public static readonly PlayableBinding[] None = new PlayableBinding[0];

		// Token: 0x04000CF4 RID: 3316
		public static readonly double DefaultDuration = double.PositiveInfinity;

		// Token: 0x020003FC RID: 1020
		// (Invoke) Token: 0x060022C1 RID: 8897
		[VisibleToOtherModules]
		internal delegate PlayableOutput CreateOutputMethod(PlayableGraph graph, string name);
	}
}
