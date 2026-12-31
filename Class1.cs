using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace moryod2026_27
{
    internal class arrPractice
    {
        public static void Run()
        {
            arrPractice.T10_6(5);
        }

        public static void T10_6(int N)
        {
            int[] grades;
            grades = new int[N];
            int sum = 0, average = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                grades[i] = int.Parse(Console.ReadLine());
                sum = sum + grades[i];
            }
            average = sum / grades.Length;
            Console.WriteLine(average);
            for (int j = 0; j < grades.Length; j++)
            {
                Console.WriteLine(grades[j] + " " + Math.Abs(average - grades[j]));
            }
        }

        public static void T10_7(int N)
        {
            int[] ten;
            ten = new int[N];
            for (int i = 0; i < ten.Length; i++)
            {
                ten[i] = i * i;
                Console.WriteLine(ten[i]);
            }
        }

        public static void T10_8()
        {
            //סעיף א: להציג את האינדקס של מספר שגדול ממספר האינדקס שלו
            //סעיף ב:
            //for (int i = 0; i < t.Length; i++)
            //    if (t[i] = i*2)
            //        Console.WriteLine(i);
        }

        public static void T10_12(int N)
        {
            int[] full;
            full = new int[N];
            for (int i = 0; i < (full.Length / 2); i++)
            {
                full[i] = 0;
            }
            for (int i = (full.Length / 2); i < full.Length; i++)
            {
                full[i] = 1;
            }
        }

        public static void T10_13()
        {
            //סעיף א: לבדוק כל מספר במערך האם שארית החלוקה שלו בחמש היא אפס ואם כן להדפיס אותו
            //סעיף ב: לבדוק האם האינדקס של המספר במערך שארית החלוקה שלו בחמש היא אפס ואם כן אז להדפיס אותו
            //סעיף ג: 
            //for (int i = 5; i < arr.Length; (i + 5))
            //    Console.WriteLine(arr[i]);
        }

        public static void T10_17()
        {
            //לבדוק אם איבר המערך במקום אחד שווה לאיבר המערך במקום הקודם או הבא ואם כן אז להדפיס ששווה במקום לפניו או אחריו לפי מה שמתאים
            //פוזישן ועשרה אחריו
        }

        public static void T10_18(int N)
        {
            
        }
    }
}
