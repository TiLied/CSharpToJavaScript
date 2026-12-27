//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System;
using System.Collections.Generic;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//TODO! Replace the Dictionary in the generated cs. See GenCSharpLib.


//And maybe add a webidl record that translates as an object?
//spec: https://w3c.github.io/clipboard-apis/#dom-clipboarditem-clipboarditem
//mdn js: https://developer.mozilla.org/en-US/docs/Web/API/ClipboardItem/ClipboardItem
//First parameter is an object in js, but in webidl is a record...

//https://262.ecma-international.org/14.0/#sec-map-objects
[To(ToAttribute.Default)]
public partial class Map : MapPrototype
{
	[Value("prototype")]
	public static MapPrototype Prototype { get; } = new();
	public Map(Array? iterable = default) { }

}
public class MapPrototype : FunctionPrototype
{
	[Value("size")]
	public int Size { get; } = 0;
	public MapPrototype() { }

	[Value("clear")]
	public GlobalObject.Undefined Clear()
	{
		throw new System.NotImplementedException();
	}
	[Value("delete")]
	public bool Delete(dynamic key)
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
	[Value("get")]
	public dynamic? Get(dynamic key)
	{
		throw new System.NotImplementedException();
	}
	[Value("has")]
	public bool Has(dynamic key)
	{
		throw new System.NotImplementedException();
	}
	[Value("keys")]
	public List<dynamic> Keys()
	{
		throw new System.NotImplementedException();
	}
	[Value("set")]
	public Map Set(dynamic key, dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("values")]
	public List<dynamic> Values()
	{
		throw new System.NotImplementedException();
	}
}

public partial class Map<K, V> : Map
{
	[Value("prototype")]
	public static new MapPrototype<K, V> Prototype { get; } = new();
	public Map(Array? iterable = default) { }
}
public class MapPrototype<K, V> : FunctionPrototype
{
	[Value("size")]
	public int Size { get; } = 0;
	public MapPrototype() { }

	[Value("clear")]
	public GlobalObject.Undefined Clear()
	{
		throw new System.NotImplementedException();
	}
	[Value("delete")]
	public bool Delete(K key)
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
	[Value("get")]
	public V? Get(K key)
	{
		throw new System.NotImplementedException();
	}
	[Value("has")]
	public bool Has(K key)
	{
		throw new System.NotImplementedException();
	}
	[Value("keys")]
	public List<K> Keys()
	{
		throw new System.NotImplementedException();
	}
	[Value("set")]
	public Map Set(K key, V value)
	{
		throw new System.NotImplementedException();
	}
	[Value("values")]
	public List<V> Values()
	{
		throw new System.NotImplementedException();
	}
}
