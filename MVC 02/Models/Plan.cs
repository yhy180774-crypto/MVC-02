namespace MVC_02.Models
{
    public class Plan
    {
        internal object Description;

        public bool IsActive { get; internal set; }
        public int Id { get; internal set; }
        public int DurationDays { get; internal set; }
        public int Price { get; internal set; }
        public object Name { get; internal set; }
    }
}
