using System;

namespace DynamicsTrade.Models
{
    public static class Tafqeet
    {
        private static string[] ones = { "", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة", "عشرة", "أحد عشر", "اثنا عشر" };
        private static string[] onesF = { "", "واحدة", "اثنتان", "ثلاث", "أربع", "خمس", "ست", "سبع", "ثمان", "تسع", "عشر", "إحدى عشرة", "اثنتا عشرة" };
        private static string[] tens = { "", "عشرة", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };
        private static string[] hundreds = { "", "مائة", "مائتان", "ثلاثمائة", "أربعمائة", "خمسمائة", "ستمائة", "سبعمائة", "ثمانمائة", "تسعمائة" };
        private static string[] thousands = { "", "ألف", "ألفان", "آلاف" };
        private static string[] millions = { "", "مليون", "مليونان", "ملايين" };

        public static string ConvertNumberToArabicWords(decimal number)
        {
            if (number == 0) return "صفر";
            
            long integerPart = (long)Math.Truncate(number);
            int decimalPart = (int)Math.Round((number - integerPart) * 100);

            string result = ConvertIntegerToArabic(integerPart) + " جنيها";

            if (decimalPart > 0)
            {
                result += " و" + ConvertIntegerToArabic(decimalPart) + " قرشا";
            }
            
            return "فقط " + result + " لاغير";
        }

        private static string ConvertIntegerToArabic(long number)
        {
            if (number == 0) return "";
            if (number < 0) return "سالب " + ConvertIntegerToArabic(-number);

            if (number < 13) return ones[(int)number];

            if (number < 20)
            {
                return ones[(int)number % 10] + " عشر";
            }

            if (number < 100)
            {
                if (number % 10 == 0) return tens[(int)number / 10];
                return ones[(int)number % 10] + " و" + tens[(int)number / 10];
            }

            if (number < 1000)
            {
                if (number % 100 == 0) return hundreds[(int)number / 100];
                return hundreds[(int)number / 100] + " و" + ConvertIntegerToArabic(number % 100);
            }

            if (number < 1000000)
            {
                long thousandsPart = number / 1000;
                long remainder = number % 1000;
                string thousandsStr = "";
                
                if (thousandsPart == 1) thousandsStr = "ألف";
                else if (thousandsPart == 2) thousandsStr = "ألفان";
                else if (thousandsPart >= 3 && thousandsPart <= 10) thousandsStr = ConvertIntegerToArabic(thousandsPart) + " آلاف";
                else thousandsStr = ConvertIntegerToArabic(thousandsPart) + " الفا";

                if (remainder == 0) return thousandsStr;
                return thousandsStr + " و" + ConvertIntegerToArabic(remainder);
            }

            if (number < 1000000000)
            {
                long millionsPart = number / 1000000;
                long remainder = number % 1000000;
                string millionsStr = "";
                
                if (millionsPart == 1) millionsStr = "مليون";
                else if (millionsPart == 2) millionsStr = "مليونان";
                else if (millionsPart >= 3 && millionsPart <= 10) millionsStr = ConvertIntegerToArabic(millionsPart) + " ملايين";
                else millionsStr = ConvertIntegerToArabic(millionsPart) + " مليونا";

                if (remainder == 0) return millionsStr;
                return millionsStr + " و" + ConvertIntegerToArabic(remainder);
            }

            return number.ToString();
        }
    }
}
