public class ConsoleApp {

    public static void Main() {

        int number1 = 56;
        float number2 = 52.5f;
        float number3 = 1.0f;
        int vat = 16;

        float summed = number1 + number2 + number3;

        float totalTax = (summed / 100) * vat;

        summed += totalTax;

        Console.WriteLine("Price: " + summed);


    }
}

