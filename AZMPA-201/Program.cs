using System;
using System.Xml.Linq;

namespace AZMPA_201
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "Bu custom contains methodudur";

            Console.WriteLine(text.Contains("CU"));
            Console.WriteLine(CustomContains(text, "CUDSAKJDSAKJDSANJDSAKJd"));

            //Console.WriteLine(CustomSubstring(text, 0, 4));

        }


        static string CustomSubstring(string text, int index, int count)
        {
            string newText = "";

            for (int i = index; i < index + count; i++)
            {
                newText += text[i];
            }

            return newText;
        }


        static bool CustomContains(string text, string search)
        {
            for (int i = 0; i < text.Length - search.Length; i++)
            {
                string newText = CustomSubstring(text, i, search.Length);

                if (ToLower(newText) == ToLower(search))
                    return true;
            }

            return false;
        }
        static bool CustomContains(string text, char element)
        {
            foreach (char c in text)
            {
                if (ToLower(c) == ToLower(element))
                    return true;
            }


            return false;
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


        static string ToLower(string text)
        {
            string newText = "";

            foreach (var element in text)
            {
                newText += ToLower(element);
            }

            return newText;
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
