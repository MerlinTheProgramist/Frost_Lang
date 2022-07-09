namespace Frost
{
    class Return : RuntimeError
    {
        public Object? value;
        public Return(Object? value) : base(null,"")
        {
            
            this.value = value;
        }
    }

}