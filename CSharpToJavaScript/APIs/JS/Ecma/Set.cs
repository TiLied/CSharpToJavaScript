//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System;
using System.Collections.Generic;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-set-objects
[To(ToAttribute.Default)]
public partial class Set : SetPrototype
{
	[Value("prototype")]
	public static SetPrototype Prototype { get; } = new();
	public Set(Array? iterable = default) { }
}

public class SetPrototype : FunctionPrototype
{
	[Value("size")]
	public int Size { get; } = 0;
	public SetPrototype() { }
	[Value("add")]
	public Set Add(dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("clear")]
	public GlobalObject.Undefined Clear()
	{
		throw new System.NotImplementedException();
	}
	[Value("delete")]
	public bool Delete(dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("entries")]
	public List<dynamic> Entries()
	{
		throw new System.NotImplementedException();
	}
	[Value("forEach")]
	public GlobalObject.Undefined ForEach(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("has")]
	public bool Has(dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("keys")]
	public List<dynamic> Keys()
	{
		throw new System.NotImplementedException();
	}
	[Value("values")]
	public List<dynamic> Values()
	{
		throw new System.NotImplementedException();
	}
}
[To(ToAttribute.Default)]
public partial class Set<T> : SetPrototype
{
	[Value("prototype")]
	public static SetPrototype<T> Prototype { get; } = new();
	public Set(Array? iterable = default) { }
}

public class SetPrototype<T> : FunctionPrototype
{
	[Value("size")]
	public int Size { get; } = 0;
	public SetPrototype() { }
	[Value("add")]
	public Set Add(T value)
	{
		throw new System.NotImplementedException();
	}
	[Value("clear")]
	public GlobalObject.Undefined Clear()
	{
		throw new System.NotImplementedException();
	}
	[Value("delete")]
	public bool Delete(T value)
	{
		throw new System.NotImplementedException();
	}
	[Value("entries")]
	public List<T> Entries()
	{
		throw new System.NotImplementedException();
	}
	[Value("forEach")]
	public GlobalObject.Undefined ForEach(Action callbackfn, dynamic? thisArg = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("has")]
	public bool Has(T value)
	{
		throw new System.NotImplementedException();
	}
	[Value("keys")]
	public List<T> Keys()
	{
		throw new System.NotImplementedException();
	}
	[Value("values")]
	public List<T> Values()
	{
		throw new System.NotImplementedException();
	}
}
