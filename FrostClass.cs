using System.Collections.Generic;

namespace Frost
{
    public class FrostClass : FrostCallable
    {
        public String name;
        public Dictionary<String,FrostFunction> methods = new Dictionary<String,FrostFunction>();

        public FrostClass(string name, Dictionary<String,FrostFunction> methods)
        {
            this.name = name;
            this.methods = methods;
        }

        public override String ToString()
        {
            return name;
        }

        public Object call(Interpreter interpreter, List<Object> arguments)
        {
            FrostInstance instance = new FrostInstance(this);
            return instance;
        }

        public int arity()
        {
            return 0;
        }

        public FrostFunction? findMethod(string name)
        {
            if(methods.ContainsKey(name))
                return methods[name];
            
            return null;
        }
    }
}