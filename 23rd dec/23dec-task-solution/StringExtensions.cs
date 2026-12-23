using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

static class StringExtensions
{
    public static int WordCount(this string s)
    {
        return s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static string ReverseText(this string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public static bool IsPalindrome(this string s)
    {
        string clean = s.RemoveSpaces().ToLower();
        return clean == clean.ReverseText();
    }

    public static string RemoveSpaces(this string s)
    {
        return s.Replace(" ", "");
    }
}

