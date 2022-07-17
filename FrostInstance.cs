using System.Collections.Generic;

namespace Frost
{
    public class FrostInstance
    {
        public FrostClass type {get; private set;}

        private Dictionary<String, Object?> fields = new Dictionary<String, Object?>();
        public FrostInstance(FrostClass type)
        {
            this.type = type;
        }

        public Object? get(Token name)
        {
            if(fields.ContainsKey(name.lexeme))
                return fields[name.lexeme];

            FrostFunction? method = type.findMethod(name.lexeme);
            if(method is not null) return method.bind(this); 

            throw new RuntimeError(name, 
                $"Undefined property '{name.lexeme}'!");
        }

        public void set(Token name, Object? value)
        {
            if(fields.ContainsKey(name.lexeme))
            {
                fields[name.lexeme] = value;
                return;  
            }
            fields.Add(name.lexeme, value);
        }


        public override string ToString()
        {
            return this.type.name + " instance";
        }
    }
}