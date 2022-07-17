using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Frost
{
    public class Interpreter:Expr.Visitor<Object>, Stmt.Visitor<Void>
    {
        static public Environment globals = new Environment();
        private Environment environment = globals;
        private Dictionary<Expr, int> locals = new Dictionary<Expr, int>();



        public Interpreter()
        {

            // Find and add all Primitives objects from that Namespace
            List<Type> primitives = Assembly
            .GetExecutingAssembly()
            .GetTypes()
            .Where(t=>String.Equals(t.Namespace, "Frost.Primitives", StringComparison.Ordinal)).ToList();

            foreach(var p in primitives)
            {
                try{
                    //Console.WriteLine("Type name:"+p.Name);
                    ConstructorInfo? ctor = p.GetConstructor(Type.EmptyTypes);
                    if(ctor is not null)
                        globals.define(
                            p.Name,
                            ctor.Invoke(Type.EmptyTypes)
                        );
                }
                catch{}
            }
        }

        public void interpret(List<Stmt> statements) 
        {
            try
            {
                foreach(Stmt statement in statements)
                {
                    execute(statement);
                }
            }
            catch(RuntimeError error)
            {
                ErrorHandeling.runtimeError(error);
            }
        }

        public String? interpret(Expr expr)
        {
            try
            {
                Object? value = evaluate(expr);
                return stringify(value);
            }catch(RuntimeError error)
            {
                ErrorHandeling.runtimeError(error);
                return null;
            }
        }

        private void execute(Stmt stmt)
        {
            stmt.accept(this);
        }

        private string stringify(Object? obj) 
        {
            return (obj is not null)?obj.ToString()??"nil":"nil";   
        }

        public Object visitLiteral(Expr.Literal expr) 
        {
            return expr.value ?? "nil";
        }

        public Object visitGrouping(Expr.Grouping expr)
        {
            return evaluate(expr.expression);
        }
        private object? evaluate(Expr expression)
        {
            return expression.accept(this);
        }

        public Object visitUnary(Expr.Unary expr) 
        {
            Object? right = evaluate(expr.right);

            
            switch (expr.operat.type) 
            {
                case (TokenType.BANG):
                    return !isTruthly(right);

                case (TokenType.MINUS):
                    if(right is not null)
                    return -(double)right;
                    return 0;
            }
            throw new RuntimeError(expr.operat, "Some Unary error occured, but I sweer, I have no idea what you messed up. Sorry :("); 
        }
        private bool isTruthly(Object? obj) 
        {
            if (obj == null || (obj is double && (double)obj == 0)) return false;
            if (obj is string && (string)(obj)=="") return false;
            
            if (obj is bool) return (bool)obj;
            return true;
        }

        public Object visitBinary(Expr.Binary expr) 
        {
            Object? left = evaluate(expr.left),
                   right = evaluate(expr.right);
            

            switch (expr.operat.type) 
            {
                case TokenType.MINUS:
                    checkNumberOperands(expr.operat, left, right);
                    return (double)left - (double)right;
                case TokenType.SLASH:
                    checkNumberOperands(expr.operat, left, right);
                    if((double)right!=0d)
                        return (double)left / (double)right;
                    throw new RuntimeError(expr.operat, " U can't break laws of math, its inlegal to devide by 0!"); //You should know that, if you want to be called a programmer");
                case TokenType.STAR:
                    checkNumberOperands(expr.operat, left, right);
                    return (double)left * (double)right;
                
                case TokenType.PLUS:
                    if (left is double && right is double)
                        return (double)left + (double)right;
                    if (left is string && right is string)
                        return (string)left + (string)right;
                    if (right is string || left is string)
                        return stringify(left) + stringify(right);
                    throw new RuntimeError(expr.operat, "Operands must be two numbers or two strings!");

                case TokenType.GREATER:
                case TokenType.GREATER_EQUAL:
                case TokenType.LESS:
                case TokenType.LESS_EQUAL:
                    checkNumberOrStringOperands(expr.operat,left,right);
                    return inEquealality(expr.operat, left, right);

                case TokenType.BANG_EQUAL:
                    return !isEquel(left,right);
                case TokenType.EQUAL_EQUAL:
                    return isEquel(left, right);
            }
            throw new RuntimeError(expr.operat, "Some message here Idk what happend to your code, but we counldn't help you. Sorry ):");
        }

        private void checkNumberOperands(Token operat, object? left, object? right)
        {
            if (left is double && right is double) return;
            throw new RuntimeError(operat, "Operands must be numbers!");
        }
        private void checkNumberOrStringOperands(Token operat, object left, object right)
        {
            if ((left is double || left is string) && (right is double || right is string)) return;
            throw new RuntimeError(operat, "Operands must be numbers or strings!");
        }

        private bool inEquealality(Token operant, object left, object right) 
        {
            double left_d = (left is string) ? ((string)left).Length : (double)left,
                   right_d = (right is string) ? ((string)right).Length : (double)right;

            switch (operant.type) 
            {
                case TokenType.GREATER:
                    return left_d > right_d;
                case TokenType.GREATER_EQUAL:
                    return left_d >= right_d;
                case TokenType.LESS:
                    return left_d < right_d;
                case TokenType.LESS_EQUAL:
                    return left_d <= right_d;
            }

            throw new RuntimeError(operant, "Operands must be two numbers or two strings!");
        }

        private bool isEquel(Object a, Object b) 
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;

            return a.Equals(b);
        }

        public Void visitExpressionStmt(Stmt.Expression stmt)
        {
            evaluate(stmt.expression);
            return default(Void);
        }

        public Void visitPrintStmt(Stmt.Print stmt)
        {
            Object value = evaluate(stmt.expression);
            Console.WriteLine(stringify(value));
            return default(Void);
        }

        public Void visitVarStmt(Stmt.Var stmt)
        {
            Object? value = null;
            if(stmt.initializer != null)
            {
                value = evaluate(stmt.initializer);
            }
            environment.define(stmt.name.lexeme, value);
            return default(Void);
        }

        public Object? visitVariable(Expr.Variable expr)
        {
            return LookupVariable(expr.name, expr);
        }

        private Object? LookupVariable(Token name, Expr expr)
        {
            if(locals.ContainsKey(expr))
            {
                int distance = locals[expr];
                return environment.getAt(distance, name.lexeme);
            }
            else
            {
                return globals.get(name);
            }
            
        }

        public Object? visitAssign(Expr.Assign expr)
        {
            Object? value = evaluate(expr.value);

            if(locals.ContainsKey(expr))
            {
                int distance = locals[expr];
                environment.assignAt(distance, expr.name, value);
            }
            else
            {
                globals.assign(expr.name, value);
            }
            /*if(expr.plus_eq)
                environment.add_to(expr.name, value);
            else*/
                environment.assign(expr.name, value);
            return value;
        }
        public Void visitBlockStmt(Stmt.Block stmt)
        {
            executeBlock(stmt.statements, new Environment(environment));
            return default(Void);
        }

        public Void visitIfStmt(Stmt.If stmt)
        {
            if(isTruthly(evaluate(stmt.condition)))
                execute(stmt.thenBranch);
            else if(stmt.elseBranch is not null)
                execute(stmt.elseBranch);

            return default(Void);
        }

        public Object visitLogical(Expr.Logical expr)
        {
            Object left = evaluate(expr.left);

            if(expr.oper.type == TokenType.OR)
            {
                if(isTruthly(left)) return left;
            }
            else if(expr.oper.type == TokenType.AND)
            {
                if(!isTruthly(left)) return left;
            }
            else //xor
            {
                return isTruthly(left) ^ isTruthly(evaluate(expr.right));
            }

            return evaluate(expr.right);
        }

        public Void visitWhileStmt(Stmt.While stmt)
        {
            while(isTruthly(evaluate(stmt.condition)))
            {
                execute(stmt.body);
            }
            return default(Void);
        }
        
        public Void visitFunctionStmt(Stmt.Function stmt)
        {
            String name = stmt.name.lexeme;
            environment.define(stmt.name.lexeme, new FrostFunction(name,stmt.function,environment));
            return default(Void);
        }
        
        public Object visitFunction(Expr.Function expr)
        {
            return new FrostFunction(null, expr, environment);
        }

        public Object? visitCall(Expr.Call expr)
        {
            Object? callee = evaluate(expr.callee);

            List<Object?> arguments = new List<Object?>();
            foreach(Expr argument in expr.arguments)
            {
                arguments.Add(evaluate(argument));
            }

            if(callee is not FrostCallable)
                throw new RuntimeError(expr.paren, "Can only call functions and classes.");

            FrostCallable function = (FrostCallable)callee;

            if(arguments.Count != function.arity())
                throw new RuntimeError(expr.paren, $"Expected {function.arity()} arguments but got {arguments.Count}!");            
            
            return function.call(this, arguments);
        }

        public Void visitReturnStmt(Stmt.Return stmt)
        {
            Object? value = null;
            if(stmt.value is not null) value = evaluate(stmt.value);
            throw new Return(value); 
        }
        
        public Void visitClassStmt(Stmt.Class stmt)
        {
            environment.define(stmt.name.lexeme, null);
            

            Dictionary<String, FrostFunction> methods = new Dictionary<string, FrostFunction>();
            foreach(Stmt.Function method in stmt.methods)
            {
                FrostFunction function = new FrostFunction(method.name.lexeme, method.function, environment);
                methods.Add(method.name.lexeme, function);
            }

            FrostClass klass = new FrostClass(stmt.name.lexeme, methods);
            environment.assign(stmt.name, klass);

            return default(Void);
        }
        
        public Object? visitGet(Expr.Get expr)
        {
            Object? obj = evaluate(expr.obj);
            if(obj is FrostInstance)
                return ((FrostInstance)obj).get(expr.name);
            
            throw new RuntimeError(expr.name, 
            "Only instances have properties");
        }
        public Object? visitSet(Expr.Set expr)
        {
            Object? obj = evaluate(expr.obj);

            if(obj is not FrostInstance)
                throw new RuntimeError(expr.name, "Only instances have fields");
            
            Object? value = evaluate(expr.value);
            ((FrostInstance)obj).set(expr.name, value);
            return value;
        }
        
        public Object? visitThis(Expr.This expr)
        {
            return LookupVariable(expr.keyword,expr);
        }

        public void executeBlock(List<Stmt> statements, Environment environment)
        {
            Environment previous = this.environment;
            try{
                this.environment = environment;
                foreach(Stmt statement in statements)
                {
                    execute(statement);
                }
            }finally
            {
                this.environment = previous;
            }
        }


        /// <summary>
        /// Method <c>resolve</c> 
        /// 
        /// </summary>
        /// <param name="depth">number of enviroments between the current one and the enclosing one, <br></br> where the interpreter can find the variables value</param>
        public void resolve(Expr expr, int depth)
        {
            locals.Add(expr,depth);
        }
    }

    //[StructLayout(LayoutKind.Sequential, Size = 0)]
    public struct Void { }

}
 