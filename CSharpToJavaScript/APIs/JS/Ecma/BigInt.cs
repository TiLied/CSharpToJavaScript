//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-bigint-objects
[To(ToAttribute.Default)]
public class BigInt : BigIntPrototype
{
	[Value("prototype")]
	public static BigIntPrototype Prototype { get; } = new();

	[Value("asIntN")]
	public BigInt AsIntN(Number bits, BigInt bigint) 
	{
		throw new System.NotImplementedException();
	}

	[Value("asUintN")]
	public BigInt AsUintN(Number bits, BigInt bigint)
	{
		throw new System.NotImplementedException();
	}
}
[Value("bigIntPrototype")]
public class BigIntPrototype : FunctionPrototype
{
	public BigIntPrototype() { }

	/*
	public override string ToLocaleString(dynamic? reserved1 = null, dynamic? reserved2 = null) 
	{
		throw new System.NotImplementedException();
	}*/
	[Value("toString")]
	public string ToString(Number? radix = null)
	{
		throw new System.NotImplementedException();
	}
	[Value("valueOf")]
	public new BigInt ValueOf()
	{
		throw new System.NotImplementedException();
	}
}
