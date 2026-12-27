//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;
using System;

namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-promise-objects
[To(ToAttribute.Default)]
public partial class Promise : PromisePrototype
{
	[Value("prototype")]
	public static PromisePrototype Prototype { get; } = new();
	public Promise(Action executor) { }
	public Promise(Func<Action, Action> executor) { }

	[Value("all")]
	public static Promise All(Array iterable) 
	{
		throw new System.NotImplementedException();
	}
	[Value("allSettled")]
	public static Promise AllSettled(Array iterable)
	{
		throw new System.NotImplementedException();
	}
	[Value("any")]
	public static Promise Any(Array iterable)
	{
		throw new System.NotImplementedException();
	}
	[Value("race")]
	public static Promise Race(Array iterable)
	{
		throw new System.NotImplementedException();
	}
	[Value("reject")]
	public static Promise Reject(dynamic r)
	{
		throw new System.NotImplementedException();
	}
	[Value("resolve")]
	public static Promise Resolve(dynamic x)
	{
		throw new System.NotImplementedException();
	}
}

public class PromisePrototype : FunctionPrototype
{
	public PromisePrototype() { }

	[Value("catch")]
	public Promise Catch(Action onRejected)
	{
		throw new System.NotImplementedException();
	}
	[Value("finally")]
	public Promise Finally(Action onFinally)
	{
		throw new System.NotImplementedException();
	}
	[Value("then")]
	public Promise Then(Action onFulfilled, Action? onRejected = null)
	{
		throw new System.NotImplementedException();
	}
}

public partial class Promise<T> : Promise
{
	public Promise(Action executor) : base(executor) { }
	public Promise(Func<Action, Action> executor) : base(executor) { }
}
