namespace ComicBookCollector
{
        public class NaturalStringComparer : IComparer<string>
    {
        /// <summary>
        /// Compares strings with digit runs ordered by numeric value ("page2" &lt; "page10").
        /// Digit runs are compared without parsing, so arbitrarily long numbers cannot overflow
        /// and no substrings are allocated.
        /// </summary>
        public int Compare(string? x, string? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int x1 = 0, y1 = 0;
            while (x1 < x.Length && y1 < y.Length)
            {
                if (char.IsAsciiDigit(x[x1]) && char.IsAsciiDigit(y[y1]))
                {
                    int x2 = x1, y2 = y1;
                    while (x2 < x.Length && char.IsAsciiDigit(x[x2])) x2++;
                    while (y2 < y.Length && char.IsAsciiDigit(y[y2])) y2++;

                    // Ignore leading zeros, then the longer run is the larger number
                    int xs = x1, ys = y1;
                    while (xs < x2 - 1 && x[xs] == '0') xs++;
                    while (ys < y2 - 1 && y[ys] == '0') ys++;

                    int xLen = x2 - xs, yLen = y2 - ys;
                    if (xLen != yLen) return xLen.CompareTo(yLen);

                    int digits = x.AsSpan(xs, xLen).SequenceCompareTo(y.AsSpan(ys, yLen));
                    if (digits != 0) return digits;

                    x1 = x2;
                    y1 = y2;
                }
                else
                {
                    if (x[x1] != y[y1])
                        return x[x1].CompareTo(y[y1]);
                    x1++;
                    y1++;
                }
            }

            return x.Length.CompareTo(y.Length);
        }
    }
}
