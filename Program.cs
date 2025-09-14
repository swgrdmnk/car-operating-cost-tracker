using Microsoft.VisualBasic.FileIO;

var path = @"C:\Users\Domi\source\repos\CarFuelCSVInterpreter\CarRefuel.csv";

var golfDataPoints = new List<DataManager>();
var caddyDataPoints = new List<DataManager>();

// Never change these values
const uint CADDY_STARTING_MILES = 148300;
const uint GOLF_STARTING_MILES = 208750;

//float var = golfDataPoints[0].PaidPricePerLiter;

try
{
    using (TextFieldParser csvParser = new TextFieldParser(path))
    {
        csvParser.CommentTokens = new string[] { "#" };
        csvParser.SetDelimiters(new string[] { "," });
        csvParser.HasFieldsEnclosedInQuotes = true;

        // Skip the row with the column names
        csvParser.ReadLine();

        while (!csvParser.EndOfData)
        {
            // Read current line fields, pointer moves to the next line.
            string[] fields = csvParser.ReadFields();

            var dataPoint = new DataManager
            {
                TimeStamp = fields[0],
                TypeOfCar = fields[1],
                Mileage = Convert.ToUInt32(fields[2]),
                PaidPricePerLiter = Convert.ToSingle(fields[3]),
                AmountOfGasRefueled = Convert.ToSingle(fields[4])
            };

            switch (fields[1])
            {
                case "Golf":
                    golfDataPoints.Add(dataPoint);
                    break;
                case "Caddy":
                    caddyDataPoints.Add(dataPoint);
                    break;
                default:
                    Console.WriteLine("Data error! No car was specified");
                    break;
            }
        }
    }
}
catch (FileNotFoundException ex)
{
    Console.WriteLine("Could not find file: " + ex.FileName);
}

DataParser dataParser = new DataParser();

Console.OutputEncoding = System.Text.Encoding.Unicode; // Adding this line allows us to print a € symbol to the console window
Console.WriteLine("Total Amount of money spent refueling caddy:" + dataParser.CalculateTotalMoneySpentRefueling(caddyDataPoints) + "€");

Console.OutputEncoding = System.Text.Encoding.Unicode; // Adding this line allows us to print a € symbol to the console window
Console.WriteLine("The all time average price per liter was:" + dataParser.CalculateAveragePricePerLiter(caddyDataPoints) + "€");

public class DataManager
{
    public string TimeStamp { get; set; }
    public string TypeOfCar { get; set; }
    public uint Mileage { get; set; }
    public uint KilometersDriven { get; set; }
    public float PaidPricePerLiter { get; set; }
    public float AmountOfGasRefueled { get; set; }
}

public class DataParser
{
    private float CalculateTotalLitersRefueled(List<DataManager> DataSet)
    {
        float toalSumOfGasRefueled = 0;

        for (int i = 0; i < DataSet.Count; i++)
        {
            toalSumOfGasRefueled += DataSet[i].AmountOfGasRefueled;
        }

        return toalSumOfGasRefueled;
    }

    public float CalculateAverageLitersRefueled(List<DataManager> DataSet)
    {
        return CalculateTotalLitersRefueled(DataSet) / DataSet.Count;
    }

    private float CalculateTotalSumOfPricesPaid(List<DataManager> DataSet)
    {
        float totalSumOfPaidPrices = 0;

        for (int i = 0; i < DataSet.Count; i++)
        {
            totalSumOfPaidPrices += DataSet[i].PaidPricePerLiter;
        }

        return totalSumOfPaidPrices;
    }

    public float CalculateAveragePricePerLiter(List<DataManager> DataSet)
    {
        return CalculateTotalSumOfPricesPaid(DataSet) / DataSet.Count;
    }

    private float CalculateMoneySpentOnSingleRefuel(float PaidPricePerLiter, float AmountOfGasRefueled)
    {
        return AmountOfGasRefueled * PaidPricePerLiter;
    }

    public float CalculateTotalMoneySpentRefueling(List<DataManager> DataSet)
    {
        float totalMoneySpent = 0;

        for (int i = 0;i < DataSet.Count;i++)
        {
            totalMoneySpent += CalculateMoneySpentOnSingleRefuel(DataSet[i].PaidPricePerLiter, DataSet[i].AmountOfGasRefueled);
        }

        return totalMoneySpent;
    }

    private float CalculateAverageConsumptionOnSingleEntry()
    {
        //
    }
}
