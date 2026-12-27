//TODO! Disable missing XML comments.
#pragma warning disable CS1591

using CSharpToJavaScript.Utils;


namespace CSharpToJavaScript.APIs.JS.Ecma;

//https://262.ecma-international.org/14.0/#sec-math-object
[To(ToAttribute.Default)]
public partial class Math : ObjectPrototype
{
	public const float E = 2.7182818284590452354f;
	public const float LN10  = 2.302585092994046f;
	public const float LN2 = 0.6931471805599453f;
	public const float LOG10E = 0.4342944819032518f;
	public const float LOG2E = 1.4426950408889634f;
	public const float PI  = 3.1415926535897932f;
	public const float SQRT1_2  = 0.7071067811865476f;
	public const float SQRT2  = 1.4142135623730951f;

	//test
	/////<include file='Utils/include.xml' path='docs/Math/*'/>
	/////<include file='Utils/include2.xml' path='docs/Math/*'/>
	//test
	[Value("abs")]
	public static float Abs(float x) 
	{
		throw new System.NotImplementedException();
	}

	[Value("acos")]
	public static float Acos(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("acosh")]
	public static float Acosh(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("asin")]
	public static float Asin(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("asinh")]
	public static float Asinh(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("atan")]
	public static float Atan(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("atanh")]
	public static float Atanh(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("atan2")]
	public static float Atan2(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("cbrt")]
	public static float Cbrt(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("ceil")]
	public static float Ceil(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("clz32")]
	public static float Clz32(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("cos")]
	public static float Cos(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("cosh")]
	public static float Cosh(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("exp")]
	public static float Exp(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("expm1")]
	public static float Expm1(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("floor")]
	public static int Floor(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("fround")]
	public static float Fround(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("hypot")]
	public static float Hypot(params float[] args)
	{
		throw new System.NotImplementedException();
	}

	[Value("imul")]
	public static float Imul(float x,float y)
	{
		throw new System.NotImplementedException();
	}

	[Value("log")]
	public static float Log(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("log1p")]
	public static float Log1p(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("log10")]
	public static float Log10(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("log2")]
	public static float Log2(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("max")]
	public static float Max(params float[] args)
	{
		throw new System.NotImplementedException();
	}

	[Value("min")]
	public static float Min(params float[] args)
	{
		throw new System.NotImplementedException();
	}

	[Value("pow")]
	public static float Pow(float base_, float exponent)
	{
		throw new System.NotImplementedException();
	}

	[Value("random")]
	public static float Random() 
	{
		throw new System.NotImplementedException();
	}

	[Value("round")]
	public static float Round(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("sign")]
	public static float Sign(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("sin")]
	public static float Sin(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("sinh")]
	public static float Sinh(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("sqrt")]
	public static float Sqrt(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("tan")]
	public static float Tan(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("tanh")]
	public static float Tanh(float x)
	{
		throw new System.NotImplementedException();
	}

	[Value("trunc")]
	public static int Trunc(float x)
	{
		throw new System.NotImplementedException();
	}
}

