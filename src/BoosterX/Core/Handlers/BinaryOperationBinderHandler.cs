using System.Collections.Generic;
using System.Dynamic;

namespace BoosterX.Core;

internal class BinaryOperationBinderHandler<T>
{
	public virtual IEnumerable<string> ResolveString(T item)
	{
		return CollectionHelper.GetValue<string>();
	}

	public virtual bool TryGetValue3(T item, BinaryOperationBinder binaryOperationBinder, object obj2, out object obj3)
	{
		obj3 = null;
		return false;
	}

	public virtual bool TryGetValue2(T item, ConvertBinder convertBinder, out object obj2)
	{
		obj2 = null;
		return false;
	}

	public virtual bool TryGetValue4(T item, CreateInstanceBinder createInstanceBinder, object[] args, out object obj3)
	{
		obj3 = null;
		return false;
	}

	public virtual bool CanExecute(T item, DeleteIndexBinder deleteIndexBinder, object[] args)
	{
		return false;
	}

	public virtual bool CanExecute2(T item, DeleteMemberBinder deleteMemberBinder)
	{
		return false;
	}

	public virtual bool TryGetValue5(T item, GetIndexBinder getIndexBinder, object[] args, out object obj3)
	{
		obj3 = null;
		return false;
	}

	public virtual bool TryGetValue(T item, GetMemberBinder getMemberBinder, out object obj2)
	{
		obj2 = null;
		return false;
	}

	public virtual bool TryGetValue6(T item, InvokeBinder invokeBinder, object[] args, out object obj3)
	{
		obj3 = null;
		return false;
	}

	public virtual bool TryGetValue7(T item, InvokeMemberBinder invokeMemberBinder, object[] args, out object obj3)
	{
		obj3 = null;
		return false;
	}

	public virtual bool CanExecute3(T item, SetIndexBinder setIndexBinder, object[] args, object obj3)
	{
		return false;
	}

	public virtual bool CreateBoolean(T item, SetMemberBinder setMemberBinder, object obj2)
	{
		return false;
	}

	public virtual bool TryGetValue8(T item, UnaryOperationBinder unaryOperationBinder, out object obj2)
	{
		obj2 = null;
		return false;
	}
}
