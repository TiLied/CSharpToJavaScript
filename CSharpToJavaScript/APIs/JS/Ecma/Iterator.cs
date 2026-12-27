//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//Todo? interfaces?
//https://262.ecma-international.org/14.0/#sec-common-iteration-interfaces
[To(ToAttribute.Default)]
public partial class Iterator : ObjectPrototype
{
	[Value("next")]
	public IteratorResult<T> Next<T>() 
	{
		throw new System.NotImplementedException();
	}
	[Value("return")]
	public IteratorResult<T> Return<T>(dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("throw")]
	public IteratorResult<T> Throw<T>(dynamic exception)
	{
		throw new System.NotImplementedException();
	}
}

[To(ToAttribute.Default)]
public partial class AsyncIterator : ObjectPrototype
{
	[Value("next")]
	public IteratorResult<T> Next<T>()
	{
		throw new System.NotImplementedException();
	}
	[Value("return")]
	public IteratorResult<T> Return<T>(dynamic value)
	{
		throw new System.NotImplementedException();
	}
	[Value("throw")]
	public IteratorResult<T> Throw<T>(dynamic exception)
	{
		throw new System.NotImplementedException();
	}
}

[To(ToAttribute.None)]
public class IteratorResult<T>
{
	[Value("done")]
	public bool Done { get; set; } = true;
	[Value("value")]
	public T? Value { get; set; } = default(T);
}
