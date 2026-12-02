using System;
using System.Collections.Generic;
using System.Text;

namespace Baibaocao.net.Enums
{
    public enum Gender
    {
        Nam,
        Nu
    }
    public static class GenderHelper
    {
        public static Gender Parse(string ? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Gender.Nam;
            text = text.Trim();
            if (text.Equals("Nữ", StringComparison.OrdinalIgnoreCase)) return Gender.Nu;
            return Enum.TryParse<Gender>(text, true, out var g) ? g : Gender.Nam;
        }
        public static string Todisplay(this Gender g) => g switch
        {
            Gender.Nu => "Nữ",
            _ => "Nam"
        };

        public static string ToDb(this Gender g) => g.ToString();
    }
}
