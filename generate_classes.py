from typing import List

def defineAst(fileName:str, baseName:str, types:List[str]):
    
    with open(fileName, "w") as f:
        
        f.write("namespace Frost{\n")
        f.write(f"public abstract class {baseName}\n")
        f.write("{\n")
        f.write("public abstract R accept<R>(Visitor<R> visitor);\n")
        
        for typ in types:
            typ = typ.split(":")
            class_name:str = typ[0].strip()
            fields:List[str] = typ[1].strip().split(",")

            f.write(f"public class {class_name} : {baseName}\n")
            f.write("{\n")

            # parameters
            for par in fields:
                f.write(f"public {par};\n")
            
            #constructor
            f.write(f"public {class_name}({typ[1].strip()})\n")
            f.write("{\n")
            for par in fields:
                par_n:str = par.strip().split(" ")[1]
                f.write(f"this.{par_n} = {par_n};\n")
            f.write("}\n")

            f.write("public override R accept<R>(Visitor<R> visitor)\n")
            f.write("{\n")
            
            f.write(f"return visitor.visit{class_name}(this);\n")

            f.write("}\n")
            f.write("}\n")
        f.write("}\n")

        f.write("public interface Visitor<R>{\n")
        for typ in types:
            class_name:str = typ.split(":")[0].strip()
            f.write(f"R visit{class_name}({baseName}.{class_name} expr);\n")
        f.write("}\n")

        f.write("class AstPrinter:Visitor<String>{\n")

        f.write('private String parenTheSize(String name, params Expr[] exprs) {            String builder = "";            builder+="(" + name;            foreach (Expr expr in exprs)             {                builder+=" ";                builder+=expr.accept(this);            }            builder+=")";            return builder;        }\n')
        
        for typ in types:
            typ = typ.split(":")
            class_name:str = typ[0].strip()
            fields:List[str] = typ[1].strip().split(",")
            f.write(f"public String visit{class_name}({baseName}.{class_name} expr)\n")
            f.write("{\n")
            # if("Token operat" in fields):
            #     f.write('return parenTheSize(expr.operat.lexeme, expr.right);\n')
            # elif("Object value" in fields):
            #     f.write('return expr.value.ToString() ?? "nil" ;\n')
            # elif ("Expr expression" in fields):
            #     f.write('return $"({expr.expression.ToString() ?? ""})";\n')
            # else:
            #    f.write('return $"(({expr.left}) {expr.operat} ({expr.right}))";')
            f.write('return "";')
            f.write("}\n")

        f.write("}\n")
        f.write("}\n")

def main():

    defineAst("SyntaxTree_py.cs", "Expr", [
      "Assign   : Token name, Expr value",
      "Binary   : Expr left, Token operat, Expr right",
      "Call     : Expr callee, Token paren, List<Expr> arguments",
      "Get      : Expr obj, Token name",
      "Grouping : Expr expression",
      "Literal  : Object value",
      "Logical  : Expr left, Token operat, Expr right",
      "Set      : Expr obj, Token name, Expr value",
      #"Super    : Token keyword, Token method",
      #"This     : Token keyword",
      "Unary    : Token operat, Expr right"
      "Variable : Token name"
    ]);

    defineAst("Stmt_py.cs", "Stmt", [
      "Block      : List<Stmt> statements",
      #"Class      : Token name, List<Stmt.Function> methods",
      #"Class      : Token name, Expr.Variable superclass," +
      #            " List<Stmt.Function> methods",
      "Expression : Expr expression",
      "Function   : Token name, List<Token> params," +
                  " List<Stmt> body",
      "If         : Expr condition, Stmt thenBranch," +
                  " Stmt elseBranch",
      "Print      : Expr expression",
      #"Return     : Token keyword, Expr value",
      "Var        : Token name, Expr initializer",
      "While      : Expr condition, Stmt body"
    ]);

if __name__ == "__main__":
    main()