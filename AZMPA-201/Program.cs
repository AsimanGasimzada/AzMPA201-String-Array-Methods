using System;
using System.Xml.Linq;

namespace AZMPA_201
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Person person1 = new("Asiman", "Gasimzada", 22);
            Person person2 = new("Renat", "Gasimli", 28);
            Person person3 = new("Mehemmed", "Memmedov", 16);

            Person[] people = [person1, person2, person3];

            int[] numbers = [1, 2, 3, 4, 5];

            //bool result = numbers.Any(number => number > 56);
            //bool result = numbers.All(number => number > 0);

            double average = people.Average(x => x.Age);

            Console.WriteLine(average);

            //Console.WriteLine(result);


            Person[] acceptedPeople = people.Where(person => person.Age > 18).ToArray();

            foreach (var item in acceptedPeople)
            {
                Console.WriteLine($"{item.Name} {item.Surname} Welcome!");
            }

            //foreach (Person person in people)
            //{
            //    if (person.Age > 18)
            //    {
            //        Console.WriteLine(person.Name + " Welcome");
            //    }
            //}


            //string text = "Asiman,Ehmed.Renat-Seyidaga ";

            //string[] names = text.Split(',', '.', '-');
            ////string[] names = text.Split("backend");
            //string newText = string.Join(", ", names);

            //Console.WriteLine(newText);

            //foreach (var name in names)
            //{
            //    Console.WriteLine(name);
            //}

            //Console.WriteLine(name.Replace("man","m"));
            //Console.WriteLine(name.Contains('a'));

            //Console.WriteLine(name.Insert(name.Length, " Gasimzada"));


            //Console.WriteLine(name.Substring(2,3));

            //Console.WriteLine(name.IndexOf('2'));
            //Console.WriteLine(name.LastIndexOf("an"));


            //Console.WriteLine(name.Trim('-'));
            //Console.WriteLine(name.TrimEnd('-'));
            //Console.WriteLine(name.TrimStart('-'));

            //string sentence = "1Bu bir CumlEDIR.";

            //string newSentence = CapitalizeSentence(sentence);
            //Console.WriteLine(newSentence);

            //char element = 'A';

            //if (element >= 65 && element <= 90)
            //{
            //    Console.WriteLine("this is upper case");
            //}
            //https://www.ascii-code.com/
            //Bu bir CumlEDIR.=> Bu bir cumledir.

            //char element = IntToChar(87);
            //Console.WriteLine(element);

            //string result = IntToString(65, 66, 67, 68);
            //Console.WriteLine(result);

            //string name = "a=B2T^&T&^y^&";

            //Console.WriteLine(name.ToUpper());
            //string newName = ToUpperText(name);
            //Console.WriteLine(newName);
        }


        static string ToUpperText(string text)
        {
            string newText = "";
            foreach (var c in text)
            {


                if (IsLetter(c))
                {
                    if (c >= 65 && c <= 90)
                    {
                        newText += c;
                    }
                    else
                    {
                        newText += (char)(c - 32);
                    }
                }
                else
                {
                    newText += c;
                }
            }



            return newText;
        }

        static char IntToChar(int value)
        {
            return (char)value;
        }


        static string IntToString(params int[] values)
        {
            string text = "";

            foreach (var v in values)
            {
                text += IntToChar(v);
            }

            return text;
        }


        static bool IsDigit(char c)
        {
            return c >= 48 && c <= 57;
        }

        static bool IsLetter(char c)
        {
            return (c >= 65 && c <= 90) || (c >= 97 && c <= 122);
        }


        static string CapitalizeSentence(string sentence)
        {
            string newSentence = "";


            if (IsLetter(sentence[0]))
            {
                newSentence += ToUpper(sentence[0]);
            }
            else
            {
                newSentence += sentence[0];
            }


            for (int i = 1; i < sentence.Length; i++)
            {
                if (IsLetter(sentence[i]))
                {
                    newSentence += ToLower(sentence[i]);
                }
                else
                {
                    newSentence += sentence[i];
                }
            }

            return newSentence;
        }


        static char ToLower(char c)
        {
            if (c >= 'A' && c <= 'Z')
            {
                return (char)(c + 32);
            }

            return c;
        }

        static char ToUpper(char c)
        {
            if (c >= 'a' && c <= 'z')
            {
                return (char)(c - 32);
            }

            return c;
        }
    }







}
