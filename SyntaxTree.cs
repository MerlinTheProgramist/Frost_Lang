
using System;

namespace Frost{

    public abstract class Expr{
        
         

        public abstract R? accept<R>(Visitor<R> visitor);

        public class Binary : Expr
        {
            public Expr left;
            public Token operat;
            public Expr right;  
            public Binary(Expr left, Token operat, Expr right)
            {
                this.left = left;
                this.operat = operat;
                this.right = right;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitBinary(this);
            }
        }
        public class Grouping : Expr
        {
            public Expr expression;
            public Grouping(Expr expression)
            {
                this.expression = expression;
            }

            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitGrouping(this);
            }
        }
        public class Literal : Expr
        {
            public Object? value;
            public Literal(Object? value)
            {
                this.value = value;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitLiteral(this);
            }
        }
        public class Unary : Expr
        {
            public Token operat;
            public Expr right;  
            public Unary(Token operat, Expr right)
            {
                this.operat = operat;
                this.right = right;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitUnary(this);
            }
        }
        
        public class Variable : Expr
        {
            public Token name;
            public Variable(Token name)
            {
                this.name = name;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitVariable(this);
            }
        }
        
        public class Assign : Expr
        {
            public Token name;
            public Expr value;

            public bool plus_eq;
            public Assign(Token name, Expr value, bool plus_eq = false)
            {
                this.name = name;
                this.value = value;
                this.plus_eq = plus_eq;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitAssign(this);
            }
        }

        public class Logical : Expr
        {
            public Expr left;
            public Token oper;
            public Expr right;

            public Logical(Expr left, Token oper, Expr right) {
                this.left = left;
                this.oper = oper;
                this.right = right;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitLogical(this);
            }
        }
        
        public class Call : Expr
        {
            public Expr callee;
            public Token paren;
            public List<Expr> arguments;

            public Call(Expr callee, Token paren, List<Expr> arguments)
            {
                this.callee = callee;
                this.paren = paren;
                this.arguments = arguments;
            }
            public override R accept <R>(Visitor<R> visitor)
            {
                return visitor.visitCall(this);
            }
        }


        public class Function : Expr
        {
            public List<Token> parameters;
            public List<Stmt> body;

            public Function(List<Token> parameters, List<Stmt> body)
            {
                this.parameters = parameters;
                this.body = body;
            }
            public override R accept <R>(Visitor<R> visitor)
            {
                return visitor.visitFunction(this);
            }
        }
        
        public class Get : Expr
        {
            public Expr obj;
            public Token name;

            public Get(Expr obj,Token name)
            {   
                this.obj = obj;
                this.name = name;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitGet(this);
            }
        }
        
        public class Set : Expr
        {
            public Expr obj;
            public Token name;
            public Expr value;

            public Set(Expr obj, Token name, Expr value)
            {
                this.obj = obj;
                this.name = name;
                this.value = value;
            }

            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitSet(this);
            }
        }
        public class This : Expr
        {
            public Token keyword;

            public This(Token keyword)
            {
                this.keyword = keyword;
            }

            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitThis(this);
            }
        }
        /*
        public class Super : Expr
        {
            Token keyword,
                  method;
            Super(Token keyword, Token method)
            {   
                this.keyword = keyword;
                this.method = method;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitSuper(this);
            }
        }
        */
        public interface Visitor<R>{
        R visitBinary(Expr.Binary binary);
        R visitGrouping(Expr.Grouping binary);
        R visitLiteral(Expr.Literal binary);
        R visitUnary(Expr.Unary binary);
        R visitVariable(Expr.Variable expr);
        R? visitAssign(Expr.Assign expr);
        R visitLogical(Expr.Logical expr);
        R? visitCall(Expr.Call expr);
        R visitFunction(Expr.Function expr);
        R visitGet(Expr.Get expr);
        R visitSet(Expr.Set expr);
        R visitThis(Expr.This expr);
    }
   
    
    
        /*
        
        R visitGet(Get expr);
        
        R visitSet(Set expr);
        R visitSuper(Super expr);
        R visitThis(This expr);
        
        */
    }

    class AstPrinter:Expr.Visitor<String>
    {
        public String print(Expr expr)
        {
            return expr.accept<String>(this) ?? "nil";
        }

        private String parenTheSize(String name, params Expr[] exprs) {

            String builder = "";

            builder+="(" + name;
            foreach (Expr expr in exprs) 
            {
                builder+=" ";
                builder+=expr.accept(this);
            }
            builder+=")";

            return builder;
        }

        public String visitBinary(Expr.Binary expr)
        {
            return $"({expr.left.accept(this)} {expr.operat.lexeme} {expr.right.accept(this)})";
        }
        public String visitGrouping(Expr.Grouping expr)
        {
            return $"(group {expr.expression.accept(this)})";
        }
        public String visitLiteral(Expr.Literal expr)
        {
            return (String)(expr.value ?? "null");
        }
        public String visitUnary(Expr.Unary expr)
        {
            return $"({expr.operat.lexeme} {expr.right.accept(this)})";
        }
        
        public String visitVariable(Expr.Variable expr)
        {
            return $"(var {expr.name})";
        } 

        public String visitAssign(Expr.Assign expr)
        {
            return $"(to {expr.name} assign {expr.value})";
        }
        public String visitLogical(Expr.Logical expr)
        {
            return $"({expr.left} {expr.oper} {expr.right})";
        }
        public String visitCall(Expr.Call expr)
        {
            return $"(Call {expr.callee}({expr.arguments}) )";
        }

        public String visitFunction(Expr.Function expr)
        {
            return $"";
        }

        public String visitGet(Expr.Get expr)
        {
            return $"(get {expr.obj.ToString()})";
        }
        public String visitSet(Expr.Set expr)
        {
            return $"(get {expr.name.ToString()})";
        }
        public String visitThis(Expr.This expr)
        {
            return $"(This {expr.keyword})";
        }
    }
    
  }


