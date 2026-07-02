using System;

namespace SkyServerCore.Common
{
    public class Functions
    {
        public const string ZERO_ID = "0x0000000000000000";

        public static string BytesToHex(byte[] bytes)
        {
            if (bytes == null) return null;
            else
                return "0x" + BitConverter.ToString(bytes).Replace("-", string.Empty).ToLower();
        }

        public static string hmsPad(double deg)
        {
            var hh = Math.Floor(deg / 15.0);
            var qq = 4.0 * (deg - 15 * hh);
            var mm = Math.Floor(qq);
            var ss = Math.Floor(600.0 * (qq - mm)) / 10.0;
            return (pad(hh) + " " + pad(mm) + " " + pad(ss));
        }

        public static string pad(double val)
        {
            return (val < 10) ? ("0" + val) : ("" + val);
        }

        public static string pad(string val)
        {
            return (double.Parse(val) < 10) ? ("0" + val) : ("" + val);
        }

        public static string dmsPad(double deg)
        {
            string sign = (deg < 0) ? "-" : "+";
            deg = (deg < 0) ? -deg : deg;
            double dd = Math.Floor(deg);
            double qq = 60.0 * (deg - dd);
            double mm = Math.Floor(qq);
            double ss = Math.Floor(600.0 * (qq - mm)) / 10.0;
            return (sign + pad(dd) + " " + pad(mm) + " " + pad(ss.ToString("F2")));
        }

        public static string SDSSname(string ra, string dec)
        {
            if (!double.TryParse(ra, out var floatRa) || !double.TryParse(dec, out var floatDec))
                return null;
            return SDSSname(floatRa, floatDec);
        }
        public static string SDSSname(double ra, double dec)
        {
            return "SDSS J" + hmsIAU(ra) + dmsIAU(dec);
        }

        public static string sigDigits(string decstr, int places)
        // Truncates a string that contains a decimal number to sigdigits. 
        // Returned string can have fewer sigdigits, but not more.
        // This is preformatting to use string in HTML.
        {
            var strlen = decstr.Length;
            var decpos = decstr.IndexOf(".") + 1;
            if ( ( decpos == 0 ) || ( strlen < decpos + places ) )
                return decstr;
            else
                return decstr.Substring( 0, decpos + places );
        }

        public static string hmsIAU(double deg)
        {
            double hh = Math.Floor(deg / 15.0);
            double qq = 4.0 * (deg - 15 * hh);
            double mm = Math.Floor(qq);
            double ss = Math.Floor(6000.0 * (qq - mm)) / 100.0;
            return (pad(hh) + pad(mm) + pad(ss.ToString("F2")));
        }

        public static string dmsIAU(double deg)
        {
            string sign = (deg < 0) ? "-" : "+";
            deg = (deg < 0) ? -deg : deg;
            double dd = Math.Floor(deg);
            double qq = 60.0 * (deg - dd);
            double mm = Math.Floor(qq);
            double ss = Math.Floor(600.0 * (qq - mm)) / 10.0;
            return (sign + pad(dd) + pad(mm) + pad(ss.ToString("F1")));
        }

        public static string hmsC(string deg)
        {
            if (!float.TryParse(deg, out var degFloat))
                return null;
            return hmsC(degFloat);
        }
        public static string hmsC(double deg)
        {
            double hh = Math.Floor(deg / 15.0);
            double qq = 4.0 * (deg - 15 * hh);
            double mm = Math.Floor(qq);
            double ss = Math.Floor(6000.0 * (qq - mm)) / 100.0;
            return (pad(hh) + ":" + pad(mm) + ":" + pad(ss.ToString("F2")));
        }

        public static string dmsC(string deg) => dmsC(double.Parse(deg));
        public static string dmsC(double deg)
        {
            string sign = (deg < 0) ? "-" : "+";
            deg = (deg < 0) ? -deg : deg;
            double dd = Math.Floor(deg);
            double qq = 60.0 * (deg - dd);
            double mm = Math.Floor(qq);
            double ss = Math.Floor(6000.0 * (qq - mm)) / 100.0;
            string result = sign + pad(dd) + ":" + pad(mm) + ":" + pad(ss.ToString("F2"));
            return result;
        }

        public static DateTime ConvertFromJulian(string m_JulianDate)
        {
            return ConvertFromJulian(int.Parse(m_JulianDate));
        }
        public static DateTime ConvertFromJulian(int m_JulianDate)
        {
            ////Algo1
            //long L = m_JulianDate + 68569;
            //long N = (long)((4 * L) / 146097);
            //L = L - ((long)((146097 * N + 3) / 4));
            //long I = (long)((4000 * (L + 1) / 1461001));
            //L = L - (long)((1461 * I) / 4) + 31;
            //long J = (long)((80 * L) / 2447);
            //int Day = (int)(L - (long)((2447 * J) / 80));
            //L = (long)(J / 11);
            //int Month = (int)(J + 2 - 12 * L);
            //int Year = (int)(100 * (N - 49) + I + L);
            //DateTime dt = new DateTime(Year, Month, Day);
            //return dt;

            ////Algo 2
            //int y =	4716; int v=3;
            //int j = 1401; int u=5;
            //int m =	2; int s =153;
            //int n =	12; int	w =	2;
            //int r =	4; int	B =274277;
            //int p =	1461; int C =-38;

            //long f = m_JulianDate + j + (((4 * m_JulianDate + B) / 146097) * 3) / 4 + C;
            //long e = r * f + v;
            //long g = (e%p) / r;
            //long h = u * g + w;
            //int D = (int)((h % s) / u + 1);            
            //int M = (int)((((h / s) + m) % n) + 1);
            //int Y = (int)((e / p) - y + (n + m - M) / n);
            //return new DateTime(Y, M, D);

            long J = m_JulianDate + 2400001 + 68569;
            long C = 4 * J / 146097;
            J -= (146097 * C + 3) / 4;
            long Y = 4000 * (J + 1) / 1461001;
            J = J - 1461 * Y / 4 + 31;
            long M = 80 * J / 2447;
            int Day = (int)(J - 2447 * M / 80);
            J = M / 11;
            int Month = (int)(M + 2 - (12 * J));
            int Year = (int)(100 * (C - 49) + Y + J);
            return new DateTime(Year, Month, Day);
        }
    }
}