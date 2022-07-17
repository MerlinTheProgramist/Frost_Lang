
namespace Frost
{
    public class Environment
    {
        public Environment? enclosing;
        private Dictionary<String, Object?> values = new Dictionary<String, Object?>();

        public Environment(Environment? enclosing = null)
        {
            this.enclosing = enclosing;
        }
        public Object get(Token name)
        {
            if(values.ContainsKey(name.lexeme))
            {
                Object? value = values[name.lexeme];
                if(value is not null)
                    return value;
                
                throw new RuntimeError(name, $"Variable '{name.lexeme}' has been defined but no value was set!");
            }

            if(enclosing!=null) return enclosing.get(name);

            throw new RuntimeError(name, $"Undefined variable name '{name.lexeme}'!");
        }
        
        public Object? getAt(int distance,String name)
        {
            return ancestor(distance).values[name];
        }

        private Environment ancestor(int distance)
        {
            Environment environment = this;
            for(int i=0;i<distance;i++)
            {
                if(environment.enclosing is not null)
                environment = environment.enclosing;
            }
            return environment;
        }

        public void define(String name, Object? value)
        {
            values.Add(name,value);
        }

        public void assign(Token name, Object? value)
        {
            if(values.ContainsKey(name.lexeme))
            {
                values[name.lexeme] = value;
                return;
            }
            if(enclosing is not null) 
            {
                enclosing.assign(name, value);
                return;
            }

            throw new RuntimeError(name, $"Undefined variable name '{name.lexeme}'!");
        }

        public void assignAt(int distance, Token name, Object? value)
        {
            ancestor(distance).values.Add(name.lexeme, value);
        }
        /*
        public void add_to(Token name, Object value)
        {
            if(values.ContainsKey(name.lexeme))
            {
                Object? access = values[name.lexeme];
                if(access is string && (value is string || value is double)){
                    value = (string)access + (string)value;
                    assign(name,value);
                    return;
                }
                else if(access is double && value is double)
                {
                    value = (double)access + (double)value;
                    assign(name,value);
                    return;
                }
                throw new RuntimeError(name, $"Can only add numbers or concat strings");
            }
            if(enclosing is not null) 
            {
                enclosing.add_to(name, value);
            }
            
        }
        */
    }
}