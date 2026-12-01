using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4._1
{
    public class Person
    {
        // "required" = you must set these when you create a Person (C# 11+)
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string MobilePhone { get; set; } = "";
        public string WorkPhone { get; set; } = "";
        public string Address { get; set; } = "";

        // Computed property — used as the Dictionary key
        public string FullName => $"{FirstName} {LastName}";

        // Raw string literal (C# 11) — nice for multi-line text
        public override string ToString() =>
            $"""
        Name:     {FullName}
        Mobile:   {MobilePhone}
        Work:     {WorkPhone}
        Address:  {Address}
        """;
    }
}
