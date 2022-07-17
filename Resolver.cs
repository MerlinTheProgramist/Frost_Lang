using System;

namespace Frost
{
    
    class Resolver : Expr.Visitor<Void>, Stmt.Visitor<Void>
    {
        private Stack<Dictionary<string,Variable>> scopes = new Stack<Dictionary<string, Variable>>();
        private FunctionType currentFunction = FunctionType.NONE;
        private ClassState currentClass = ClassState.NONE;

        private Interpreter interpreter;

        public Resolver(Interpreter interpreter)
        {
            this.interpreter=interpreter;
        }

        public Void visitBlockStmt(Stmt.Block stmt)
        {
            beginScope();
            resolve(stmt.statements);
            endScope();
            return default(Void);
        }


        private void beginScope()
        {
            scopes.Push(new Dictionary<string, Variable>());
        }

        private void endScope()
        {
            foreach(Variable var in scopes.Peek().Values)
            {
                if(var.state != VariableState.USED)
                {
                    ErrorHandeling.warning(var.name, $"Variable '{var.name.lexeme}' was declared, but not used!");
                }
            }
            
            scopes.Pop();
        }

        public void resolve(List<Stmt> statements)
        {
            foreach(Stmt statement in statements)
            {
                resolve(statement);
            }
        }

        /*
        * Resolving Varialbe declarations
        */
        public Void visitVarStmt(Stmt.Var stmt)
        {
            
            declare(stmt.name);
            if(stmt.initializer is not null)
            {
                resolve(stmt.initializer);
            }
            define(stmt.name);

            return default(Void);
        }

        // add variable to scoles
        private void declare(Token name)
        {
            if(scopes.Count == 0) return;

            Dictionary<string, Variable> scope = scopes.Peek();

            // if declaring variable second time in the same scope
            if(scope.ContainsKey(name.lexeme))
            {
                ErrorHandeling.error(name, "Already a variable with this name in this scope!");
            }
            else
            {
                scope.Add(name.lexeme, new Variable(name, VariableState.DECLARED));
            }
            
            
                        
        }

        // set value to declared variable
        private void define(Token name)
        {
            if(scopes.Count == 0) return;
            scopes.Peek()[name.lexeme].state = VariableState.DEFINED;
        }


        // when variable is used
        public Void visitVariable(Expr.Variable expr)
        {
            if(scopes.Count > 0 && 
               scopes.Peek().ContainsKey(expr.name.lexeme) && 
               scopes.Peek()[expr.name.lexeme].state==VariableState.DECLARED)
            {
                ErrorHandeling.error(expr.name, "Can't read local variable in its own initializer.");
            }

            resolveLocal(expr, expr.name);
            return default(Void);
        }

        private void resolveLocal(Expr expr, Token name)
        {
            for(int i=scopes.Count - 1; i >=0; i--)
            {
                if(scopes.ToList()[i].ContainsKey(name.lexeme))
                {
                    scopes.ToList()[i][name.lexeme].state = VariableState.USED;

                    interpreter.resolve(expr, scopes.Count - 1 - i);
                    return;
                }
            }
        }

        /*
        * Resolving Variable assigment expressions
        */
        public Void visitAssign(Expr.Assign expr)
        {
            resolve(expr.value);
            resolveLocal(expr, expr.name);
            return default(Void);
        }

        /*
        * Resolving Function Declarations
        */

        public Void visitFunctionStmt(Stmt.Function stmt)
        {
            declare(stmt.name);
            define(stmt.name);

            resolveFunction(stmt, FunctionType.FUNCTION);
            return default(Void);
        }

        public Void visitFunction(Expr.Function expr)
        {
            return default(Void);
        }

        private void resolveFunction(Stmt.Function function, FunctionType type)
        {
            FunctionType enclosingFunction = currentFunction;
            currentFunction = type;

            beginScope();
            foreach(Token param in function.function.parameters)
            {
                declare(param);
                define(param);
            }
            resolve(function.function.body);
            endScope();

            currentFunction = enclosingFunction;
        }

        /*
        * Resolving Expressions
        */
        public Void visitExpressionStmt(Stmt.Expression stmt)
        {
            resolve(stmt.expression);
            return default(Void);
        }

        /*
        * Resolving If block statements
        */
        public Void visitIfStmt(Stmt.If stmt)
        {
            resolve(stmt.condition);
            resolve(stmt.thenBranch);
            if(stmt.elseBranch is not null) 
            resolve(stmt.elseBranch);
            return default(Void);
        }

        // other expressions
        public Void visitPrintStmt(Stmt.Print stmt)
        {
            resolve(stmt.expression);
            return default(Void);
        }
        public Void visitReturnStmt(Stmt.Return stmt)
        {
            if(currentFunction == FunctionType.NONE)
            {
                ErrorHandeling.error(stmt.keyword, "Can't return from top-level code");
            }

            if(stmt.value is not null)
            resolve(stmt.value);
            return default(Void);
        }
        public Void visitWhileStmt(Stmt.While stmt)
        {
            resolve(stmt.condition);
            resolve(stmt.body);
            return default(Void);
        }
        public Void visitBinary(Expr.Binary expr)
        {
            resolve(expr.left);
            resolve(expr.right);
            return default(Void);
        }
        public Void visitLogical(Expr.Logical expr)
        {
            resolve(expr.left);
            resolve(expr.right);
            return default(Void);
        }
        public Void visitCall(Expr.Call expr)
        {
            resolve(expr.callee);
            foreach(Expr argument in expr.arguments)
            resolve(argument);
            return default(Void);
        }
        public Void visitGrouping(Expr.Grouping expr)
        {
            resolve(expr.expression);
            return default(Void);
        }
        public Void visitUnary(Expr.Unary expr)
        {
            resolve(expr.right);
            return default(Void);
        }

        public Void visitLiteral(Expr.Literal expr)
        {
            return default(Void);
        }

        public Void visitClassStmt(Stmt.Class stmt)
        {
            ClassState enclosingClass = currentClass;
            currentClass = ClassState.CLASS;


            declare(stmt.name);
            define(stmt.name);

            beginScope();
            scopes.Peek().Add("this",new Variable(stmt.name, VariableState.DEFINED));

            foreach(Stmt.Function method in stmt.methods)
            {
                resolveFunction(method, FunctionType.METHOD);
            }
            endScope();


            currentClass = enclosingClass;
            return default(Void);
        }

        public Void visitGet(Expr.Get expr)
        {
            resolve(expr.obj);
            return default(Void);
        }

        public Void visitSet(Expr.Set expr)
        {
            resolve(expr.value);
            return default(Void);
        }

        public Void visitThis(Expr.This expr)
        {
            if(currentClass == ClassState.NONE)
            {
                ErrorHandeling.error(expr.keyword, "Can't use 'this' outsize of a class");
            }

            resolveLocal(expr, expr.keyword);
            return default(Void);
        }
        private void resolve(Stmt stmt)
        {
            stmt.accept(this);
        }
        
        private void resolve(Expr stmt)
        {
            stmt.accept(this);
        }

        private enum FunctionType
        {
            NONE=0,
            FUNCTION=1,
            METHOD=2
        }

        private enum VariableState
        {
            DECLARED=0,
            DEFINED=1,
            USED=2
        }
        private enum ClassState
        {
            NONE=0,
            CLASS=1
        }

        private class Variable
        {
            public Token name;
            public VariableState state;

            public Variable(Token name, VariableState state)
            {
                this.name = name;
                this.state = state;
            }
        }
    }
    
}