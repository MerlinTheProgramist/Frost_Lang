
using System;
using System.Collections.Generic;

namespace Frost
{
    class Parser
    {
        private class ParseError : Exception { }

        private bool allowExpression;
        private bool foundExpression = false;

        private List<Token> tokens;
        private int current = 0;

        public Parser(List<Token> tokens)
        {
            this.tokens = tokens;
        }


        public Object? ParseRepl()
        {
            allowExpression = true;
            List<Stmt?> statements = new List<Stmt?>();
            while(!isAtEnd())
            {
                statements.Add(declaration());

                if(foundExpression)
                {
                    Stmt? last = statements.Last();
                    return (last is not null)?((Stmt.Expression)last).expression : null;    
                }
                                           
                allowExpression = false;
            }
            return statements;
        }

        public List<Stmt> parse()
        {
            List<Stmt> statements = new List<Stmt>();

            while(!isAtEnd())
            {
                Stmt? dec = declaration();
                if(dec is not null)
                    statements.Add(dec);
            }

            return statements;
        }

        
        private Stmt? declaration()
        {
            try{
                if(check(TokenType.FUN) && checkNext(TokenType.IDENTIFIER))
                {
                    consume(TokenType.FUN, null);
                    return function("function");
                }
                if(match(TokenType.VAR)) return varDeclaration();

                return statement();
            }
            catch //(ParseError error)
            {
                synchronize();
                return null;
            }
        }

        /*
        * kind - a string only for error message, types will be function, method, constructor itd
        */
        private Stmt.Function function(string kind)
        {
            Token name = consume(TokenType.IDENTIFIER, $"Expected {kind} name!");

            return new Stmt.Function(name, functionBody(kind));

        }

        private Expr.Function functionBody(string kind)
        {
            consume(TokenType.LEFT_PAREN, $"Expected '(' after {kind} name!");
            
            List<Token> parameters = new List<Token>();
            if(!check((TokenType.RIGHT_PAREN)))
            {
                do
                {
                    parameters.Add(consume(TokenType.IDENTIFIER, "Expected parameter name!"));
                }
                while(match(TokenType.COMMA));
            }

            if(parameters.Count > 8)
                error(peek(), "Really more than 8 arguments to a function call, are you mad?!");

            consume(TokenType.RIGHT_PAREN, "Expected ')' after parameters!");
            
            consume(TokenType.LEFT_BRACE, "Expected '{' "+$"before {kind} body!");
            List<Stmt> body = block();
            return new Expr.Function(parameters,body);
        }

        /* Parse variable declaration
        *  var name; // that creates variable with name and sets it to null
        *  var name = expression; // that creates variable wirh name and sets it to expresion result
        */
        private Stmt? varDeclaration()
        {
            Token name = consume(TokenType.IDENTIFIER, "Expected variable name!");

            Stmt? initializer = null;
            if(match(TokenType.EQUAL))
            { 
                    initializer = new Stmt.Var(name, expression());
            }

            consume(TokenType.SEMICOLON, "Expected ';' adter variable declaration.");

            return initializer;
        }

        private Stmt statement()
        {
            if(match(TokenType.CLASS))      return classStatement();
            if(match(TokenType.FOR))        return forStatement();
            if(match(TokenType.PRINT))      return printStatement();
            if(match(TokenType.RETURN))     return returnStatement();
            if(match(TokenType.WHILE))      return whileStatement();
            if(match(TokenType.IF))         return ifStatement();
            if(match(TokenType.LEFT_BRACE)) return new Stmt.Block(block());
            return /*printStatement();*/expressionStatement();
        }

        private Stmt classStatement()
        {
            Token name = consume(TokenType.IDENTIFIER, "Expected class name!");
            consume(TokenType.LEFT_BRACE, "Expected '{' before class body!");

            List<Stmt.Function> methods = new List<Stmt.Function>();
            while(!check(TokenType.RIGHT_BRACE))
            {
                methods.Add(function("method"));
            }

            consume(TokenType.RIGHT_BRACE, "Expected '}' after class body!");
            return new Stmt.Class(name,methods);
        }

        private Stmt returnStatement()
        {
            Token keyword = previous();
            Expr? value = null;
            if(!check(TokenType.SEMICOLON))
                value = expression();
            
            consume(TokenType.SEMICOLON, "Expected ';' after return!");
            return new Stmt.Return(keyword, value);
        }

        private Stmt forStatement()
        {
            consume(TokenType.LEFT_PAREN, "Expected '(' after 'for'.");

            Stmt? initializer;
            if(match(TokenType.SEMICOLON)){
                initializer = null;
            }else if (match(TokenType.VAR)){
                initializer = varDeclaration();
            }else{
                initializer = expressionStatement();
            }

            Expr? condition = null;
            if(!check(TokenType.SEMICOLON))
                condition = expression();
            consume(TokenType.SEMICOLON,"Expected ';' after loop condition");

            Expr? increment = null;
            if(!check(TokenType.RIGHT_PAREN))
                increment = expression();
            consume(TokenType.RIGHT_PAREN,"Expected ')' adter for clauses.");
            
            Stmt body = statement();

            if(increment is not null)
            {
                body = new Stmt.Block(
                    new List<Stmt>(){
                        body,
                        new Stmt.Expression(increment)
                    }
                );
            }

            if(condition is null)
                condition = new Expr.Literal(true);
            body = new Stmt.While(condition, body);

            if(initializer is not null)
            body = new Stmt.Block(new List<Stmt>(){initializer,body});

            return body;
        }

        private Stmt whileStatement()
        {
            consume(TokenType.LEFT_PAREN, "Expected '(' after 'while'.");
            Expr condition = expression();
            consume(TokenType.RIGHT_PAREN, "Expected ')' after condition.");
            Stmt body = statement();
            return new Stmt.While(condition, body);
        }

        private Stmt ifStatement()
        {
            consume(TokenType.LEFT_PAREN, "Expected '(' after 'if'!");
            Expr condition = expression();
            consume(TokenType.RIGHT_PAREN,"Expected ')' after if condition!");

            Stmt thenBranch = statement();
            Stmt? elseBranch = null;
            if(match(TokenType.ELSE))
                elseBranch = statement();
            return new Stmt.If(condition, thenBranch, elseBranch);
            
        }

        private List<Stmt> block()
        {
            List<Stmt> statements = new List<Stmt>();

            while(!check(TokenType.RIGHT_BRACE) && !isAtEnd())
            {
               Stmt? dec = declaration();
                if(dec is not null)
                    statements.Add(dec);
            }

            consume(TokenType.RIGHT_BRACE, "Expected '}' after block.");
            return statements;
        }

        private Stmt printStatement()
        {
            Expr value = expression();
            consume(TokenType.SEMICOLON, "Expected `;` after a value.");
            return new Stmt.Print(value);
        }

        private Stmt expressionStatement()
        {
            Expr expr = expression();

            if(allowExpression && isAtEnd())
                foundExpression=true;
            else
                consume(TokenType.SEMICOLON, "Expected `;` after an expression.");
            return new Stmt.Expression(expr);
        }



        private Expr expression()
        {
            return assigment();
        }

        private Expr assigment()
        {
            Expr expr = or();

            bool eq = match(TokenType.EQUAL);
            bool plus_eq = match(TokenType.PLUS_EQUAL);
            bool plus_plus = match(TokenType.PLUS_PLUS);
            bool minus_minus = match(TokenType.MINUS_MINUS);
            if(plus_plus || plus_eq || minus_minus || eq)
            {
                Token equals = previous();

                if(expr is Expr.Variable)
                {
                    Expr? value = null;

                    if(plus_eq || eq)
                        value = assigment();

                    if(plus_eq)
                        value = new Expr.Binary(expr,new Token(TokenType.PLUS,"+",null,equals.line),value ?? assigment());
                    else if(plus_plus)
                        value = new Expr.Binary(expr,new Token(TokenType.PLUS,"+",null,equals.line),new Expr.Literal(1d));
                    else if(minus_minus)
                        value = new Expr.Binary(expr,new Token(TokenType.PLUS,"+",null,equals.line),new Expr.Literal(-1d));
                    
                    Token name = ((Expr.Variable)expr).name;
                    return new Expr.Assign(name,value ?? assigment());
                } 
                else if(expr is Expr.Get)
                {
                    Expr.Get get = (Expr.Get)expr;
                    return new Expr.Set(get.obj, get.name, assigment());
                }

                error(equals, "Invalid assigment target!");
            }
            

            return expr;
        }

        private Expr or()
        {
            Expr expr = and();

            while(match(TokenType.OR, TokenType.XOR))
            {
                Token operat = previous();
                Expr right = and();
                expr = new Expr.Logical(expr, operat, right);
            }
            return expr;
        }

        private Expr and()
        {
            Expr expr = equality();

            while(match(TokenType.AND))
            {
                Token operat = previous();
                Expr right = equality();
                expr = new Expr.Logical(expr,operat,right);
            }
            return expr;
        }

        /* EQUALITY EXPRESSION
        *   equality → comparison ( ( "!=" | "==" ) comparison )* ;
        *
        *   matches equality like a==b!=c or any other by skipping the while and just executes once comparison() method
        */
        private Expr equality()
        {
            Expr expr = comparison();

            while (match(TokenType.BANG_EQUAL, TokenType.EQUAL_EQUAL))
            {
                Token operat = previous();
                Expr right = comparison();
                expr = new Expr.Binary(expr, operat, right);
            }
            return expr;
        }

        /*  COMPARISON EXPRESSION
         *
         *  comparison → term ( ( ">" | ">=" | "<" | "<=" ) term )* ;
        */
        private Expr comparison()
        {
            Expr expr = term();

            while (match(TokenType.GREATER, TokenType.GREATER_EQUAL, TokenType.LESS, TokenType.LESS_EQUAL))
            {
                Token operat = previous();
                Expr right = term();
                expr = new Expr.Binary(expr, operat, right);
            }

            return expr;
        }

        /*  COMPARISON EXPRESSION
          *
          *  comparison → term ( ( ">" | ">=" | "<" | "<=" ) term )* ;
         */
        private Expr term()
        {
            Expr expr = factor();

            while (match(TokenType.MINUS, TokenType.PLUS))
            {
                Token operat = previous();
                Expr right = factor();
                expr = new Expr.Binary(expr, operat, right);
            }

            return expr;
        }


        /*  MULTIPLICATION AND DIVISION EXPRESSION
         *
         *  factor → unary (( "/" | "*" ) unary)*
        */
        private Expr factor()
        {
            Expr expr = unary();

            while (match(TokenType.SLASH, TokenType.STAR))
            {
                Token operat = previous();
                Expr right = unary();
                expr = new Expr.Binary(expr, operat, right);
            }

            return expr;
        }


        /*  UNARY EXPRESSION
         *
         *  unary → ( "!" | "-" ) unary | primary
        */
        private Expr unary()
        {
            while (match(TokenType.BANG, TokenType.MINUS))
            {
                Token operat = previous();
                Expr right = unary();
                return new Expr.Unary(operat, right);
            }

            return call();
        }

        private Expr call()
        {
            Expr expr = primary();

            while(true)
            {
                if(match(TokenType.LEFT_PAREN))
                    expr =  finishCall(expr);
                else if(match(TokenType.DOT))
                {
                    Token name = consume(TokenType.IDENTIFIER, 
                    "Expected property name after '.'!");
                    expr = new Expr.Get(expr, name);
                }
                else 
                    break;
            }

            return expr;
        }

        private Expr finishCall(Expr callee)
        {
            List<Expr> arguments = new List<Expr>();

            if(!check((TokenType.RIGHT_PAREN)))
            {
                do
                {
                    arguments.Add(expression());
                }while(match(TokenType.COMMA));
            }

            if(arguments.Count > 255)
                error(peek(), "Really more than 255 arguments to a function call, are you mad?!");
            

            Token paren = consume(TokenType.RIGHT_PAREN, "Expected ')' after arguments!");

            return new Expr.Call(callee, paren, arguments);
        }

        private Expr primary()
        {
            if (match(TokenType.FALSE)) return new Expr.Literal(false);
            if (match(TokenType.TRUE)) return new Expr.Literal(true);
            if (match(TokenType.NIL)) return new Expr.Literal(null);

            if (match(TokenType.NUMBER, TokenType.STRING))
            {
                return new Expr.Literal(previous().literal);
            }

            if(match(TokenType.THIS))
            {
                return new Expr.This(previous());
            }

            if(match(TokenType.IDENTIFIER))
            {
                return new Expr.Variable(previous());
            }

            if (match(TokenType.LEFT_PAREN))
            {
                Expr expr = expression();
                consume(TokenType.RIGHT_PAREN, "Expected ')' after expression.");
                return new Expr.Grouping(expr);
            }

            if(match(TokenType.FUN))
            {
                return functionBody("anonnymous");
            }

            throw error(peek(), "Expected expression.");
        }

        // if the next token is expected type
        private bool match(params TokenType[] types)
        {
            foreach (TokenType type in types)
            {
                if (check(type))
                {
                    advance();
                    return true;
                }
            }
            return false;
        }

        // find closing bracket
        private Token consume(TokenType type, String? message)
        {
            if (check(type)) return advance();

            throw error(peek(), message ?? "");
            
        }

        // if current token is the given type 
        private bool check(TokenType type)
        {
            if (isAtEnd()) return false;
            return peek().type == type;
        }

        private bool checkNext(TokenType type)
        {
            if(isAtEnd()) return false;
            if(tokens[current + 1].type == TokenType.EOF) return false;
            return tokens[current + 1].type == type;
        }

        // iterate to next token if exists
        private Token advance()
        {
            if (!isAtEnd()) current++;
            return previous();
        }
        private bool isAtEnd()
        {
            return peek().type == TokenType.EOF;
        }
        // get next Token
        private Token peek()
        {
            return tokens[current];
        }
        // get previous Token
        private Token previous()
        {
            return tokens[current - 1];
        }


        private ParseError error(Token token, String message)
        {
            ErrorHandeling.error(token, message);
            return new ParseError();
        }

        // synchronize tokens if exception accures, and prepare it to be parsing futher
        // discard tokens until found a statement boundary
        // to avoid errors that would cascade thrue all expression tree branches 
        private void synchronize()
        {
            advance();

            while (!isAtEnd())
            {
                // if encountered semicolon the its end of thi
                if (previous().type == TokenType.SEMICOLON) return;

                switch (peek().type)
                {
                    case TokenType.CLASS:
                    case TokenType.FUN:
                    case TokenType.VAR:
                    case TokenType.FOR:
                    case TokenType.IF:
                    case TokenType.WHILE:
                    case TokenType.PRINT:
                    case TokenType.RETURN:
                        return;
                }

                advance();
            }
        }


    }

}