namespace kollok
{
    public partial class Form1
    {
        public class Carriage
        {
            public string Type { get; set; }
            public int SeatCount { get; set; }
            public int Number { get; set; }
            public ServiceClass Service { get; set; }

            public Carriage(string type, int seats, int number, ServiceClass service)
            {
                Type = type;
                SeatCount = seats;
                Number = number;
                Service = service;
            }

            public void Upgrade()
            {
                Number++;
                if (Service == ServiceClass.Platzkarte) Service = ServiceClass.Coupe;
                else if (Service == ServiceClass.Coupe) Service = ServiceClass.SV;
                else if (Service == ServiceClass.SV) Service = ServiceClass.Luxury;
            }
        }
    }
}
