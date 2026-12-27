//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System.Collections.Generic;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-reflect-object
[To(ToAttribute.Default)]
public partial class Reflect
{
	[Value("apply")]
	public static dynamic Apply(dynamic target,dynamic thisArgument,Array argumentsList) 
	{
		throw new System.NotImplementedException();
	}
	[Value("construct")]
	public static dynamic Construct(dynamic target, Array argumentsList, dynamic? newTarget = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("defineProperty")]
	public static bool DefineProperty(dynamic target, string propertyKey, dynamic attributes)
	{
		throw new System.NotImplementedException();
	}
	[Value("deleteProperty")]
	public static bool DeleteProperty(dynamic target, string propertyKey)
	{
		throw new System.NotImplementedException();
	}
	[Value("get")]
	public static dynamic Get(dynamic target, string propertyKey, dynamic? receiver = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("getOwnPropertyDescriptor")]
	public static dynamic? GetOwnPropertyDescriptor(dynamic target, string propertyKey)
	{
		throw new System.NotImplementedException();
	}
	[Value("getPrototypeOf")]
	public static dynamic? GetPrototypeOf(dynamic target)
	{
		throw new System.NotImplementedException();
	}
	[Value("has")]
	public static bool Has(dynamic target, string propertyKey)
	{
		throw new System.NotImplementedException();
	}
	[Value("isExtensible")]
	public static bool IsExtensible(dynamic target)
	{
		throw new System.NotImplementedException();
	}
	[Value("ownKeys")]
	public static List<dynamic> OwnKeys(dynamic target)
	{
		throw new System.NotImplementedException();
	}
	[Value("preventExtensions")]
	public static bool PreventExtensions(dynamic target)
	{
		throw new System.NotImplementedException();
	}
	[Value("set")]
	public static bool Set(dynamic target, string propertyKey, dynamic V, dynamic? receiver = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("setPrototypeOf")]
	public static bool SetPrototypeOf(dynamic target, dynamic proto)
	{
		throw new System.NotImplementedException();
	}
}
