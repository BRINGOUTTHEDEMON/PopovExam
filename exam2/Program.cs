using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        string source = "one two one two";
        string oldValue = "one";
        string newValue = "1";

        int idx = source.IndexOf(oldValue, StringComparison.Ordinal);
        Debug.Assert(idx >= 0, "oldValue not found in source");

        if (idx >= 0) {
            string result = source.Substring(0, idx) + newValue + source.Substring(idx + oldValue.Length);
            Console.WriteLine(result); 
            Debug.Assert(result == "1 two one two", "Unexpected replacement result");
        }
    }
}