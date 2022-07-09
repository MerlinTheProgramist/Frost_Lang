using System.Diagnostics;

namespace Frost
{
    class FrostFunction : FrostCallable
    {
        private Stmt.Function declaration;
        private Environment closure;
        public FrostFunction(Stmt.Function declaration, Environment closure)
        {
            this.declaration = declaration;
            this.closure = closure;
        }

        public Object? call(Interpreter interpreter, List<Object> arguments)
        {
            Environment environment = new Environment(closure);//Interpreter.globals);
            for(int i=0;i<declaration.param.Count;i++)
            {
                environment.define(declaration.param[i].lexeme, arguments[i]);
            }
            // executeBlock restores enviroment from before, after passing through all the function code
            try{
                interpreter.executeBlock(declaration.body, environment);
            }catch(Return returnValue)
            {
                return returnValue.value;
            }
            return null;
        }

        public int arity(){return declaration.param.Count;}
        
        public override String ToString()
        {
            return $"<fn {declaration.name.lexeme}>";
        }
    }

    interface FrostCallable
    {
        public Object? call(Interpreter interpreter, List<Object> arguments);
        public int arity();
        
    }




    namespace Primitives
    {
        public class clock:FrostCallable
        {
            public int arity(){return 0;}
            public Object call(Interpreter interpreter, List<Object> arguments)
            {
                return (double) Stopwatch.GetTimestamp()/10000.0/1000.0;
            }
        
            override public String ToString(){ return "<native_clock fn>";}    
        }

        public class input:FrostCallable
        {
            public int arity(){return 0;}
            public Object call(Interpreter interpreter, List<Object> arguments)
            {
                return Console.ReadLine() ?? "";
            }
        
            override public String ToString(){ return "<native_input fn>";}    
        }
    }
}