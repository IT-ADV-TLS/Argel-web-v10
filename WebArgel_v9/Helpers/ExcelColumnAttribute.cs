namespace WebArgel_v9.Helpers
{
    public class ExcelColumnAttribute : Attribute
    {
        public string Name { get; set; }

        public ExcelColumnAttribute(string name)
        {
            Name = name;
        }
    }
}
