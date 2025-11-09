namespace SAI_2
{
    public sealed class Row
    {
        public int Number { get; set; }
        public int IntegerValue { get; set; }
        public string BinaryString { get; set; } = "0";
        public double Fitness { get; set; }
        private const int BitWidth = 6;

        private static string ToBin(int v)
        {
            var s = Convert.ToString(Math.Abs(v), 2).PadLeft(BitWidth, '0');
            return v < 0 ? "-" + s : s;
        }

        public static Row Create(int number, int value)
            => new Row
            {
                Number = number,
                IntegerValue = value,
                BinaryString = ToBin(value),
                Fitness = Objective.F(value)
            };

    }

    public sealed class CrossRow
    {
        public int PairNumber { get; set; }
        public int ParentNumber { get; set; }
        public string ParentBits { get; set; } = "0";
        public int DescendantNumber { get; set; }
        public string DescendantBits { get; set; } = "0";
        public int DescendantValue { get; set; }
    }
}