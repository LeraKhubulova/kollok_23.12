using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace kollok
{
    public partial class Form1 : Form
    {


        public enum ServiceClass
        {
            Platzkarte, 
            Coupe,     
            SV,          
            Luxury,      
            Seated       
        }

        private List<Train> trains = new List<Train>();
        private string dataFile = "data.txt";

        private void ShowTable()
        {
            dataGridView1.Rows.Clear();

            foreach (var train in trains)
            {
                foreach (var carriage in train.Carriages)
                {
                    dataGridView1.Rows.Add(
                        train.TrainNumber,
                        carriage.Type,
                        carriage.SeatCount,
                        carriage.Number,
                        carriage.Service.ToString()
                    );
                }
            }
        }


        private List<Carriage> GetCarriagesBySeats(int min, int max)
        {
            return trains
                .SelectMany(t => t.Carriages)  // все вагоны всех поездов
                .Where(c => c.SeatCount >= min && c.SeatCount <= max)
                .ToList();
        }

        
        private List<Train> GetTrainsSortedBySeats()
        {
            return trains
                .OrderByDescending(t => t.Carriages.Sum(c => c.SeatCount))
                .ToList();
        }

        
        private string GetCarriagesGroupedByClass(int trainNumber)
        {
            var train = trains.FirstOrDefault(t => t.TrainNumber == trainNumber);

            if (train == null)
                return "Поезд не найден";

            var groups = train.Carriages
                .GroupBy(c => c.Service)
                .Select(g => $"{g.Key}: {g.Count()} вагонов");

            return $"Поезд №{trainNumber}:\n" + string.Join("\n", groups);
        }





        private void LoadData()
        {
            if (!File.Exists(dataFile))
                return;
            
                
                

            string[] lines = File.ReadAllLines(dataFile);
            Train currentTrain = null;

            foreach (string line in lines)
            {
                if (line.StartsWith("train="))
                {
                    int number = int.Parse(line.Substring(6));
                    currentTrain = new Train(number);
                    trains.Add(currentTrain);
                }
                else if (line.StartsWith("car=") && currentTrain != null)
                {
                    string[] parts = line.Substring(4).Split(',');
                    var carriage = new Carriage(
                        parts[0],
                        int.Parse(parts[1]),
                        int.Parse(parts[2]),
                        (ServiceClass)Enum.Parse(typeof(ServiceClass), parts[3])
                    );
                    currentTrain.AddCarriage(carriage);
                }
            }
        }


        private void SaveData()
        {
            List<string> lines = new List<string>();

            foreach (var train in trains)
            {
                lines.Add($"train={train.TrainNumber}");

                foreach (var carriage in train.Carriages)
                {
                    lines.Add($"car={carriage.Type},{carriage.SeatCount},{carriage.Number},{carriage.Service}");
                }
            }

            File.WriteAllLines(dataFile, lines);
        }

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            ShowTable();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ButtonVagn_Click(object sender, EventArgs e)
        {
            var result = GetCarriagesBySeats(30, 50);
            MessageBox.Show($"Вагонов с 30-50 местами: {result.Count}", "Запрос 1");
        }

        private void ButtonTrain_Click(object sender, EventArgs e)
        {
            var result = GetTrainsSortedBySeats();

            string message = "";
            foreach (var train in result)
            {
                int totalSeats = train.Carriages.Sum(c => c.SeatCount);
                message += $"Поезд {train.TrainNumber}: {totalSeats} мест\n";
            }

            MessageBox.Show(message, "Запрос 2");
        }

        private void ButtonGrup_Click(object sender, EventArgs e)
        {
            string result = GetCarriagesGroupedByClass(123);
            MessageBox.Show(result, "Запрос 3");
        }
    }
}
