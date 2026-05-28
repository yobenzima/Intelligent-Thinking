using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Culture helper
/// </summary>
public static partial class CultureHelper
{
    private static ConcurrentDictionary<string, CultureInfo> mCultureInfoCache = new();

    public static CultureInfo GetCulture(string name)
    {
        string tLowerCasedName = name.ToLowerInvariant();
        switch(tLowerCasedName)
        {
            case "en-za":
                return mCultureInfoCache.GetOrAdd(tLowerCasedName, _ => Prepare_enZA());
            default:
                return CultureInfo.GetCultureInfo(name);
        }
    }

    private static CultureInfo Prepare_enZA()
    {
        string tName = "en-ZA";

        var tCulture = new CultureInfo(tName);

        tCulture.NumberFormat.NumberDecimalDigits = 2;
        tCulture.NumberFormat.NumberDecimalSeparator = ".";
        tCulture.NumberFormat.NumberGroupSeparator = ",";

        tCulture.NumberFormat.CurrencySymbol = "R";
        tCulture.NumberFormat.CurrencyDecimalDigits = 2;
        tCulture.NumberFormat.CurrencyDecimalSeparator = ".";
        tCulture.NumberFormat.CurrencyGroupSeparator = ",";

        tCulture.NumberFormat.PercentDecimalDigits = 2;
        tCulture.NumberFormat.PercentDecimalSeparator = ".";
        tCulture.NumberFormat.PercentGroupSeparator = ",";

        /*
        Value   Associated pattern
        0       (n)
        1       -n
        2       - n
        3       n-
        4       n -
        */
        tCulture.NumberFormat.NumberNegativePattern = 1;

        /*
        Value   Associated pattern
        0	    $n
        1	    n$
        2	    $ n
        3	    n $
        */
        tCulture.NumberFormat.CurrencyPositivePattern = 2;

        /*
        Value   Associated pattern
        0       (Rn)
        1       -Rn
        2       R-n
        3       Rn-
        4       (nR)
        5       -nR
        6       n-R
        7       nR-
        8       -n R
        9       -R n
        10      n R-
        11      R n-
        12      R -n
        13      n- R
        14      (R n)
        15      (n R)
        */
        tCulture.NumberFormat.CurrencyNegativePattern = 12;

        /*
        Value   Associated pattern
        0	    n %
        1	    n%
        2	    %n
        3	    % n
        */
        tCulture.NumberFormat.PercentPositivePattern = 1;

        /*
        Value   Associated pattern
        0       -n %
        1       -n%
        2       -%n
        3       %-n
        4       %n-
        5       n-%
        6       n%-
        7       -% n
        8       n %-
        9       % n-
        10      % -n
        11      n- %
        */
        tCulture.NumberFormat.PercentNegativePattern = 1;

        tCulture.DateTimeFormat.DateSeparator = "-";
        tCulture.DateTimeFormat.ShortDatePattern = "yyyy-MMM-dd";

        tCulture.NumberFormat.NaNSymbol = "~";
        tCulture.NumberFormat.PositiveInfinitySymbol = "∞";
        tCulture.NumberFormat.NegativeInfinitySymbol = "-∞";

        return tCulture;
    }
}
