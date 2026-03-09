namespace Ch7Ex3Auditor
{
    class Auditor
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
    }
    class Business
    {
        public string bName { get; set; }
        public string bType { get; set; }
        public string bAddress { get; set; }
        public Auditor bAuditor { get; set; }
        public void DisplayBusinessInfo()
        {
            Console.WriteLine($"Business Name: {bName}");
            Console.WriteLine($"Business Type: {bType}");
            Console.WriteLine($"Business Address: {bAddress}");
            Console.WriteLine("Auditor Information:");
            Console.WriteLine($"Auditor Name: {bAuditor.Name}");
            Console.WriteLine($"Auditor Phone Number: {bAuditor.PhoneNumber}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Auditor Business Containment Example");
            Auditor auditor = new Auditor 
            { 
                Name = "John Doe",
                PhoneNumber = "123-456-7890" 
            };
            Business business = new Business 
            { 
                bName = "Tech Solutions", 
                bType = "IT Services", 
                bAddress = "123 Main St, Anytown, USA", 
                bAuditor = auditor
            };
            business.DisplayBusinessInfo();
        }
    }
}
