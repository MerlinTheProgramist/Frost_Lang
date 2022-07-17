using System.Diagnostics;

namespace Frost
{
    public class FrostFunction : FrostCallable
    {
        private String? name;
        private Expr.Function declaration;
        private Environment closure;
        public FrostFunction(String? name, Expr.Function declaration, Environment closure)
        {
            this.name = name;
            this.declaration = declaration;
            this.closure = closure;
        }

        public Object? call(Interpreter interpreter, List<Object?> arguments)
        {
            Environment environment = new Environment(closure);//Interpreter.globals);
            for(int i=0;i<declaration.parameters.Count;i++)
            {
                environment.define(declaration.parameters[i].lexeme, arguments[i]);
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

        public int arity(){return declaration.parameters.Count;}
        
        public override String ToString()
        {
            if(name is null) return "<fn>";
            return $"<fn {name}>";
        }

        public FrostFunction bind(FrostInstance instance)
        {
            Environment environment = new Environment(closure);
            environment.define("this", instance);
            return new FrostFunction(name, declaration, environment);
        }
    }

    interface FrostCallable
    {
        public Object? call(Interpreter interpreter, List<Object?> arguments);
        public int arity(); // number of arguments
        
    }




    namespace Primitives
    {
        public class clock:FrostCallable
        {
            public int arity(){return 0;}
            public Object call(Interpreter interpreter, List<Object?> arguments)
            {
                return (double) Stopwatch.GetTimestamp()/10000.0/1000.0;
            }
        
            override public String ToString(){ return "<native_clock fn>";}    
        }

        public class input:FrostCallable
        {
            public int arity(){return 0;}
            public Object call(Interpreter interpreter, List<Object?> arguments)
            {
                return Console.ReadLine() ?? "";
            }
        
            override public String ToString(){ return "<native_input fn>";}    
        }

        public class exit:FrostCallable
        {
            public int arity(){return 0;}
            public Object call(Interpreter interpreter, List<Object?> arguments)
            {
                System.Environment.Exit(0);
                return null;
            }
        
            override public String ToString(){ return "<native_exit fn>";}    
        }
    }
}