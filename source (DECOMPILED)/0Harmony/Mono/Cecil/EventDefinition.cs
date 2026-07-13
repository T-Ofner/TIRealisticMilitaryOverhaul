using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000215 RID: 533
	internal sealed class EventDefinition : EventReference, IMemberDefinition, ICustomAttributeProvider, IMetadataTokenProvider
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00027834 File Offset: 0x00025A34
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x0002783C File Offset: 0x00025A3C
		public EventAttributes Attributes
		{
			get
			{
				return (EventAttributes)this.attributes;
			}
			set
			{
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00027845 File Offset: 0x00025A45
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00027862 File Offset: 0x00025A62
		public MethodDefinition AddMethod
		{
			get
			{
				if (this.add_method != null)
				{
					return this.add_method;
				}
				this.InitializeMethods();
				return this.add_method;
			}
			set
			{
				this.add_method = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0002786B File Offset: 0x00025A6B
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00027888 File Offset: 0x00025A88
		public MethodDefinition InvokeMethod
		{
			get
			{
				if (this.invoke_method != null)
				{
					return this.invoke_method;
				}
				this.InitializeMethods();
				return this.invoke_method;
			}
			set
			{
				this.invoke_method = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00027891 File Offset: 0x00025A91
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x000278AE File Offset: 0x00025AAE
		public MethodDefinition RemoveMethod
		{
			get
			{
				if (this.remove_method != null)
				{
					return this.remove_method;
				}
				this.InitializeMethods();
				return this.remove_method;
			}
			set
			{
				this.remove_method = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x000278B7 File Offset: 0x00025AB7
		public bool HasOtherMethods
		{
			get
			{
				if (this.other_methods != null)
				{
					return this.other_methods.Count > 0;
				}
				this.InitializeMethods();
				return !this.other_methods.IsNullOrEmpty<MethodDefinition>();
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x000278E4 File Offset: 0x00025AE4
		public Collection<MethodDefinition> OtherMethods
		{
			get
			{
				if (this.other_methods != null)
				{
					return this.other_methods;
				}
				this.InitializeMethods();
				if (this.other_methods == null)
				{
					Interlocked.CompareExchange<Collection<MethodDefinition>>(ref this.other_methods, new Collection<MethodDefinition>(), null);
				}
				return this.other_methods;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0002791B File Offset: 0x00025B1B
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this.Module);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x00027940 File Offset: 0x00025B40
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.Module);
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x0002795E File Offset: 0x00025B5E
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x00027970 File Offset: 0x00025B70
		public bool IsSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(512);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(512, value);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00027989 File Offset: 0x00025B89
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x0002799B File Offset: 0x00025B9B
		public bool IsRuntimeSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(1024);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1024, value);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000279B4 File Offset: 0x00025BB4
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000279C1 File Offset: 0x00025BC1
		public new TypeDefinition DeclaringType
		{
			get
			{
				return (TypeDefinition)base.DeclaringType;
			}
			set
			{
				base.DeclaringType = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsDefinition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x000279CA File Offset: 0x00025BCA
		public EventDefinition(string name, EventAttributes attributes, TypeReference eventType)
			: base(name, eventType)
		{
			this.attributes = (ushort)attributes;
			this.token = new MetadataToken(TokenType.Event);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x000279EC File Offset: 0x00025BEC
		private void InitializeMethods()
		{
			ModuleDefinition module = this.Module;
			if (module == null)
			{
				return;
			}
			object syncRoot = module.SyncRoot;
			lock (syncRoot)
			{
				if (this.add_method == null && this.invoke_method == null && this.remove_method == null)
				{
					if (module.HasImage())
					{
						module.Read<EventDefinition>(this, delegate(EventDefinition @event, MetadataReader reader)
						{
							reader.ReadMethods(@event);
						});
					}
				}
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x000190F4 File Offset: 0x000172F4
		public override EventDefinition Resolve()
		{
			return this;
		}

		// Token: 0x04000314 RID: 788
		private ushort attributes;

		// Token: 0x04000315 RID: 789
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x04000316 RID: 790
		internal MethodDefinition add_method;

		// Token: 0x04000317 RID: 791
		internal MethodDefinition invoke_method;

		// Token: 0x04000318 RID: 792
		internal MethodDefinition remove_method;

		// Token: 0x04000319 RID: 793
		internal Collection<MethodDefinition> other_methods;
	}
}
