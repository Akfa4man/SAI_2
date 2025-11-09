namespace SAI_2
{
    public sealed class Genetic
    {
        private readonly Random _rng;
        private readonly int[] _masks;
        private readonly int _populationSize;

        public List<Row> Df { get; private set; } = new();
        public List<CrossRow> DfCross { get; private set; } = new();

        private int _num = 3;

        public Genetic(Random rng, int[] masks, int populationSize)
        {
            _rng = rng;
            _masks = masks;
            _populationSize = populationSize;

            var listVal = AllIntValues();
            var initial = Choices(listVal, _populationSize);
            for (int i = 0; i < initial.Count; i++)
                Df.Add(Row.Create(i, initial[i]));
            _num = _populationSize - 1;
        }

        public bool DoOneIteration()
        {
            DfCross = new List<CrossRow>();

            while (DfCross.Count == 0)
            {
                var now = Df.Select(r => r.IntegerValue).ToList();
                var p1 = Choices(now, 2);
                var p2 = Choices(now, 2);
                Crossover(p1[0], p1[1], 1);
                Crossover(p2[0], p2[1], 2);
            }

            var chosenDescNum = Choices(DfCross.Select(r => r.DescendantNumber).ToList(), 1)[0];
            var rec = DfCross.First(r => r.DescendantNumber == chosenDescNum);
            int mutated = Mutate(rec.DescendantValue);
            rec.DescendantBits = Convert.ToString(mutated, 2);
            rec.DescendantValue = mutated;

            var idx = Df.FindIndex(r => r.Number == chosenDescNum);
            var old = Df[idx];
            Df.RemoveAt(idx);
            Df.Add(Row.Create(old.Number, mutated));

            var before = Df.Select(r => r.IntegerValue).OrderBy(x => x).ToArray();
            FilterAndKeepTop(_populationSize);
            var after = Df.Select(r => r.IntegerValue).OrderBy(x => x).ToArray();

            if (before.Length != after.Length) return true;
            for (int i = 0; i < before.Length; i++) if (before[i] != after[i]) return true;
            return false;
        }

        public Row Best() => Df.OrderByDescending(r => r.Fitness).First();

        public void FilterAndKeepTop(int n)
        {
            var seen = new HashSet<int>();
            var filtered = new List<Row>();
            foreach (var r in Df.OrderBy(r => r.Number))
                if (seen.Add(r.IntegerValue)) filtered.Add(r);

            Df = filtered.OrderByDescending(r => r.Fitness).Take(n).ToList();
        }

        private void Crossover(int firstParent, int secondParent, int pairNumber)
        {
            int mask1 = _masks[_rng.Next(_masks.Length)];
            int mask2 = ~mask1;

            int child1 = (firstParent & mask1) | (secondParent & mask2);
            if (Objective.InOpenRange(child1))
            {
                _num++;
                var fp = Df.First(r => r.IntegerValue == firstParent);
                DfCross.Add(new CrossRow
                {
                    PairNumber = pairNumber,
                    ParentNumber = fp.Number,
                    ParentBits = Convert.ToString(firstParent, 2),
                    DescendantNumber = _num,
                    DescendantBits = Convert.ToString(child1, 2),
                    DescendantValue = child1
                });
                Df.Add(Row.Create(_num, child1));
            }

            int child2 = (firstParent & mask2) | (secondParent & mask1);
            if (Objective.InOpenRange(child2))
            {
                _num++;
                var sp = Df.First(r => r.IntegerValue == secondParent);
                DfCross.Add(new CrossRow
                {
                    PairNumber = pairNumber,
                    ParentNumber = sp.Number,
                    ParentBits = Convert.ToString(secondParent, 2),
                    DescendantNumber = _num,
                    DescendantBits = Convert.ToString(child2, 2),
                    DescendantValue = child2
                });
                Df.Add(Row.Create(_num, child2));
            }
        }

        private int Mutate(int value)
        {
            int des = int.MinValue;
            while (!Objective.InOpenRange(des))
            {
                int colMut = Choice(new[] { 0, 1, 2, 3, 4, 5 });
                des = value;
                for (int i = 0; i < colMut; i++)
                {
                    int rand = _rng.Next(0, 100);
                    if (rand <= 30)
                    {
                        int bit = Choice(new[] { 0, 1, 2, 3, 4, 5 });
                        des ^= (1 << bit);
                    }
                }
            }
            return des;
        }

        private List<int> AllIntValues()
        {
            var list = new List<int>();
            for (int x = (int)Math.Ceiling(Objective.MinX); x <= (int)Math.Floor(Objective.MaxX); x++)
                list.Add(x);
            return list;
        }

        private List<T> Choices<T>(IList<T> list, int k)
        {
            var res = new List<T>(k);
            for (int i = 0; i < k; i++)
                res.Add(list[_rng.Next(list.Count)]);
            return res;
        }

        private T Choice<T>(IReadOnlyList<T> list) => list[_rng.Next(list.Count)];
    }
}