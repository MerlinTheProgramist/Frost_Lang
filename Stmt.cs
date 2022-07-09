using System;

namespace Frost
{
    public abstract class Stmt{
        public interface Visitor<R> {
            
            R visitPrintStmt(Print stmt);
            R visitExpressionStmt(Expression stmt);
            R visitVarStmt(Var stmt);
            R visitBlockStmt(Block stmt);
            R visitIfStmt(If stmt);
            R visitWhileStmt(While stmt);
            R visitFunctionStmt(Function stmt);
            R visitReturnStmt(Return stmt);
            /*
            R visitClassStmt(Class stmt);
            
            
           
            */
        } 

        public abstract R accept<R>(Visitor<R> visitor);

        
        public class Block : Stmt
        {
            public List<Stmt> statements;
            public Block(List<Stmt> statements)
            {
                this.statements = statements;
            }

            public override R accept<R>(Visitor<R> visitor) {
                return visitor.visitBlockStmt(this);
            }
        } 
        

        public class Print : Stmt
        {
            public Expr expression;
            public Print(Expr expression)
            {
                this.expression = expression;
            }

            public override R accept<R>(Visitor<R> visitor) {
                 return visitor.visitPrintStmt(this);
            }
        }

        public class Expression : Stmt
        {
            public Expr expression;
            public Expression(Expr expression)
            {
                this.expression = expression;
            }

            public override R accept<R>(Visitor<R> visitor) {
                 return visitor.visitExpressionStmt(this);
            }
        }

        public class Var : Stmt
        {
            public Token name;
            public Expr? initializer;
            public Var(Token name,Expr? initializer)
            {
                this.name = name;
                this.initializer = initializer;
            }

            public override R accept<R>(Visitor<R> visitor) {
                 return visitor.visitVarStmt(this);
            }
        }

        public class While : Stmt
        {
            public Expr condition;
            public Stmt body;
            public While(Expr condition, Stmt body)
            {
                this.condition = condition;
                this.body = body;
            }

            public override R accept<R>(Visitor<R> visitor) {
                 return visitor.visitWhileStmt(this);
            }
        }


        public class If : Stmt
        {
            public Expr condition;
            public Stmt thenBranch;
            public Stmt? elseBranch;
            public If(Expr condition, Stmt thenBranch, Stmt? elseBranch)
            {
                this.condition = condition;
                this.thenBranch = thenBranch;
                this.elseBranch = elseBranch;
            }

            public override R accept<R>(Visitor<R> visitor) {
                 return visitor.visitIfStmt(this);
            }
        }

        public class Function : Stmt
        {
            public Token name;
            public List<Token> param;
            public List<Stmt> body;
            public Function(Token name, List<Token> param, List<Stmt> body)
            {
                this.name = name;
                this.param = param;
                this.body = body;
            }

            public override R accept<R>(Visitor<R> visitor) {
                 return visitor.visitFunctionStmt(this);
            }
        }

        public class Return : Stmt
        {
            public Token keyword;
            public Expr? value;

            public Return(Token keyword, Expr? value)
            {
                this.keyword = keyword;
                this.value = value;
            }
            public override R accept<R>(Visitor<R> visitor)
            {
                return visitor.visitReturnStmt(this);
            }
        }

    }
}