using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006E4 RID: 1764
	[Serializable]
	internal sealed class SafeSerializationManager : IObjectReference, ISerializable
	{
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06004A8A RID: 19082 RVA: 0x0010B108 File Offset: 0x00109308
		// (remove) Token: 0x06004A8B RID: 19083 RVA: 0x0010B140 File Offset: 0x00109340
		internal event EventHandler<SafeSerializationEventArgs> SerializeObjectState;

		// Token: 0x06004A8C RID: 19084 RVA: 0x00002111 File Offset: 0x00000311
		internal SafeSerializationManager()
		{
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x0010B178 File Offset: 0x00109378
		[SecurityCritical]
		private SafeSerializationManager(SerializationInfo info, StreamingContext context)
		{
			RuntimeType runtimeType = info.GetValueNoThrow("CLR_SafeSerializationManager_RealType", typeof(RuntimeType)) as RuntimeType;
			if (runtimeType == null)
			{
				this.m_serializedStates = info.GetValue("m_serializedStates", typeof(List<object>)) as List<object>;
				return;
			}
			this.m_realType = runtimeType;
			this.m_savedSerializationInfo = info;
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06004A8E RID: 19086 RVA: 0x0010B1DE File Offset: 0x001093DE
		internal bool IsActive
		{
			get
			{
				return this.SerializeObjectState != null;
			}
		}

		// Token: 0x06004A8F RID: 19087 RVA: 0x0010B1EC File Offset: 0x001093EC
		[SecurityCritical]
		internal void CompleteSerialization(object serializedObject, SerializationInfo info, StreamingContext context)
		{
			this.m_serializedStates = null;
			EventHandler<SafeSerializationEventArgs> serializeObjectState = this.SerializeObjectState;
			if (serializeObjectState != null)
			{
				SafeSerializationEventArgs e = new SafeSerializationEventArgs(context);
				serializeObjectState(serializedObject, e);
				this.m_serializedStates = e.SerializedStates;
				info.AddValue("CLR_SafeSerializationManager_RealType", serializedObject.GetType(), typeof(RuntimeType));
				info.SetType(typeof(SafeSerializationManager));
			}
		}

		// Token: 0x06004A90 RID: 19088 RVA: 0x0010B250 File Offset: 0x00109450
		internal void CompleteDeserialization(object deserializedObject)
		{
			if (this.m_serializedStates != null)
			{
				foreach (object obj in this.m_serializedStates)
				{
					((ISafeSerializationData)obj).CompleteDeserialization(deserializedObject);
				}
			}
		}

		// Token: 0x06004A91 RID: 19089 RVA: 0x0010B2A8 File Offset: 0x001094A8
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("m_serializedStates", this.m_serializedStates, typeof(List<IDeserializationCallback>));
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x0010B2C8 File Offset: 0x001094C8
		[SecurityCritical]
		object IObjectReference.GetRealObject(StreamingContext context)
		{
			if (this.m_realObject != null)
			{
				return this.m_realObject;
			}
			if (this.m_realType == null)
			{
				return this;
			}
			Stack stack = new Stack();
			RuntimeType runtimeType = this.m_realType;
			do
			{
				stack.Push(runtimeType);
				runtimeType = runtimeType.BaseType as RuntimeType;
			}
			while (runtimeType != typeof(object));
			RuntimeType runtimeType2;
			RuntimeConstructorInfo runtimeConstructorInfo;
			do
			{
				runtimeType2 = runtimeType;
				runtimeType = stack.Pop() as RuntimeType;
				runtimeConstructorInfo = runtimeType.GetSerializationCtor();
			}
			while (runtimeConstructorInfo != null && runtimeConstructorInfo.IsSecurityCritical);
			runtimeConstructorInfo = ObjectManager.GetConstructor(runtimeType2);
			object uninitializedObject = FormatterServices.GetUninitializedObject(this.m_realType);
			runtimeConstructorInfo.SerializationInvoke(uninitializedObject, this.m_savedSerializationInfo, context);
			this.m_savedSerializationInfo = null;
			this.m_realType = null;
			this.m_realObject = uninitializedObject;
			return uninitializedObject;
		}

		// Token: 0x06004A93 RID: 19091 RVA: 0x0010B38B File Offset: 0x0010958B
		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
			if (this.m_realObject != null)
			{
				SerializationEventsCache.GetSerializationEventsForType(this.m_realObject.GetType()).InvokeOnDeserialized(this.m_realObject, context);
				this.m_realObject = null;
			}
		}

		// Token: 0x040026FA RID: 9978
		private IList<object> m_serializedStates;

		// Token: 0x040026FB RID: 9979
		private SerializationInfo m_savedSerializationInfo;

		// Token: 0x040026FC RID: 9980
		private object m_realObject;

		// Token: 0x040026FD RID: 9981
		private RuntimeType m_realType;

		// Token: 0x040026FF RID: 9983
		private const string RealTypeSerializationName = "CLR_SafeSerializationManager_RealType";
	}
}
