using System.Collections.Generic;

namespace kollok
{
    public partial class Form1
    {
        public class Train
        {
            public int TrainNumber { get; set; }
            public List<Carriage> Carriages { get; set; }

            public Train(int trainNumber)
            {
                TrainNumber = trainNumber;
                Carriages = new List<Carriage>();
            }

            public void AddCarriage(Carriage carriage)
            {
                Carriages.Add(carriage);
            }
        }
    }
}
