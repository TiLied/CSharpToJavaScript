using CSharpToJavaScript.Utils;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CSharpToJavaScript;

internal class WithoutSemanticRewriter : CSharpSyntaxRewriter
{
	private readonly CSTOJSOptions _Options;

	public WithoutSemanticRewriter(CSTOJSOptions options)
	{
		_Options = options;
	}

#if DEBUG
	public override SyntaxNode? Visit(SyntaxNode? node)
	{
		if (node != null)
		{
			Log.InfoLine($"kind: {node.Kind()}");
			return base.Visit(node);
		}
		else
			return node;
	}
#endif
	public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
	{
		//Ignore class translation if the IgnoreAttribute is used.
		if (node.HasDataAnnotation(PredefinedAnnotations.IgnoreAttribute_Data))
			return null;

		node = (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!;

		if (node.Modifiers.Count >= 1)
		{
			node = ReplaceToken_Local(node, node.Keyword, node.Keyword.WithLeadingTrivia(node.Modifiers[0].LeadingTrivia).WithTrailingTrivia(node.Modifiers[0].TrailingTrivia));
			node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
		}

		for (int i = 0; i < node.Members.Count; i++)
		{
			//properties need to be handled in VisitClassDeclaration
			if (node.Members[i].IsKind(SyntaxKind.PropertyDeclaration))
			{
				PropertyDeclarationSyntax _prop = (PropertyDeclarationSyntax)node.Members[i];

				//Ignore property translation if the IgnoreAttribute is used.
				if (_prop.Type.HasDataAnnotation(PredefinedAnnotations.IgnoreAttribute_Data))
					continue;

				SyntaxToken? _static = TryGetModifier(SyntaxKind.StaticKeyword, _prop.Modifiers);

				if (_prop.AccessorList != null)
				{
					int _indexToInsert = i + 1;

					//TODO!
					//somehow without ToString.
					string _getSetStr = _prop.AccessorList.ToString().Trim().Replace(" ", "");
					if (_getSetStr == "{get;set;}" || _getSetStr == "{get;}")
					{
						string _fieldIdentifier = $"#_{_prop.Identifier}_";

						FieldDeclarationSyntax _field = SyntaxFactory.FieldDeclaration(
							SyntaxFactory.VariableDeclaration(SyntaxFactory.IdentifierName(""),
							  SyntaxFactory.SingletonSeparatedList(
							  SyntaxFactory.VariableDeclarator(
							  SyntaxFactory.Identifier(_fieldIdentifier))
								.WithInitializer(_prop.Initializer))))
								.WithLeadingTrivia(_prop.GetLeadingTrivia())
								.WithTrailingTrivia(_prop.GetTrailingTrivia());

						if (_static != null)
							_field = _field.WithoutLeadingTrivia().WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));

						node = ReplaceNode_Local(node, node.Members[i], _field);

						if (_getSetStr.Contains("get;"))
						{
							MethodDeclarationSyntax _getM = SyntaxFactory.MethodDeclaration(
								SyntaxFactory.IdentifierName("get "), _prop.Identifier.WithoutTrivia())
							.WithBody(
								SyntaxFactory.Block(
									SyntaxFactory.ReturnStatement(
										SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression,
												SyntaxFactory.IdentifierName("this"), SyntaxFactory.IdentifierName(_fieldIdentifier))
									).NormalizeWhitespace()))
							.WithLeadingTrivia(_prop.GetLeadingTrivia())
							.WithTrailingTrivia(_prop.GetTrailingTrivia());

							if (_static != null)
								_getM = _getM.WithoutLeadingTrivia().WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));

							node = node.WithMembers(node.Members.Insert(_indexToInsert++, _getM));
						}
						if (_getSetStr.Contains("get;") && _getSetStr.Contains("set;"))
						{
							MethodDeclarationSyntax _setM = SyntaxFactory.MethodDeclaration(
							SyntaxFactory.IdentifierName("set "), _prop.Identifier.WithoutTrivia())
						.WithParameterList(
							SyntaxFactory.ParameterList(
								SyntaxFactory.SingletonSeparatedList(
								SyntaxFactory.Parameter(SyntaxFactory.Identifier("value")))))
						.WithBody(
							SyntaxFactory.Block(SyntaxFactory.ExpressionStatement(
								SyntaxFactory.AssignmentExpression(SyntaxKind.SimpleAssignmentExpression,
									SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression,
										SyntaxFactory.IdentifierName("this"), SyntaxFactory.IdentifierName(_fieldIdentifier)),
									SyntaxFactory.IdentifierName("value")).NormalizeWhitespace())))
						.WithLeadingTrivia(_prop.GetLeadingTrivia())
						.WithTrailingTrivia(_prop.GetTrailingTrivia());

							if (_static != null)
								_setM = _setM.WithoutLeadingTrivia().WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));

							node = node.WithMembers(node.Members.Insert(_indexToInsert++, _setM));
						}
					}
					else
					{
						for (int j = 0; j < _prop.AccessorList.Accessors.Count; j++)
						{
							if (_prop.AccessorList.Accessors[j].Keyword.Text == "get")
							{
								MethodDeclarationSyntax _getM = SyntaxFactory.MethodDeclaration(
								SyntaxFactory.IdentifierName("get ")
									.WithLeadingTrivia(_prop.GetLeadingTrivia()), _prop.Identifier.WithoutTrivia())
								.WithTrailingTrivia(_prop.AccessorList.Accessors[j].Keyword.TrailingTrivia)
								.WithBody(_prop.AccessorList.Accessors[j].Body)
								.WithLeadingTrivia(_prop.GetLeadingTrivia())
								.WithTrailingTrivia(_prop.AccessorList.Accessors[j].GetTrailingTrivia());

								if (_static != null)
									_getM = _getM.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));

								node = node.WithMembers(node.Members.Insert(_indexToInsert++, _getM));
							}
							if (_prop.AccessorList.Accessors[j].Keyword.Text == "set")
							{
								MethodDeclarationSyntax _setM = SyntaxFactory.MethodDeclaration(
								SyntaxFactory.IdentifierName("set ")
									.WithLeadingTrivia(_prop.GetLeadingTrivia()), _prop.Identifier.WithoutTrivia())
								.WithParameterList(
								SyntaxFactory.ParameterList(
									SyntaxFactory.SingletonSeparatedList(
									SyntaxFactory.Parameter(SyntaxFactory.Identifier("value")))))
									.WithTrailingTrivia(_prop.AccessorList.Accessors[j].Keyword.TrailingTrivia)
									.WithBody(_prop.AccessorList.Accessors[j].Body)
									.WithLeadingTrivia(_prop.GetLeadingTrivia())
									.WithTrailingTrivia(_prop.AccessorList.Accessors[j].GetTrailingTrivia());

								if (_static != null)
									_setM = _setM.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));

								node = node.WithMembers(node.Members.Insert(_indexToInsert++, _setM));
							}
						}

						node = RemoveNode_Local(node, node.Members[i], SyntaxRemoveOptions.KeepNoTrivia);
					}
				}
			}
		}

		return node;
	}
	public override SyntaxNode? VisitConstructorDeclaration(ConstructorDeclarationSyntax node)
	{
		node = (ConstructorDeclarationSyntax)base.VisitConstructorDeclaration(node)!;

		SyntaxToken? staticModifier = TryGetModifier(SyntaxKind.StaticKeyword, node.Modifiers);

		if (staticModifier == null)
			node = ReplaceToken_Local(node, node.Identifier, SyntaxFactory.Identifier("constructor").WithLeadingTrivia(node.Identifier.LeadingTrivia));
		else
			node = ReplaceToken_Local(node, node.Identifier, SyntaxFactory.Identifier("static").WithLeadingTrivia(node.Identifier.LeadingTrivia).WithAdditionalAnnotations(PredefinedAnnotations.StaticConstructor));

		if (node.Modifiers.Count >= 1)
		{
			node = ReplaceToken_Local(node, node.Identifier, node.Identifier.WithLeadingTrivia(node.Modifiers[0].LeadingTrivia));
			node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
		}

		if (node.Initializer != null)
		{
			ArgumentListSyntax _args = node.Initializer.ArgumentList.WithoutTrailingTrivia();
			node = RemoveNode_Local(node, node.Initializer, SyntaxRemoveOptions.KeepTrailingTrivia);

			ExpressionStatementSyntax _super = SyntaxFactory.ExpressionStatement(
				SyntaxFactory.InvocationExpression(SyntaxFactory.IdentifierName("super"), _args));

			if (node.Body.Statements.Count > 0)
				_super = _super.WithLeadingTrivia(node.Body.Statements[0].GetLeadingTrivia()).WithTrailingTrivia(node.Body.Statements[0].GetTrailingTrivia());

			node = ReplaceNode_Local(node, node.Body, node.Body.WithStatements(node.Body.Statements.Insert(0, _super)));
		}

		return node;
	}
	public override SyntaxNode? VisitFieldDeclaration(FieldDeclarationSyntax node)
	{
		//Ignore field translation if the IgnoreAttribute is used.
		if (node.Declaration.HasDataAnnotation(PredefinedAnnotations.IgnoreAttribute_Data))
			return null;

		node = (FieldDeclarationSyntax)base.VisitFieldDeclaration(node)!;

		if (node.Modifiers.Count >= 1)
		{
			SyntaxToken? _static = TryGetModifier(SyntaxKind.StaticKeyword, node.Modifiers);

			if (_static == null)
			{
				node = ReplaceNode_Local(node, node.Declaration.Type, node.Declaration.Type.WithLeadingTrivia(node.Modifiers[0].LeadingTrivia).WithTrailingTrivia(node.Modifiers[0].TrailingTrivia));
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
			}
			else
			{
				//Clear modifiers first.
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
				//Add static modifier.
				node = node.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));
			}
		}

		node = node.WithDeclaration(node.Declaration.WithType(SyntaxFactory.IdentifierName("")).WithLeadingTrivia(node.Declaration.Type.GetLeadingTrivia()));

		return node;
	}
	public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node)
	{
		//Ignore method translation if the IgnoreAttribute is used.
		if (node.ReturnType.HasDataAnnotation(PredefinedAnnotations.IgnoreAttribute_Data))
			return null;

		node = (MethodDeclarationSyntax)base.VisitMethodDeclaration(node)!;

		node = ReplaceToken_Local(node, node.Identifier, node.Identifier.WithLeadingTrivia(node.ReturnType.GetLeadingTrivia()));
		node = ReplaceNode_Local(node, node.ReturnType, SyntaxFactory.ParseTypeName(""));

		if (node.Modifiers.Count >= 1)
		{
			SyntaxToken? _static = TryGetModifier(SyntaxKind.StaticKeyword, node.Modifiers);
			SyntaxToken? _async = TryGetModifier(SyntaxKind.AsyncKeyword, node.Modifiers);

			if (_static == null && _async == null)
			{
				node = ReplaceToken_Local(node, node.Identifier, node.Identifier.WithLeadingTrivia(node.Modifiers[0].LeadingTrivia));
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
			}
			else if (_async == null)
			{
				//Clear modifiers first.
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
				//Add static modifier.
				node = node.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));
			}
			else if (_static == null)
			{
				//Clear modifiers first.
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
				//Add async modifier.
				node = node.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_async));
			}
			else
			{
				//Clear modifiers first.
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
				//clear leading trivia for async
				_async = _async.Value.WithoutTrivia().WithTrailingTrivia(_async.Value.TrailingTrivia);
				//Add static and async modifier.
				node = node.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static, (SyntaxToken)_async));
			}
		}

		if (node.ExpressionBody != null)
		{
			BlockSyntax block = SyntaxFactory.Block(SyntaxFactory.ReturnStatement(node.AttributeLists,
				SyntaxFactory.Token(SyntaxKind.ReturnKeyword).WithLeadingTrivia(node.ExpressionBody!.Expression.GetLeadingTrivia()),
				node.ExpressionBody!.Expression.WithLeadingTrivia(SyntaxFactory.Space),
				SyntaxFactory.Token(SyntaxKind.SemicolonToken)));

			block = block.ReplaceToken(block.OpenBraceToken, block.OpenBraceToken.WithTrailingTrivia(node.ExpressionBody.ArrowToken.TrailingTrivia));

			block = block.ReplaceToken(block.CloseBraceToken, block.CloseBraceToken.WithLeadingTrivia(SyntaxFactory.Space).WithTrailingTrivia(node.SemicolonToken.TrailingTrivia));

			//first remove semicolon
			node = ReplaceToken_Local(node, node.SemicolonToken, SyntaxFactory.Token(SyntaxKind.None));

			//second remove body expression
			node = RemoveNode_Local(node, node.ExpressionBody!, SyntaxRemoveOptions.KeepNoTrivia)!;

			node = node.WithBody(block);
		}

		return node;
	}
	public override SyntaxNode? VisitPropertyDeclaration(PropertyDeclarationSyntax node)
	{
		//Ignore property translation if the IgnoreAttribute is used.
		if (node.Type.HasDataAnnotation(PredefinedAnnotations.IgnoreAttribute_Data))
			return null;

		node = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node)!;

		if (node.Modifiers.Count >= 1)
		{
			SyntaxToken? _static = TryGetModifier(SyntaxKind.StaticKeyword, node.Modifiers);

			if (_static == null)
			{
				node = ReplaceNode_Local(node, node.Type, node.Type.WithLeadingTrivia(node.Modifiers[0].LeadingTrivia).WithTrailingTrivia(node.Modifiers[0].TrailingTrivia));
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
			}
			else
			{
				//Clear modifiers first.
				node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
				//Add static modifier.
				node = node.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));
			}
		}

		node = ReplaceNode_Local(node, node.Type, SyntaxFactory.IdentifierName("").WithLeadingTrivia(node.Type.GetLeadingTrivia()));

		return node;
	}

	public override SyntaxNode? VisitBlock(BlockSyntax node)
	{
		node = (BlockSyntax)base.VisitBlock(node)!;
		
		for (int i = node.Statements.Count - 1; i >= 0; i--)
		{
			if (node.Statements[i] is BlockSyntax && node.Statements[i].HasDataAnnotation(PredefinedAnnotations.TransparentBlock_Data))
			{
				node = node.WithStatements(node.Statements.InsertRange(i + 1, ((BlockSyntax)node.Statements[i]).Statements));
				node = RemoveNode_Local(node, node.Statements[i], SyntaxRemoveOptions.KeepNoTrivia);
			}
		}
		
		return node;
	}
	public override SyntaxNode? VisitLocalFunctionStatement(LocalFunctionStatementSyntax node)
	{
		node = (LocalFunctionStatementSyntax)base.VisitLocalFunctionStatement(node)!;

		node = ReplaceNode_Local(node, node.ReturnType, SyntaxFactory.IdentifierName("function").WithLeadingTrivia(node.ReturnType.GetLeadingTrivia()).WithTrailingTrivia(node.ReturnType.GetTrailingTrivia()));

		return node;
	}
	public override SyntaxNode? VisitObjectCreationExpression(ObjectCreationExpressionSyntax node)
	{
		node = (ObjectCreationExpressionSyntax)base.VisitObjectCreationExpression(node)!;

		if (node.Type.HasDataAnnotation(PredefinedAnnotations.ToObjectAttribute_Data))
		{
			SyntaxTriviaList trivias = node.Type.GetTrailingTrivia();

			if (node.ArgumentList != null)
				trivias = node.ArgumentList.GetTrailingTrivia();

			trivias = trivias.AddRange(node.Initializer.GetLeadingTrivia());

			return node.Initializer.WithLeadingTrivia(trivias);
		}
		return node;
	}

	public override SyntaxNode? VisitLocalDeclarationStatement(LocalDeclarationStatementSyntax node)
	{
		//first process local declaration
		node = (LocalDeclarationStatementSyntax)base.VisitLocalDeclarationStatement(node)!;

		SyntaxToken? constToken = TryGetModifier(SyntaxKind.ConstKeyword, node.Modifiers);

		if (constToken != null)
		{
			//Add type with const.
			node = node.WithDeclaration(node.Declaration.WithType(SyntaxFactory.IdentifierName("const").WithLeadingTrivia(node.Modifiers[0].LeadingTrivia).WithTrailingTrivia(node.Modifiers[0].TrailingTrivia)));
			//Clear modifiers.
			node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
		}

		List<StatementSyntax> statements = new();
		List<SyntaxNode> toRemove = new();
		
		for (int i = 0; i < node!.Declaration.Variables.Count; i++)
		{
			if (node.Declaration.Variables[i].Initializer != null)
			{
				if (node.Declaration.Variables[i].Initializer!.Value.IsKind(SyntaxKind.ObjectCreationExpression))
				{
					ObjectCreationExpressionSyntax _object = (ObjectCreationExpressionSyntax)node.Declaration.Variables[i].Initializer!.Value;
					if (_object.Initializer != null)
					{
						InitializerExpressionSyntax _initializer = _object.Initializer;

						toRemove.Add(_initializer);
						
						for (int j = 0; j < _initializer.Expressions.Count; j++)
						{
							AssignmentExpressionSyntax? _assignment = _initializer.Expressions[j] as AssignmentExpressionSyntax;

							if (_assignment != null)
							{
								ExpressionStatementSyntax _statement = SyntaxFactory.ExpressionStatement(
								SyntaxFactory.AssignmentExpression(SyntaxKind.SimpleAssignmentExpression,
									SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression,
										SyntaxFactory.IdentifierName(node.Declaration.Variables[i].Identifier).WithoutTrailingTrivia(),
											(SimpleNameSyntax)_assignment.Left), _assignment.OperatorToken,
											_assignment.Right.WithoutTrailingTrivia()).WithLeadingTrivia(_assignment.GetLeadingTrivia()));

								statements.Add(_statement);
							}
							else
							{
								Log.WarningLine($"{_initializer.Expressions[j]} is not AssignmentExpressionSyntax.");
							}
						}
					}
				}
			}
		}


		if (statements.Count != 0)
		{
			//Remove initializers.
			node = RemoveNodes_Local(node, toRemove, SyntaxRemoveOptions.KeepNoTrivia);

			statements[statements.Count - 1] = statements[statements.Count - 1].WithTrailingTrivia(node.GetTrailingTrivia());
			
			//insert a node 
			statements.Insert(0, node.WithoutTrailingTrivia());
			
			BlockSyntax transparentBlock = SyntaxFactory.Block(SyntaxFactory.List(statements)).WithAdditionalAnnotations(PredefinedAnnotations.TransparentBlock);
			return transparentBlock;
		}
		else
			return node;
	}

	public override SyntaxNode? VisitVariableDeclaration(VariableDeclarationSyntax node)
	{
		node = ReplaceNode_Local(node, node.Type, GetTypeVarOrLet(node.Type));

		node = (VariableDeclarationSyntax)base.VisitVariableDeclaration(node)!;

		return node;
	}
	//There is no VariableDeclaration in ForEachStatement, so do an explicit replacement of a type.
	public override SyntaxNode? VisitForEachStatement(ForEachStatementSyntax node)
	{
		node = ReplaceNode_Local(node, node.Type, GetTypeVarOrLet(node.Type));

		node = (ForEachStatementSyntax)base.VisitForEachStatement(node)!;

		return node;
	}
	public override SyntaxNode? VisitInvocationExpression(InvocationExpressionSyntax node)
	{
		if (node.Expression is IdentifierNameSyntax identifier)
		{
			if (identifier.Identifier.Text == "nameof")
			{
				ExpressionSyntax _arg = node.ArgumentList.Arguments[0].Expression;
				if (_arg is IdentifierNameSyntax)
				{
					LiteralExpressionSyntax literal = SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(_arg.ToString()));
					return literal;
				}
				else if (_arg is MemberAccessExpressionSyntax syntax)
				{
					LiteralExpressionSyntax literal = SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression, SyntaxFactory.Literal(syntax.Name.ToString()));
					return literal;
				}
				else
				{
					Log.WarningLine($"The argument of a nameof: \"{_arg.Kind()}\" is not supported.");
				}
			}
		}

		return base.VisitInvocationExpression(node);
	}
	public override SyntaxNode? VisitBaseExpression(BaseExpressionSyntax node)
	{
		return SyntaxFactory.IdentifierName("super").WithLeadingTrivia(node.GetLeadingTrivia());
	}
	public override SyntaxNode? VisitParameter(ParameterSyntax node)
	{
		node = (ParameterSyntax)base.VisitParameter(node)!;

		return SyntaxFactory.Parameter(attributeLists: node.AttributeLists, modifiers: node.Modifiers, type: null, identifier: node.Identifier, @default: node.Default);
	}
	public override SyntaxNode? VisitBaseList(BaseListSyntax node)
	{
		//TODO!
		//Erase interfaces!
		if (node.Types.Count >= 2)
		{
			List<BaseTypeSyntax> baseTypes = new();
			baseTypes.Add(node.Types[0].WithTrailingTrivia(node.Types[node.Types.Count - 1].GetTrailingTrivia()));
			node = node.WithTypes(SyntaxFactory.SeparatedList(baseTypes));
		}

		return node;
	}
	public override SyntaxNode? VisitArrayCreationExpression(ArrayCreationExpressionSyntax node)
	{
		node = (ArrayCreationExpressionSyntax)base.VisitArrayCreationExpression(node)!;

		InitializerExpressionSyntax? initializer = node.Initializer;
		ArgumentListSyntax arguments = SyntaxFactory.ArgumentList();

		if (initializer != null)
		{
			List<ArgumentSyntax> _list = new();
			for (int i = 0; i < initializer.Expressions.Count; i++)
			{
				_list.Add(SyntaxFactory.Argument(initializer.Expressions[i]));
			}
			arguments = arguments.WithArguments(SyntaxFactory.SeparatedList<ArgumentSyntax>(_list));
		}
		ObjectCreationExpressionSyntax obj = SyntaxFactory.ObjectCreationExpression(node.NewKeyword, SyntaxFactory.IdentifierName("Array"), argumentList: arguments, initializer: null);

		return obj;
	}
	public override SyntaxNode? VisitCatchDeclaration(CatchDeclarationSyntax node)
	{
		node = (CatchDeclarationSyntax)base.VisitCatchDeclaration(node)!;
		node = ReplaceNode_Local(node, node.Type, SyntaxFactory.IdentifierName(""));
		return node;
	}
	public override SyntaxNode? VisitCastExpression(CastExpressionSyntax node)
	{
		node = (CastExpressionSyntax)base.VisitCastExpression(node)!;
		return node.Expression;
	}
	public override SyntaxNode? VisitParenthesizedExpression(ParenthesizedExpressionSyntax node)
	{
		if (node.Expression.IsKind(SyntaxKind.AsExpression) || node.Expression.IsKind(SyntaxKind.CastExpression))
		{
			node = (ParenthesizedExpressionSyntax)base.VisitParenthesizedExpression(node)!;
			return node.Expression.WithLeadingTrivia(node.GetLeadingTrivia());
		}
		else
		{
			node = (ParenthesizedExpressionSyntax)base.VisitParenthesizedExpression(node)!;
			return node;
		}
	}
	public override SyntaxNode? VisitBinaryExpression(BinaryExpressionSyntax node)
	{
		node = (BinaryExpressionSyntax)base.VisitBinaryExpression(node)!;

		if (node.OperatorToken.IsKind(SyntaxKind.AsKeyword))
			return node.Left.WithoutTrailingTrivia();

		return node;
	}
	public override SyntaxNode? VisitLiteralExpression(LiteralExpressionSyntax node)
	{
		node = (LiteralExpressionSyntax)base.VisitLiteralExpression(node)!;

		if (node.IsKind(SyntaxKind.NumericLiteralExpression))
		{
			string _value = node.Token.Text;

			_value = _value.Replace("_", "");

			if (_value.EndsWith('f') ||
				_value.EndsWith('d') ||
				_value.EndsWith('m') ||
				_value.EndsWith('u') ||
				_value.EndsWith('l') ||
				_value.EndsWith('F') ||
				_value.EndsWith('D') ||
				_value.EndsWith('M') ||
				_value.EndsWith('U') ||
				_value.EndsWith('L'))
				_value = _value.Remove(_value.Length - 1);

			if (_value.Length > 10)
			{
				NumberStyles _styles = NumberStyles.AllowTrailingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent | NumberStyles.AllowCurrencySymbol;
				double _d = double.Parse(_value.Replace('.', ','), _styles);

				if (_value.StartsWith('-'))
				{
					//TODO? BigInt?
					if (_d <= -9007199254740991)
					{
						Log.WarningLine($"Number: {_d} is smaller then Number.MIN_SAFE_INTEGER(-9007199254740991) clamping!");
						_value = "Number.MIN_SAFE_INTEGER";
					}
				}
				else
				{
					if (_d >= 9007199254740991)
					{
						Log.WarningLine($"Number: {_d} is larger then Number.MAX_SAFE_INTEGER(9007199254740991) clamping!");
						_value = "Number.MAX_SAFE_INTEGER";
					}
				}
			}

			_value = _value.Replace(',', '.');

			if (node.Token.Text != _value)
			{
				//see source code for literal
				//return Literal(SymbolDisplay.FormatLiteral(value, quote: true), value);
				node = ReplaceToken_Local(node, node.Token, SyntaxFactory.Literal(SymbolDisplay.FormatLiteral(_value, quote: false), _value).WithLeadingTrivia(node.GetLeadingTrivia()).WithTrailingTrivia(node.GetTrailingTrivia()));
			}
		}

		if (node.IsKind(SyntaxKind.StringLiteralExpression))
		{
			if (node.HasDataAnnotation(PredefinedAnnotations.CheckStringForComposite_Data))
			{
				string _pattern = "({\\d+,?-?\\d*})";

				string _str = node.Token.Text;

				if (Regex.IsMatch(_str, _pattern))
				{
					_str = Regex.Replace(_str, _pattern, "%s");
					node = ReplaceToken_Local(node, node.Token, SyntaxFactory.Literal(SymbolDisplay.FormatLiteral(_str, quote: false), _str).WithLeadingTrivia(node.GetLeadingTrivia()).WithTrailingTrivia(node.GetTrailingTrivia()));
				}
			}
			
			if (node.Token.Text.StartsWith("@"))
				node = ReplaceToken_Local(node, node.Token, SyntaxFactory.Literal(SymbolDisplay.FormatLiteral("`" + node.Token.ValueText + "`", quote: false), node.Token.ValueText).WithLeadingTrivia(node.GetLeadingTrivia()).WithTrailingTrivia(node.GetTrailingTrivia()));
		}

		return node;
	}
	public override SyntaxNode? VisitIsPatternExpression(IsPatternExpressionSyntax node)
	{
		node = (IsPatternExpressionSyntax)base.VisitIsPatternExpression(node)!;

		if (node.Pattern.IsKind(SyntaxKind.ConstantPattern))
		{
			ConstantPatternSyntax _pattern = (ConstantPatternSyntax)node.Pattern;
			if (_pattern.Expression.IsKind(SyntaxKind.NullLiteralExpression))
			{
				node = ReplaceToken_Local(node, node.IsKeyword, node.IsKeyword.WithAdditionalAnnotations(PredefinedAnnotations.EqualsEqualsEquals));
			}
		}
		else if (node.Pattern.IsKind(SyntaxKind.NotPattern))
		{
			UnaryPatternSyntax _unaryPattern = (UnaryPatternSyntax)node.Pattern;
			if (_unaryPattern.Pattern.IsKind(SyntaxKind.ConstantPattern))
			{
				ConstantPatternSyntax _pattern = (ConstantPatternSyntax)_unaryPattern.Pattern;
				if (_pattern.Expression.IsKind(SyntaxKind.NullLiteralExpression))
				{
					node = ReplaceToken_Local(node, node.IsKeyword, node.IsKeyword.WithAdditionalAnnotations(PredefinedAnnotations.ExclamationEqualsEquals));
					node = ReplaceNode_Local(node, node, node.WithPattern(_pattern));
				}
			}
		}

		return node;
	}
	public override SyntaxNode? VisitGenericName(GenericNameSyntax node)
	{
		return SyntaxFactory.IdentifierName(node.Identifier.WithTrailingTrivia(node.GetTrailingTrivia()));
	}

	public override SyntaxNode? VisitQualifiedName(QualifiedNameSyntax node)
	{
		return node.Right;
	}
	public override SyntaxNode? VisitPostfixUnaryExpression(PostfixUnaryExpressionSyntax node)
	{
		if (node.IsKind(SyntaxKind.SuppressNullableWarningExpression))
			return node.Operand;
		else
			return base.VisitPostfixUnaryExpression(node);
	}
	public override SyntaxNode? VisitEnumDeclaration(EnumDeclarationSyntax node)
	{
		node = (EnumDeclarationSyntax)base.VisitEnumDeclaration(node)!;

		List<ExpressionSyntax> enumMembers = new();

		for (int i = 0; i < node.Members.Count; i++)
		{
			enumMembers.Add(SyntaxFactory.AssignmentExpression(SyntaxKind.SimpleAssignmentExpression,
							SyntaxFactory.IdentifierName(node.Members[i].Identifier).WithLeadingTrivia(node.Members[i].Identifier.LeadingTrivia).WithTrailingTrivia(node.Members[i].Identifier.TrailingTrivia),
							node.Members[i].EqualsValue == null ? SyntaxFactory.LiteralExpression(SyntaxKind.NullLiteralExpression, SyntaxFactory.Literal(i)) : node.Members[i].EqualsValue.Value).NormalizeWhitespace());
		}

		GlobalStatementSyntax local = SyntaxFactory.GlobalStatement(SyntaxFactory.LocalDeclarationStatement(
			SyntaxFactory.VariableDeclaration(
				SyntaxFactory.IdentifierName("const").WithLeadingTrivia(node.EnumKeyword.LeadingTrivia).WithTrailingTrivia(node.EnumKeyword.TrailingTrivia),
				SyntaxFactory.SingletonSeparatedList<VariableDeclaratorSyntax>(
					SyntaxFactory.VariableDeclarator(node.Identifier,
					argumentList: null,
					initializer: SyntaxFactory.EqualsValueClause(SyntaxFactory.Token(SyntaxKind.EqualsToken).WithLeadingTrivia(SyntaxFactory.Whitespace(" ")).WithTrailingTrivia(SyntaxFactory.Whitespace(" ")),
						SyntaxFactory.InitializerExpression(SyntaxKind.ArrayInitializerExpression, SyntaxFactory.SeparatedList<ExpressionSyntax>(enumMembers)))))))).WithTrailingTrivia(node.CloseBraceToken.TrailingTrivia);

		return local;
	}
	public override SyntaxNode? VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
	{
		node = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node)!;

		return SyntaxFactory.FileScopedNamespaceDeclaration(node.AttributeLists, node.Modifiers, node.NamespaceKeyword, node.Name, SyntaxFactory.Token(SyntaxKind.SemicolonToken), node.Externs, node.Usings, node.Members);
	}

	public override SyntaxNode? VisitOperatorDeclaration(OperatorDeclarationSyntax node)
	{
		node = (OperatorDeclarationSyntax)base.VisitOperatorDeclaration(node)!;

		SyntaxToken? _static = TryGetModifier(SyntaxKind.StaticKeyword, node.Modifiers);

		if (_static == null)
		{
			Log.WarningLine("See error CS0558, static and public must be present. Returning.");
			return node;
		}
		else
		{
			//Clear modifiers first.
			node = ReplaceTokens_Local(node, node.Modifiers, (o, r) => SyntaxFactory.Token(SyntaxKind.None));
			//Add static modifier.
			node = node.WithModifiers(SyntaxFactory.TokenList((SyntaxToken)_static));
		}


		node = node.WithReturnType(SyntaxFactory.IdentifierName(""));

		//same as method.
		//TODO! make a separate helper method.
		if (node.ExpressionBody != null)
		{
			BlockSyntax block = SyntaxFactory.Block(SyntaxFactory.ReturnStatement(node.AttributeLists,
				SyntaxFactory.Token(SyntaxKind.ReturnKeyword).WithLeadingTrivia(node.ExpressionBody!.Expression.GetLeadingTrivia()),
				node.ExpressionBody!.Expression.WithLeadingTrivia(SyntaxFactory.Space),
				SyntaxFactory.Token(SyntaxKind.SemicolonToken)));

			block = block.ReplaceToken(block.OpenBraceToken, block.OpenBraceToken.WithTrailingTrivia(node.ExpressionBody.ArrowToken.TrailingTrivia));

			block = block.ReplaceToken(block.CloseBraceToken, block.CloseBraceToken.WithLeadingTrivia(SyntaxFactory.Space).WithTrailingTrivia(node.SemicolonToken.TrailingTrivia));

			//first replace semicolon with none.
			node = ReplaceToken_Local(node, node.SemicolonToken, SyntaxFactory.Token(SyntaxKind.None));

			//second remove body expression
			node = RemoveNode_Local(node, node.ExpressionBody!, SyntaxRemoveOptions.KeepNoTrivia)!;

			node = node.WithBody(block);
		}

		return node;
	}
	public override SyntaxNode? VisitAttributeList(AttributeListSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitTypeParameterList(TypeParameterListSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitUsingDirective(UsingDirectiveSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitExternAliasDirective(ExternAliasDirectiveSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitDelegateDeclaration(DelegateDeclarationSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitEventDeclaration(EventDeclarationSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitUsingStatement(UsingStatementSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitUnsafeStatement(UnsafeStatementSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitConversionOperatorDeclaration(ConversionOperatorDeclarationSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitIndexerDeclaration(IndexerDeclarationSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitLockStatement(LockStatementSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitFixedStatement(FixedStatementSyntax node)
	{
		return null;
	}
	public override SyntaxNode? VisitCheckedStatement(CheckedStatementSyntax node)
	{
		return null;
	}

	private static SyntaxToken? TryGetModifier(SyntaxKind keyword, SyntaxTokenList modifiers)
	{
		SyntaxToken? mod = null;
		for (int i = 0; i < modifiers.Count; i++)
		{
			if (modifiers[i].IsKind(keyword))
			{
				mod = SyntaxFactory.Token(keyword).WithLeadingTrivia(modifiers[0].LeadingTrivia).WithTrailingTrivia(modifiers[0].TrailingTrivia);
				break;
			}
		}
		return mod;
	}

	private TypeSyntax GetTypeVarOrLet(TypeSyntax type)
	{
		if (_Options.UseVarOverLet)
			return SyntaxFactory.IdentifierName("var").WithLeadingTrivia(type.GetLeadingTrivia()).WithTrailingTrivia(type.GetTrailingTrivia());
		else
			return SyntaxFactory.IdentifierName("let").WithLeadingTrivia(type.GetLeadingTrivia()).WithTrailingTrivia(type.GetTrailingTrivia());

	}
	
	
	//debug stuff. TODO? With* methods???
	internal virtual T ReplaceToken_Local<T>(T node, SyntaxToken oldToken, SyntaxToken newToken) where T : SyntaxNode
	{
		return node.ReplaceToken(oldToken, newToken);
	}
	internal virtual T ReplaceNode_Local<T>(T node, SyntaxNode oldNode, SyntaxNode newNode) where T : SyntaxNode
	{
		return node.ReplaceNode(oldNode, newNode);
	}
	internal virtual T ReplaceTokens_Local<T>(T node, IEnumerable<SyntaxToken> tokens, System.Func<SyntaxToken, SyntaxToken, SyntaxToken> computeReplacementToken) where T : SyntaxNode
	{
		return node.ReplaceTokens(tokens, computeReplacementToken);
	}
	internal virtual T? RemoveNode_Local<T>(T node, SyntaxNode nodeToRemove, SyntaxRemoveOptions options) where T : SyntaxNode
	{
		return node.RemoveNode(nodeToRemove, options);
	}
	internal virtual T? RemoveNodes_Local<T>(T node, List<SyntaxNode> nodesToRemove, SyntaxRemoveOptions options) where T : SyntaxNode
	{
		return node.RemoveNodes(nodesToRemove, options);
	}
}

internal class WithoutSemanticRewriter_Debug : WithoutSemanticRewriter
{
	private readonly Stack<string> TEST3 = new Stack<string>();

	public OrderedDictionary<SyntaxToken, SyntaxToken> ReplacedTokens = new();
	public OrderedDictionary<SyntaxNode, SyntaxNode> ReplacedNodes = new();
	public OrderedDictionary<SyntaxNode, SyntaxRemoveOptions> RemovedNodes = new();
	public WithoutSemanticRewriter_Debug(CSTOJSOptions options) : base(options)
	{
		
	}
#if DEBUG
	public override SyntaxNode? Visit(SyntaxNode? node)
	{
		string str = string.Empty;
		if (node == null)
		{
			str += "\tNode: \n|null";
		}
		else
		{
			str += $"\tNode ({node.GetLocation().GetLineSpan()}): \n|";
			str += node.ToFullString();
		}

		str += "|\n";

		TEST3.Push(str);

		str = string.Empty;

		node = base.Visit(node)!;

		if (node == null)
			str += "\tReplaced node: \n|null";
		else
		{
			str += $"\tReplaced node (data annotation: {node.GetDataAnnotation()}): \n|";
			str += node.ToFullString();
		}
		str += "|\n";

		string nodeStr = TEST3.Pop();

		Log.WriteLine(nodeStr);
		Log.WriteLine(str);

		str = string.Empty;

		return node;
	}
#endif

	internal override T ReplaceToken_Local<T>(T node, SyntaxToken oldToken, SyntaxToken newToken)
	{
		ReplacedTokens.Add(oldToken, newToken);
		return node.ReplaceToken(oldToken, newToken);
	}
	internal override T ReplaceTokens_Local<T>(T node, IEnumerable<SyntaxToken> tokens, System.Func<SyntaxToken, SyntaxToken, SyntaxToken> computeReplacementToken)
	{
		foreach (SyntaxToken item in tokens)
		{
			ReplacedTokens.Add(item, computeReplacementToken(item, item));
		}
		return node.ReplaceTokens(tokens, computeReplacementToken);
	}

	internal override T ReplaceNode_Local<T>(T node, SyntaxNode oldNode, SyntaxNode newNode)
	{
		ReplacedNodes.Add(oldNode, newNode);
		return node.ReplaceNode(oldNode, newNode);
	}
	internal override T RemoveNode_Local<T>(T node, SyntaxNode nodeToRemove, SyntaxRemoveOptions options)
	{
		RemovedNodes.Add(nodeToRemove, options);
		return node.RemoveNode(nodeToRemove, options);
	}
	internal override T RemoveNodes_Local<T>(T node, List<SyntaxNode> nodesToRemove, SyntaxRemoveOptions options)
	{
		for (int i = 0; i < nodesToRemove.Count; i++)
		{
			RemovedNodes.Add(nodesToRemove[i], options);
		}
		return node.RemoveNodes(nodesToRemove, options);
	}
}