using System;

class Program
{
    static void main()
    {
        // Arrays to store element data

        int[] atomicNumbers = new int[30];
        string[] names = new string[30];
        string[] classes = new string[30];

        //Storing first 30 elements

        atomicNumbers[0] = 1; names[0] = "Hydrogen"; classes[0] = "Nonmetal";
        atomicNumbers[1] = 2; names[1] = "Helium"; classes[1] = "Noble Gas";
        atomicNumbers[2] = 3; names[2] = "Lithium"; classes[2] = "Alkali Metal";
        atomicNumbers[3] = 4; names[3] = "Beryllium"; classes[3] = "Alkaline Earth Metal";
        atomicNumbers[4] = 5; names[4] = "Boron"; classes[4] = "Metalloid";
        atomicNumbers[5] = 6; names[5] = "Carbon"; classes[5] = "Nonmetal";
        atomicNumbers[6] = 7; names[6] = "Nitrigen"; classes[6] = "Nonmetal";
        atomicNumbers[7] = 8; names[7] = "Oxygen"; classes[7] = "Nonmetal";
        atomicNumbers[8] = 9; names[8] = "Flourine"; classes[8] = "Halogen";
        atomicNumbers[i] = 10; names[9] = "Neon"; classes[9] = "Noble Gas";
        atomicNumbers[10] = 11; names[10] = "Sodium"; classes[10] = "Alkali Metal";
        atomicNumbers[11] = 12; names[11] = "Magnesium"; classes[11] = "Alkaline Earth Metal";
        atomicNumbers[12] = 13; names[12] = "Aluminium"; classes[12] = "Post-transition Metal";
        atomicNumbers[13] = 14; names[13] = "Silicon"; classes[13] = "Metalloid";
        atomicNumbers[14] = 15; names[14] = "Phosphorus"; classes[14] = "Nonmetal";
        atomicNumbers[15] = 16; names[15] = "Sulfur"; classes[15] = "Nonmetal";
        atomicNumbers[16] = 17; names[16] = "Chlorine"; classes[16] = "Halogen";
        atomicNumbers[17] = 18; names[17] = "Argon"; classes[17] = "Noble Gas";
        atomicNumbers[18] = 19; names[18] = "Potassium"; classes[18] = "Alkali Metal";
        atomicNumbers[19] = 20; names[19] = "Calcium"; classes[19] = "Alkaline Earth Metal";
        atomicNumbers[20] = 21; names[20] = "Scandium"; classes[20] = "Transition Metal";
        atomicNumbers[21] = 22; names[21] = "Titanium"; classes[21] = "Transition Metal";
        atomicNumbers[22] = 23; names[22] = "Vanadium"; classes[22] = "Transition Metal";
        atomicNumbers[23] = 24; names[23] = "Chromium"; classes[23] = "Transition Metal";
        atomicNumbers[24] = 25; names[24] = "Manganese"; classes[24] = "Transition Metal";
        atomicNumbers[25] = 26; names[25] = "Iron"; classes[25] = "Transition Metal";
        atomicNumbers[26] = 27; names[26] = "Cobolt"; classes[26] = "Transition Metal";
        atomicNumbers[27] = 28; names[27] = "Nickel"; classes[27] = "Transition Metal";
        atomicNumbers[28] = 29; names[28] = "Copper"; classes[28] = "Transition Metal";
        atomicNumbers[29] = 30; names[29] = "Zinc"; classes[29] = "Transition Metal";

        char choice;

        Console.WriteLine("Hi there!! Happy to Help");
        do
        {
            Console.Write("Provide Atomic Number of the Element : ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number >= 1 && number <= 30)
            {
                int index = number - 1;
                Console.WriteLine("Atomic Number: "+ atomicNumbers[index]);
                Console.WriteLine("Name: "+ name[index]);
                Console.WriteLine("Class: "+ classes[index]);
            }
            else
            {
                Console.WriteLine("Please Enter a Number Between 1 and 30....");
            }
            Console.Write("Do you want to know more elements [Y/N]?");
            choice = Convert.ToChar(Console.ReadLine().ToLower());
        }
        
        while (choice == 'y');
        Console.WriteLine("Thamks");
    }
}