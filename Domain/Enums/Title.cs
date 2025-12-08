namespace Domain.Enums
{
    public class Title
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        private Title(int id ,string name , string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
        public static Title Mr => new Title(1, "Mr", "Mr");
        public static Title Mrs => new Title(1, "Mrs", "Mrs");
        public static Title Ms => new Title(1, "Ms", "Ms");
        public static Title Miss => new Title(1, "Miss", "Miss");

        public override string ToString() => Name;
        public override bool Equals(object obj)=>
            obj is Title type && Id == type.Id;
    }
}
